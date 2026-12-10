using OpcUaPollSubTest.Models;
using OpcUaPollSubTest.OpcUa;
using OpcUaPollSubTest.Trend;

namespace OpcUaPollSubTest;

public partial class MainForm : Form
{
    private const string PollSource = "Poll";
    private const string SubSource = "Sub";

    /// <summary>struct/array 하나를 Trend로 볼 수 있는 최대 내부 항목 수.</summary>
    private const int MaxTrendElements = 5;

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

            // 하위 행의 체크는 부모 행을 따른다. 항목 하나만 따로 고르는 건 지원하지 않는다.
            var row = item.IsChild ? item.Parent! : item;
            bool plot = item.Plot;

            row.Plot = plot;
            foreach (var child in items.Where(i => i.IsChild && i.Parent == row))
                child.Plot = plot;

            _trendStore.SetGroupPlotted(source, row.NodeId, plot);
            _nonNumericWarned.RemoveWhere(k => k.StartsWith($"{source}|{row.NodeId}"));
            AppendLog($"Trend {(plot ? "표시" : "숨김")}: [{source}] {row.NodeId}"
                      + (row.ElementCount > 0 ? $" (항목 {row.ElementCount}개)" : ""));

            grid.InvalidateColumn(plotColumn.Index);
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
            ApplyValue(PollSource, _pollItems, _pollSource, e);
        else
            ApplyValue(SubSource, _subItems, _subSource, e);
    }

    private void ApplyValue(string source, List<NodeItem> items, BindingSource binding, NodeValueChangedEventArgs e)
    {
        var item = items.FirstOrDefault(i => !i.IsChild && i.NodeId == e.NodeId);
        if (item == null) return;

        var flat = ValueFlattener.TryFlatten(e.Value);
        UpdateItem(item, e, flat);

        if (flat == null)
        {
            // 스칼라로 돌아왔다면 남아 있던 하위 행을 정리한다.
            RemoveChildRows(items, item);
            RecordTrend(source, item, e.StatusCode, e.Value);
        }
        else
        {
            SyncChildRows(items, item, flat, e);
            foreach (var element in flat.Elements)
                RecordTrend(source, item, e.StatusCode, element.Value, element.Path);
        }

        binding.ResetBindings(false);
    }

    /// <summary>부모 행 바로 아래에 항목별 하위 행을 만들거나 갱신한다. 항목 구성이 같으면 행을 재사용한다.</summary>
    private void SyncChildRows(List<NodeItem> items, NodeItem parent, FlattenResult flat, NodeValueChangedEventArgs e)
    {
        int parentIndex = items.IndexOf(parent);
        var existing = items.Skip(parentIndex + 1).TakeWhile(i => i.IsChild && i.Parent == parent).ToList();

        bool sameShape = existing.Count == flat.Elements.Count
            && existing.Zip(flat.Elements).All(p => p.First.ElementPath == p.Second.Path);

        if (!sameShape)
        {
            // 항목 구성이 바뀌면(예: 배열 길이 변화) 하위 행을 다시 만든다. Trend 체크 상태는 부모를 따른다.
            foreach (var old in existing) items.Remove(old);
            existing = flat.Elements.Select(el => new NodeItem
            {
                NodeId = parent.NodeId,
                IsChild = true,
                Parent = parent,
                ElementPath = el.Path,
                Plot = parent.Plot,
                Subscribed = parent.Subscribed
            }).ToList();
            items.InsertRange(parentIndex + 1, existing);
        }

        for (int i = 0; i < existing.Count; i++)
        {
            var child = existing[i];
            child.Value = ValueFlattener.FormatLeaf(flat.Elements[i].Value);
            child.Timestamp = parent.Timestamp;
            child.Status = e.StatusCode;
            child.UpdateCount = parent.UpdateCount;
        }
    }

    private static void RemoveChildRows(List<NodeItem> items, NodeItem parent) =>
        items.RemoveAll(i => i.IsChild && i.Parent == parent);

    /// <summary>
    /// 체크된 Node(또는 struct/array의 항목)의 값을 Trend에 기록한다.
    /// X축은 Polling/Subscription 모두 "값을 받은 시점"(이 PC의 시각)을 쓰므로
    /// 두 기능의 신호가 같은 시간축 위에 놓인다.
    /// </summary>
    private void RecordTrend(string source, NodeItem item, string status, object? value, string elementPath = "")
    {
        if (!item.Plot || status != "Good") return;

        string key = elementPath.Length == 0 ? item.NodeId
            : elementPath.StartsWith('[') ? item.NodeId + elementPath
            : item.NodeId + "." + elementPath;

        if (TrendStore.TryToDouble(value, out double number))
        {
            _trendStore.SetPlotted(source, key, true, item.NodeId);
            _trendStore.Add(source, key, DateTime.UtcNow, number);
        }
        else if (_nonNumericWarned.Add($"{source}|{key}"))
        {
            AppendLog($"Trend 불가(숫자/bool 아님): [{source}] {key} = {ValueFlattener.FormatLeaf(value)}");
        }
    }

    /// <summary>
    /// Trend 대상 중 struct/array 항목이 너무 많은 행을 찾아 목록에 담는다.
    /// 값을 아직 못 받아서 항목 수를 모르는 행은 검사하지 않는다.
    /// </summary>
    private static void CollectOverLimit(string source, List<NodeItem> items, List<string> offenders)
    {
        foreach (var item in items.Where(i => !i.IsChild && i.Plot && i.ElementCount > MaxTrendElements))
        {
            string count = item.ElementsTruncated ? $"{item.ElementCount}개 이상" : $"{item.ElementCount}개";
            offenders.Add($"[{source}] {item.NodeId}  ({count})");
        }
    }

    private void viewTrendButton_Click(object? sender, EventArgs e)
    {
        var offenders = new List<string>();
        CollectOverLimit(PollSource, _pollItems, offenders);
        CollectOverLimit(SubSource, _subItems, offenders);

        if (offenders.Count > 0)
        {
            MessageBox.Show(
                $"struct/array의 내부 항목이 {MaxTrendElements}개를 넘는 Node는 너무 많은 항목이라 Trend로 볼 수 없습니다.\n\n"
                + string.Join("\n", offenders)
                + "\n\nTrend 선택을 모두 초기화합니다.",
                "Trend 불가", MessageBoxButtons.OK, MessageBoxIcon.Error);

            ResetTrendSelection();
            return;
        }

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

    private static void UpdateItem(NodeItem item, NodeValueChangedEventArgs e, FlattenResult? flat)
    {
        item.Value = flat?.Summary ?? ValueFlattener.FormatLeaf(e.Value);
        item.ElementCount = flat?.Elements.Count ?? 0;
        item.ElementsTruncated = flat?.Truncated ?? false;
        item.Timestamp = e.SourceTimestamp.ToLocalTime().ToString("HH:mm:ss.fff");
        item.Status = e.StatusCode;
        item.UpdateCount++;
    }

    /// <summary>모든 Trend 체크를 해제하고 Trend 데이터를 비운다.</summary>
    private void ResetTrendSelection()
    {
        _trendStore.Clear();
        _trendStore.ClearAll();
        _nonNumericWarned.Clear();

        foreach (var item in _pollItems.Concat(_subItems)) item.Plot = false;
        _pollSource.ResetBindings(false);
        _subSource.ResetBindings(false);
        AppendLog("Trend 선택을 초기화했습니다.");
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
        if (pollDataGridView.CurrentRow?.DataBoundItem is not NodeItem selected) return;
        var item = selected.IsChild ? selected.Parent! : selected; // 하위 행을 골라도 부모 행 전체를 삭제한다
        _client.RemovePollNode(item.NodeId);
        _trendStore.Remove(PollSource, item.NodeId);
        RemoveChildRows(_pollItems, item);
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
        if (subDataGridView.CurrentRow?.DataBoundItem is not NodeItem selected) return;
        var item = selected.IsChild ? selected.Parent! : selected;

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
        if (subDataGridView.CurrentRow?.DataBoundItem is not NodeItem selected) return;
        var item = selected.IsChild ? selected.Parent! : selected; // 하위 행을 골라도 부모 행 전체를 삭제한다

        if (item.Subscribed)
            _client.RemoveSubscriptionNode(item.NodeId);

        _trendStore.Remove(SubSource, item.NodeId);
        RemoveChildRows(_subItems, item);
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
