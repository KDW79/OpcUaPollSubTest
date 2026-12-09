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

        pollSessionTextBox.Text = _client.PollSessionName;
        subSessionTextBox.Text = _client.SubSessionName;

        pollIntervalNumeric.ValueChanged += pollIntervalNumeric_ValueChanged;
        subIntervalNumeric.ValueChanged += subIntervalNumeric_ValueChanged;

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

    // ── Session names ─────────────────────────────────────────────────────

    private void setPollSessionButton_Click(object sender, EventArgs e)
    {
        var name = pollSessionTextBox.Text.Trim();
        if (string.IsNullOrEmpty(name))
        {
            MessageBox.Show("Session 이름을 입력하세요.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _client.PollSessionName = name;
        pollSessionTextBox.Text = name;
        AppendLog($"Polling session name set: '{name}'" + (_client.IsPollSessionActive ? " (다음 Start Polling부터 적용)" : ""));
    }

    private void setSubSessionButton_Click(object sender, EventArgs e)
    {
        var name = subSessionTextBox.Text.Trim();
        if (string.IsNullOrEmpty(name))
        {
            MessageBox.Show("Session 이름을 입력하세요.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _client.SubSessionName = name;
        subSessionTextBox.Text = name;
        AppendLog($"Subscription session name set: '{name}'" + (_client.IsSubSessionActive ? " (구독 session을 새로 만들 때 적용)" : ""));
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

        // 연결이 끊기면 서버 쪽 구독도 사라지므로 목록의 구독 상태도 해제로 맞춘다.
        foreach (var item in _subItems.Where(i => i.Subscribed))
        {
            item.Subscribed = false;
            item.Status = "Unsubscribed";
        }
        _subSource.ResetBindings(false);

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

    private async void startPollingButton_Click(object sender, EventArgs e)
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

        startPollingButton.Enabled = false;
        try
        {
            int interval = (int)pollIntervalNumeric.Value;
            await _client.StartPollingAsync(interval);
            stopPollingButton.Enabled = true;
        }
        catch (Exception ex)
        {
            startPollingButton.Enabled = true;
            AppendLog($"Polling 시작 실패: {ex.Message}");
            MessageBox.Show($"Polling 시작 실패:\n{ex.Message}", "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void stopPollingButton_Click(object sender, EventArgs e)
    {
        _client.StopPolling();
        startPollingButton.Enabled = true;
        stopPollingButton.Enabled = false;
    }

    /// <summary>Polling 중에 Interval 값을 바꾸면 바로 반영한다.</summary>
    private void pollIntervalNumeric_ValueChanged(object? sender, EventArgs e)
        => _client.SetPollInterval((int)pollIntervalNumeric.Value);

    /// <summary>구독이 만들어진 뒤 Pub. Interval 값을 바꾸면 바로 반영한다.</summary>
    private void subIntervalNumeric_ValueChanged(object? sender, EventArgs e)
        => _client.SetPublishingInterval((int)subIntervalNumeric.Value);

    // ── Subscription ──────────────────────────────────────────────────────

    private async void addSubNodeButton_Click(object sender, EventArgs e)
    {
        if (!_client.IsConnected)
        {
            MessageBox.Show("먼저 서버에 연결하세요.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var nodeId = subNodeIdTextBox.Text.Trim();
        if (string.IsNullOrEmpty(nodeId)) return;

        var existing = _subItems.FirstOrDefault(i => i.NodeId == nodeId);
        if (existing is { Subscribed: true })
        {
            AppendLog($"이미 구독 중: {nodeId}");
            return;
        }

        addSubNodeButton.Enabled = false;
        try
        {
            int pubInterval = (int)subIntervalNumeric.Value;
            await _client.EnsureSubscriptionAsync(pubInterval);
            _client.AddSubscriptionNode(nodeId);
        }
        catch (Exception ex)
        {
            AppendLog($"구독 실패: {ex.Message}");
            MessageBox.Show($"구독 실패:\n{ex.Message}", "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
        finally
        {
            addSubNodeButton.Enabled = _client.IsConnected;
        }

        if (existing != null)
        {
            // 구독 해지된 항목을 다시 구독하는 경우: 행은 유지하고 상태만 되돌린다.
            existing.Subscribed = true;
            existing.Status = "Waiting";
        }
        else
        {
            _subItems.Add(new NodeItem { NodeId = nodeId, Status = "Waiting", Subscribed = true });
        }

        _subSource.ResetBindings(false);
        subNodeIdTextBox.Clear();
    }

    /// <summary>선택한 행을 서버에서 구독 해지한다. 행은 목록에 남는다(다시 Subscribe 가능).</summary>
    private void unsubscribeSubNodeButton_Click(object sender, EventArgs e)
    {
        if (subDataGridView.CurrentRow?.DataBoundItem is not NodeItem item) return;

        if (!item.Subscribed)
        {
            AppendLog($"이미 구독 해지됨: {item.NodeId}");
            return;
        }

        if (!_client.RemoveSubscriptionNode(item.NodeId))
        {
            AppendLog($"구독 해지 실패: {item.NodeId}");
            return;
        }

        item.Subscribed = false;
        item.Status = "Unsubscribed";
        _subSource.ResetBindings(false);
    }

    /// <summary>선택한 행을 목록에서 삭제한다. 구독 중이면 서버 구독도 함께 해지한다.</summary>
    private void removeSubNodeButton_Click(object sender, EventArgs e)
    {
        if (subDataGridView.CurrentRow?.DataBoundItem is not NodeItem item) return;

        if (item.Subscribed)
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
