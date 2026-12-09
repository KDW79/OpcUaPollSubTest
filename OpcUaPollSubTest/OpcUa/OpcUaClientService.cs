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
    private Session? _session;
    private Subscription? _subscription;
    private System.Threading.Timer? _pollTimer;
    private readonly List<string> _pollNodeIds = [];
    private readonly object _pollLock = new();

    public event EventHandler<NodeValueChangedEventArgs>? ValueChanged;
    public event EventHandler<string>? LogMessage;

    public bool IsConnected => _session?.Connected == true;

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

        _session = await Task.Run(() => Session.Create(
            _config,
            endpoint,
            false,
            "OpcUaPollSubTest",
            60000u,
            new UserIdentity(new AnonymousIdentityToken()),
            null));

        Log($"Connected: {endpointUrl}");
    }

    public void Disconnect()
    {
        StopPolling();
        RemoveSubscription();
        try { _session?.Close(); } catch { }
        _session?.Dispose();
        _session = null;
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
        if (_session is not { Connected: true }) return;

        List<string> nodes;
        lock (_pollLock)
            nodes = [.. _pollNodeIds];

        if (nodes.Count == 0) return;

        var readValues = new ReadValueIdCollection(nodes.Select(id => new ReadValueId
        {
            NodeId = ParseNodeId(id),
            AttributeId = Attributes.Value
        }));

        _session.Read(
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
        if (_session == null || _subscription != null) return;

        _subscription = new Subscription(_session.DefaultSubscription)
        {
            PublishingInterval = publishingIntervalMs,
            PublishingEnabled = true
        };
        _session.AddSubscription(_subscription);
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

    public void RemoveSubscriptionNode(string nodeId)
    {
        if (_subscription == null) return;

        var parsedId = ParseNodeId(nodeId);
        var item = _subscription.MonitoredItems.FirstOrDefault(m => m.StartNodeId == parsedId);
        if (item == null) return;

        _subscription.RemoveItem(item);
        _subscription.ApplyChanges();
        Log($"Unsubscribed: {nodeId}");
    }

    public void RemoveSubscription()
    {
        if (_subscription == null) return;
        try
        {
            _session?.RemoveSubscription(_subscription);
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
