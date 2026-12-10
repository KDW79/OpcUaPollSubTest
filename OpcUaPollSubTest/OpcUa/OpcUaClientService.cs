using Opc.Ua;
using Opc.Ua.Client;
using Opc.Ua.Client.ComplexTypes;
using Opc.Ua.Configuration;

namespace OpcUaPollSubTest.OpcUa;

public class NodeValueChangedEventArgs : EventArgs
{
    public string NodeId { get; init; } = "";
    public string DisplayName { get; init; } = "";
    public object? Value { get; init; }
    public DateTime SourceTimestamp { get; init; }
    public string StatusCode { get; init; } = "";
    public string Source { get; init; } = ""; // "Poll" or "Sub"
}

public class OpcUaClientService : IDisposable
{
    private Opc.Ua.ApplicationConfiguration? _config;
    private Session? _pollSession;
    private Session? _subSession;
    private Subscription? _subscription;
    private ConfiguredEndpoint? _endpoint;
    private System.Threading.Timer? _pollTimer;
    private int _pollBusy;
    private readonly List<string> _pollNodeIds = [];
    private readonly object _pollLock = new();

    public const string DefaultPollSessionName = "OpcUaPollSubTest_Poll";
    public const string DefaultSubSessionName = "OpcUaPollSubTest_Sub";

    /// <summary>Polling 전용 session 이름. Start Polling으로 session을 새로 만들 때 적용된다.</summary>
    public string PollSessionName { get; set; } = DefaultPollSessionName;

    /// <summary>Subscription 전용 session 이름. 구독용 session을 새로 만들 때 적용된다.</summary>
    public string SubSessionName { get; set; } = DefaultSubSessionName;

    public event EventHandler<NodeValueChangedEventArgs>? ValueChanged;
    public event EventHandler<string>? LogMessage;

    /// <summary>서버 endpoint 확인이 끝난 상태. session은 실제로 쓸 때(Start Polling / Subscribe) 만든다.</summary>
    public bool IsConnected => _endpoint != null;

    public bool IsPollSessionActive => _pollSession?.Connected == true;
    public bool IsSubSessionActive => _subSession?.Connected == true;

    public async Task ConnectAsync(string endpointUrl, bool useSecurity = false)
    {
        _config = new Opc.Ua.ApplicationConfiguration
        {
            ApplicationName = "OpcUaPollSubTest",
            ApplicationUri = Utils.Format("urn:{0}:OpcUaPollSubTest", System.Net.Dns.GetHostName()),
            ApplicationType = ApplicationType.Client,
            SecurityConfiguration = new SecurityConfiguration
            {
                ApplicationCertificate = new CertificateIdentifier
                {
                    StoreType = @"Directory",
                    StorePath = @"%CommonApplicationData%\OPC Foundation\CertificateStores\MachineDefault",
                    SubjectName = "OpcUaPollSubTest"
                },
                TrustedIssuerCertificates = new CertificateTrustList
                {
                    StoreType = @"Directory",
                    StorePath = @"%CommonApplicationData%\OPC Foundation\CertificateStores\UA Certificate Authorities"
                },
                TrustedPeerCertificates = new CertificateTrustList
                {
                    StoreType = @"Directory",
                    StorePath = @"%CommonApplicationData%\OPC Foundation\CertificateStores\UA Applications"
                },
                RejectedCertificateStore = new CertificateTrustList
                {
                    StoreType = @"Directory",
                    StorePath = @"%CommonApplicationData%\OPC Foundation\CertificateStores\RejectedCertificates"
                },
                AutoAcceptUntrustedCertificates = true,
                AddAppCertToTrustedStore = true
            },
            TransportConfigurations = new TransportConfigurationCollection(),
            TransportQuotas = new TransportQuotas { OperationTimeout = 15000 },
            ClientConfiguration = new ClientConfiguration { DefaultSessionTimeout = 60000 },
            TraceConfiguration = new TraceConfiguration()
        };

        await _config.Validate(ApplicationType.Client);
        _config.CertificateValidator.CertificateValidation += (_, e) => { e.Accept = true; };

        var selectedEndpoint = CoreClientUtils.SelectEndpoint(endpointUrl, useSecurity, 15000);
        var endpointConfig = EndpointConfiguration.Create(_config);
        var endpoint = new ConfiguredEndpoint(null, selectedEndpoint, endpointConfig);

        // Connect는 endpoint 확인까지만 한다. session은 Start Polling / 첫 Subscribe 때 각각 만든다.
        _endpoint = endpoint;
        Log($"Connected: {endpointUrl} (session은 Start Polling / Subscribe 시 생성)");
    }

    private async Task<Session> CreateSessionAsync(ConfiguredEndpoint endpoint, string sessionName)
    {
        var session = await Task.Run(() => Session.Create(
            _config!,
            endpoint,
            false,
            sessionName,
            60000u,
            new UserIdentity(new AnonymousIdentityToken()),
            null));

        await LoadComplexTypesAsync(session);
        return session;
    }

    /// <summary>
    /// 서버의 struct(사용자 정의 DataType) 정의를 읽어 와서 이 session이 struct를 필드 단위로 디코딩하게 한다.
    /// 이걸 하지 않으면 struct 값이 해석되지 않은 Byte[N]으로만 보인다.
    /// </summary>
    private async Task LoadComplexTypesAsync(Session session)
    {
        try
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            var complexTypes = new ComplexTypeSystem(session);
            await Task.Run(() => complexTypes.Load());
            Log($"Struct 타입 정의 로드 완료 ({sw.ElapsedMilliseconds} ms)");
        }
        catch (Exception ex)
        {
            Log($"Struct 타입 정의 로드 실패(struct가 Byte[]로 보일 수 있음): {ex.Message}");
        }
    }

    private static void CloseSession(ref Session? session)
    {
        try { session?.Close(); } catch { }
        session?.Dispose();
        session = null;
    }

    public void Disconnect()
    {
        StopPolling();
        CloseSubscriptionSession();
        _endpoint = null;
        Log("Disconnected");
    }

    // ── Polling ───────────────────────────────────────────────────────────

    public void AddPollNode(string nodeId)
    {
        lock (_pollLock)
        {
            if (!_pollNodeIds.Contains(nodeId))
                _pollNodeIds.Add(nodeId);
        }
    }

    public void RemovePollNode(string nodeId)
    {
        lock (_pollLock)
            _pollNodeIds.Remove(nodeId);
    }

    /// <summary>Polling 전용 session을 만들고(없을 때) 주기적 Read를 시작한다.</summary>
    public async Task StartPollingAsync(int intervalMs)
    {
        if (_endpoint == null) throw new InvalidOperationException("서버에 연결되어 있지 않습니다.");

        _pollTimer?.Dispose();
        _pollTimer = null;

        if (_pollSession is not { Connected: true })
        {
            CloseSession(ref _pollSession);
            string name = PollSessionName;
            _pollSession = await CreateSessionAsync(_endpoint, name);
            Log($"Poll session created: '{name}'");
        }

        _pollTimer = new System.Threading.Timer(_ => PollTick(), null, 0, intervalMs);
        Log($"Polling started (interval: {intervalMs} ms)");
    }

    /// <summary>실행 중인 Polling 주기를 바꾼다. 중지 상태면 아무 일도 하지 않는다.</summary>
    public void SetPollInterval(int intervalMs)
    {
        if (_pollTimer == null) return;
        _pollTimer.Change(intervalMs, intervalMs);
        Log($"Polling interval changed: {intervalMs} ms");
    }

    /// <summary>Polling을 멈추고 Polling 전용 session도 닫는다.</summary>
    public void StopPolling()
    {
        bool wasRunning = _pollTimer != null;
        _pollTimer?.Dispose();
        _pollTimer = null;

        if (_pollSession != null)
        {
            CloseSession(ref _pollSession);
            Log("Poll session closed");
        }
        if (wasRunning) Log("Polling stopped");
    }

    private void PollTick()
    {
        // 이전 Read가 아직 끝나지 않았으면 건너뛴다(겹쳐 실행되면 실제 주기가 흐트러진다).
        if (Interlocked.Exchange(ref _pollBusy, 1) == 1) return;
        try { Poll(); }
        catch (Exception ex)
        {
            if (_pollTimer != null) Log($"Poll error: {ex.Message}");
        }
        finally { Interlocked.Exchange(ref _pollBusy, 0); }
    }

    private void Poll()
    {
        var session = _pollSession;
        if (session is not { Connected: true }) return;

        List<string> nodes;
        lock (_pollLock)
            nodes = [.. _pollNodeIds];

        if (nodes.Count == 0) return;

        var readValues = new ReadValueIdCollection(nodes.Select(id => new ReadValueId
        {
            NodeId = ParseNodeId(id),
            AttributeId = Attributes.Value
        }));

        session.Read(
            null, 0, TimestampsToReturn.Both, readValues,
            out DataValueCollection results,
            out DiagnosticInfoCollection _);

        for (int i = 0; i < nodes.Count; i++)
        {
            var dv = results[i];
            ValueChanged?.Invoke(this, new NodeValueChangedEventArgs
            {
                NodeId = nodes[i],
                DisplayName = nodes[i],
                Value = dv.Value,
                SourceTimestamp = dv.SourceTimestamp == DateTime.MinValue ? DateTime.UtcNow : dv.SourceTimestamp,
                StatusCode = StatusCode.IsGood(dv.StatusCode) ? "Good" : dv.StatusCode.ToString(),
                Source = "Poll"
            });
        }
    }

    // ── Subscription ──────────────────────────────────────────────────────

    /// <summary>Subscription 전용 session과 Subscription을 만든다(이미 있으면 그대로 둔다).</summary>
    public async Task EnsureSubscriptionAsync(int publishingIntervalMs = 1000)
    {
        if (_endpoint == null) throw new InvalidOperationException("서버에 연결되어 있지 않습니다.");

        if (_subSession is not { Connected: true })
        {
            RemoveSubscription();
            CloseSession(ref _subSession);
            string name = SubSessionName;
            _subSession = await CreateSessionAsync(_endpoint, name);
            Log($"Subscription session created: '{name}'");
        }

        if (_subscription != null) return;

        _subscription = new Subscription(_subSession.DefaultSubscription)
        {
            PublishingInterval = publishingIntervalMs,
            PublishingEnabled = true
        };
        _subSession.AddSubscription(_subscription);
        _subscription.Create();
        Log($"Subscription created (requested: {publishingIntervalMs} ms, server revised: {_subscription.CurrentPublishingInterval} ms)");
    }

    /// <summary>이미 만들어진 Subscription의 publishing interval을 바꾼다.</summary>
    public void SetPublishingInterval(int publishingIntervalMs)
    {
        if (_subscription == null) return;
        try
        {
            _subscription.PublishingInterval = publishingIntervalMs;
            _subscription.Modify();
            Log($"Publishing interval changed (requested: {publishingIntervalMs} ms, server revised: {_subscription.CurrentPublishingInterval} ms)");
        }
        catch (Exception ex)
        {
            Log($"Publishing interval change failed: {ex.Message}");
        }
    }

    /// <summary>Subscription과 Subscription 전용 session을 닫는다.</summary>
    public void CloseSubscriptionSession()
    {
        RemoveSubscription();
        if (_subSession != null)
        {
            CloseSession(ref _subSession);
            Log("Subscription session closed");
        }
    }

    public void AddSubscriptionNode(string nodeId)
    {
        if (_subscription == null) return;

        var parsedId = ParseNodeId(nodeId);
        if (_subscription.MonitoredItems.Any(m => m.StartNodeId == parsedId))
        {
            Log($"Already subscribed: {nodeId}");
            return;
        }

        var item = new MonitoredItem(_subscription.DefaultItem)
        {
            DisplayName = nodeId,
            StartNodeId = parsedId,
            AttributeId = Attributes.Value,
            SamplingInterval = -1, // -1: Subscription의 publishing interval을 그대로 따른다
            QueueSize = 10,
            DiscardOldest = true
        };
        item.Notification += OnMonitoredItemNotification;

        _subscription.AddItem(item);
        _subscription.ApplyChanges();

        if (item.Status?.Error != null && ServiceResult.IsBad(item.Status.Error))
            Log($"Subscribe failed: {nodeId} - {item.Status.Error}");
        else
            Log($"Subscribed: {nodeId} (sampling interval: {item.Status?.SamplingInterval} ms)");
    }

    /// <summary>
    /// 해당 Node의 MonitoredItem을 서버에서 삭제해 구독을 해지한다.
    /// 실제로 해지했을 때만 true를 반환한다.
    /// </summary>
    public bool RemoveSubscriptionNode(string nodeId)
    {
        if (_subscription == null)
        {
            Log($"Unsubscribe skipped (no subscription): {nodeId}");
            return false;
        }

        var parsedId = ParseNodeId(nodeId);
        var item = _subscription.MonitoredItems.FirstOrDefault(m => m.StartNodeId == parsedId);
        if (item == null)
        {
            Log($"Unsubscribe skipped (not subscribed): {nodeId}");
            return false;
        }

        try
        {
            item.Notification -= OnMonitoredItemNotification;
            _subscription.RemoveItem(item);
            _subscription.ApplyChanges();
        }
        catch (Exception ex)
        {
            Log($"Unsubscribe failed: {nodeId} - {ex.Message}");
            return false;
        }

        Log($"Unsubscribed: {nodeId}");
        return true;
    }

    public void RemoveSubscription()
    {
        if (_subscription == null) return;
        try
        {
            _subSession?.RemoveSubscription(_subscription);
            _subscription.Dispose();
        }
        catch { }
        _subscription = null;
    }

    private void OnMonitoredItemNotification(MonitoredItem item, MonitoredItemNotificationEventArgs e)
    {
        foreach (var val in item.DequeueValues())
        {
            ValueChanged?.Invoke(this, new NodeValueChangedEventArgs
            {
                NodeId = item.StartNodeId.ToString() ?? item.DisplayName,
                DisplayName = item.DisplayName,
                Value = val.Value,
                SourceTimestamp = val.SourceTimestamp == DateTime.MinValue ? DateTime.UtcNow : val.SourceTimestamp,
                StatusCode = StatusCode.IsGood(val.StatusCode) ? "Good" : val.StatusCode.ToString(),
                Source = "Sub"
            });
        }
    }

    private static NodeId ParseNodeId(string nodeIdStr)
    {
        try { return NodeId.Parse(nodeIdStr); }
        catch { return new NodeId(nodeIdStr, 0); }
    }

    private void Log(string msg) => LogMessage?.Invoke(this, msg);

    public void Dispose() => Disconnect();
}
