using OpcUaPollSubTest.Models;
using OpcUaPollSubTest.OpcUa;

namespace OpcUaPollSubTest;

public partial class MainForm : Form
{
    private readonly OpcUaClientService _client = new();
    private readonly BindingSource _pollSource = new();
    private readonly BindingSource _subSource = new();
    private readonly List<NodeItem> _pollItems = [];
    private readonly List<NodeItem> _subItems = [];

    public MainForm()
    {
        InitializeComponent();
        InitializeData();
        HookClientEvents();
    }

    private void InitializeData()
    {
        _pollSource.DataSource = _pollItems;
        pollDataGridView.DataSource = _pollSource;

        _subSource.DataSource = _subItems;
        subDataGridView.DataSource = _subSource;

        UpdateConnectionButtons(false);
    }

    private void HookClientEvents()
    {
        _client.ValueChanged += (_, e) =>
        {
            if (InvokeRequired) Invoke(() => HandleValueChanged(e));
            else HandleValueChanged(e);
        };

        _client.LogMessage += (_, msg) =>
        {
            if (InvokeRequired) Invoke(() => AppendLog(msg));
            else AppendLog(msg);
        };
    }

    private void HandleValueChanged(NodeValueChangedEventArgs e)
    {
        if (e.Source == "Poll")
        {
            var item = _pollItems.FirstOrDefault(i => i.NodeId == e.NodeId);
            if (item == null) return;
            UpdateItem(item, e);
            _pollSource.ResetBindings(false);
        }
        else
        {
            var item = _subItems.FirstOrDefault(i => i.NodeId == e.NodeId);
            if (item == null) return;
            UpdateItem(item, e);
            _subSource.ResetBindings(false);
        }
    }

    private static void UpdateItem(NodeItem item, NodeValueChangedEventArgs e)
    {
        item.Value = e.Value?.ToString() ?? "(null)";
        item.Timestamp = e.SourceTimestamp.ToLocalTime().ToString("HH:mm:ss.fff");
        item.Status = e.StatusCode;
        item.UpdateCount++;
    }

    // ── Connection ────────────────────────────────────────────────────────

    private async void connectButton_Click(object sender, EventArgs e)
    {
        var endpoint = endpointUrlTextBox.Text.Trim();
        if (string.IsNullOrEmpty(endpoint))
        {
            MessageBox.Show("Endpoint URL을 입력하세요.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        connectButton.Enabled = false;
        statusLabel.Text = "Connecting...";
        AppendLog($"Connecting to {endpoint} ...");

        try
        {
            bool useSecurity = securityComboBox.SelectedIndex > 0;
            await _client.ConnectAsync(endpoint, useSecurity);
            UpdateConnectionButtons(true);
            statusLabel.Text = $"Connected: {endpoint}";
        }
        catch (Exception ex)
        {
            connectButton.Enabled = true;
            statusLabel.Text = "Connection failed";
            AppendLog($"Connection failed: {ex.Message}");
            MessageBox.Show($"연결 실패:\n{ex.Message}", "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void disconnectButton_Click(object sender, EventArgs e)
    {
        _client.StopPolling();
        startPollingButton.Enabled = true;
        stopPollingButton.Enabled = false;

        _client.Disconnect();
        UpdateConnectionButtons(false);
        statusLabel.Text = "Disconnected";
    }

    // ── Polling ───────────────────────────────────────────────────────────

    private void addPollNodeButton_Click(object sender, EventArgs e)
    {
        var nodeId = pollNodeIdTextBox.Text.Trim();
        if (string.IsNullOrEmpty(nodeId)) return;

        if (_pollItems.Any(i => i.NodeId == nodeId))
        {
            AppendLog($"이미 추가됨: {nodeId}");
            return;
        }

        _pollItems.Add(new NodeItem { NodeId = nodeId, Status = "Waiting" });
        _pollSource.ResetBindings(false);
        _client.AddPollNode(nodeId);
        pollNodeIdTextBox.Clear();
        AppendLog($"Poll node added: {nodeId}");
    }

    private void removePollNodeButton_Click(object sender, EventArgs e)
    {
        if (pollDataGridView.CurrentRow?.DataBoundItem is not NodeItem item) return;
        _client.RemovePollNode(item.NodeId);
        _pollItems.Remove(item);
        _pollSource.ResetBindings(false);
        AppendLog($"Poll node removed: {item.NodeId}");
    }

    private void startPollingButton_Click(object sender, EventArgs e)
    {
        if (!_client.IsConnected)
        {
            MessageBox.Show("먼저 서버에 연결하세요.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (_pollItems.Count == 0)
        {
            MessageBox.Show("Polling할 Node를 먼저 추가하세요.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        int interval = (int)pollIntervalNumeric.Value;
        _client.StartPolling(interval);
        startPollingButton.Enabled = false;
        stopPollingButton.Enabled = true;
    }

    private void stopPollingButton_Click(object sender, EventArgs e)
    {
        _client.StopPolling();
        startPollingButton.Enabled = true;
        stopPollingButton.Enabled = false;
    }

    // ── Subscription ──────────────────────────────────────────────────────

    private void addSubNodeButton_Click(object sender, EventArgs e)
    {
        if (!_client.IsConnected)
        {
            MessageBox.Show("먼저 서버에 연결하세요.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var nodeId = subNodeIdTextBox.Text.Trim();
        if (string.IsNullOrEmpty(nodeId)) return;

        if (_subItems.Any(i => i.NodeId == nodeId))
        {
            AppendLog($"이미 구독 중: {nodeId}");
            return;
        }

        int pubInterval = (int)subIntervalNumeric.Value;
        _client.EnsureSubscription(pubInterval);
        _client.AddSubscriptionNode(nodeId);

        _subItems.Add(new NodeItem { NodeId = nodeId, Status = "Waiting" });
        _subSource.ResetBindings(false);
        subNodeIdTextBox.Clear();
    }

    private void removeSubNodeButton_Click(object sender, EventArgs e)
    {
        if (subDataGridView.CurrentRow?.DataBoundItem is not NodeItem item) return;
        _client.RemoveSubscriptionNode(item.NodeId);
        _subItems.Remove(item);
        _subSource.ResetBindings(false);
        AppendLog($"Subscription removed: {item.NodeId}");
    }

    // ── Helpers ───────────────────────────────────────────────────────────

    private void UpdateConnectionButtons(bool connected)
    {
        connectButton.Enabled = !connected;
        disconnectButton.Enabled = connected;
        addSubNodeButton.Enabled = connected;
    }

    private void AppendLog(string msg)
    {
        logRichTextBox.AppendText($"[{DateTime.Now:HH:mm:ss}] {msg}{Environment.NewLine}");
        logRichTextBox.ScrollToCaret();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        _client.Dispose();
        base.OnFormClosing(e);
    }
}
