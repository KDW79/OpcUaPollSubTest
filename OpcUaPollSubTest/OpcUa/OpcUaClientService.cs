using Opc.Ua;
using Opc.Ua.Client;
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
    private System.Threading.Timer? _pollTimer;
    private readonly List<string> _pollNodeIds = [];
    private readonly object _pollLock = new();

    public const string DefaultPollSessionName = "OpcUaPollSubTest_Poll";
    public const string DefaultSubSessionName = "OpcUaPollSubTest_Sub";

    /// <summary>Polling 전용 session 이름. 다음 Connect부터 적용된다.</summary>
    public string PollSessionName { get; set; } = DefaultPollSessionName;

    /// <summary>Subscription 전용 session 이름. 다음 Connect부터 적용된다.</summary>
    public string SubSessionName { get; set; } = DefaultSubSessionName;

    public event EventHandler<NodeValueChangedEventArgs>? ValueChanged;
    public event EventHandler<string>? LogMessage;

    public bool IsConnected => _pollSession?.Connected == true && _subSession?.Connected == true;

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

        // 연결 도중 설정이 바뀌어도 로그와 실제 이름이 어긋나지 않도록 값을 먼저 복사한다.
        string pollName = PollSessionName;
        string subName = SubSessionName;

        _pollSession = await CreateSessionAsync(endpoint, pollName);
        try
        {
            _subSession = await CreateSessionAsync(endpoint, subName);
        }
        catch
        {
            CloseSession(ref _pollSession);
            throw;
        }

        Log($"Connected: {endpointUrl} (poll session: '{pollName}', sub session: '{subName}')");
    }

    private Task<Session> CreateSessionAsync(ConfiguredEndpoint endpoint, string sessionName) =>
        Task.Run(() => Session.Create(
            _config!,
            endpoint,
            false,
            sessionName,
            60000u,
            new UserIdentity(new AnonymousIdentityToken()),
            null));

    private static void CloseSession(ref Session? session)
    {
        try { session?.Close(); } catch { }
        session?.Dispose();
        session = null;
    }

    public void Disconnect()
    {
        StopPolling();
        RemoveSubscription();
        CloseSession(ref _pollSession);
        CloseSession(ref _subSession);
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

    public void StartPolling(int intervalMs)
    {
        _pollTimer?.Dispose();
        _pollTimer = new System.Threading.Timer(_ =>
        {
            try { Poll(); }
            catch (Exception ex) { Log($"Poll error: {ex.Message}"); }
        }, null, 0, intervalMs);

        Log($"Polling started (interval: {intervalMs} ms)");
    }

    public void StopPolling()
    {
        _pollTimer?.Dispose();
        _pollTimer = null;
        Log("Polling stopped");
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

    public void EnsureSubscription(int publishingIntervalMs = 1000)
    {
        if (_subSession == null || _subscription != null) return;

        _subscription = new Subscription(_subSession.DefaultSubscription)
        {
            PublishingInterval = publishingIntervalMs,
            PublishingEnabled = true
        };
        _subSession.AddSubscription(_subscription);
        _subscription.Create();
        Log($"Subscription created (pub interval: {publishingIntervalMs} ms)");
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
            SamplingInterval = 500,
            QueueSize = 10,
            DiscardOldest = true
        };
        item.Notification += OnMonitoredItemNotification;

        _subscription.AddItem(item);
        _subscription.ApplyChanges();
        Log($"Subscribed: {nodeId}");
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
