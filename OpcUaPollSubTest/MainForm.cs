using OpcUaPollSubTest.Models;
using OpcUaPollSubTest.OpcUa;
using OpcUaPollSubTest.Trend;

namespace OpcUaPollSubTest;

public partial class MainForm : Form
{
    private const string PollSource = "Poll";
    private const string SubSource = "Sub";

    private readonly OpcUaClientService _client = new();
    private readonly BindingSource _pollSource = new();
    private readonly BindingSource _subSource = new();
    private readonly List<NodeItem> _pollItems = [];
    private readonly List<NodeItem> _subItems = [];

    // Polling / Subscription 양쪽에서 체크된 Node가 하나의 Trend 창에 모인다.
    private readonly TrendStore _trendStore = new();
    private TrendForm? _trendForm;
    private readonly HashSet<string> _nonNumericWarned = [];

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

        HookPlotCheckBoxes(pollDataGridView, colPollPlot, PollSource, _pollItems);
        HookPlotCheckBoxes(subDataGridView, colSubPlot, SubSource, _subItems);

        UpdateConnectionButtons(false);
    }

    /// <summary>Trend 체크박스를 누르는 즉시 값이 확정되도록 하고, 확정되면 Trend 표시 대상에 반영한다.</summary>
    private void HookPlotCheckBoxes(DataGridView grid, DataGridViewCheckBoxColumn plotColumn,
        string source, List<NodeItem> items)
    {
        grid.CurrentCellDirtyStateChanged += (_, _) =>
        {
            if (grid.IsCurrentCellDirty && grid.CurrentCell?.OwningColumn == plotColumn)
                grid.CommitEdit(DataGridViewDataErrorContexts.Commit);
        };

        grid.CellValueChanged += (_, e) =>
        {
            if (e.RowIndex < 0 || e.ColumnIndex != plotColumn.Index) return;
            if (grid.Rows[e.RowIndex].DataBoundItem is not NodeItem item) return;

            _trendStore.SetPlotted(source, item.NodeId, item.Plot);
            _nonNumericWarned.Remove($"{source}|{item.NodeId}");
            AppendLog($"Trend {(item.Plot ? "표시" : "숨김")}: [{source}] {item.NodeId}");
        };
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
            RecordTrend(PollSource, item, e);
            _pollSource.ResetBindings(false);
        }
        else
        {
            var item = _subItems.FirstOrDefault(i => i.NodeId == e.NodeId);
            if (item == null) return;
            UpdateItem(item, e);
            RecordTrend(SubSource, item, e);
            _subSource.ResetBindings(false);
        }
    }

    /// <summary>
    /// 체크된 Node의 값을 Trend에 기록한다. X축은 Polling/Subscription 모두
    /// "값을 받은 시점"(이 PC의 시각)을 쓰므로 두 기능의 신호가 같은 시간축 위에 놓인다.
    /// </summary>
    private void RecordTrend(string source, NodeItem item, NodeValueChangedEventArgs e)
    {
        if (!item.Plot) return;

        if (e.StatusCode == "Good" && TrendStore.TryToDouble(e.Value, out double value))
        {
            _trendStore.Add(source, item.NodeId, DateTime.UtcNow, value);
        }
        else if (e.StatusCode == "Good" && _nonNumericWarned.Add($"{source}|{item.NodeId}"))
        {
            AppendLog($"Trend 불가(숫자/bool 아님): [{source}] {item.NodeId} = {e.Value ?? "(null)"}");
        }
    }

    private void viewTrendButton_Click(object? sender, EventArgs e)
    {
        if (_trendForm is { IsDisposed: false })
        {
            if (_trendForm.WindowState == FormWindowState.Minimized)
                _trendForm.WindowState = FormWindowState.Normal;
            _trendForm.Activate();
            return;
        }

        _trendForm = new TrendForm(_trendStore);
        _trendForm.FormClosed += (_, _) => _trendForm = null;
        _trendForm.Show(this);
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
        _trendStore.Remove(PollSource, item.NodeId);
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

        _trendStore.Remove(SubSource, item.NodeId);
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
        _trendForm?.Close();
        base.OnFormClosing(e);
    }
}
