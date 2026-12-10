using System.ComponentModel;
using OpcUaPollSubTest.Trend;

namespace OpcUaPollSubTest;

/// <summary>
/// Polling / Subscription에서 체크한 Node를 신호별 패널로 보여 주는 Trend 창.
/// 코드로만 구성한 창이라 디자이너 대신 코드 편집기로 열린다.
/// </summary>
[DesignerCategory("Code")]
public class TrendForm : Form
{
    private readonly TrendStore _store;
    private readonly TrendView _view;
    private readonly Panel _host;
    private readonly NumericUpDown _windowNumeric;
    private readonly CheckBox _pauseCheckBox;
    private readonly Label _infoLabel;
    private readonly System.Windows.Forms.Timer _timer;

    public TrendForm(TrendStore store)
    {
        _store = store;

        Text = "Trend - Polling & Subscription";
        Font = new Font("Segoe UI", 9f);
        ClientSize = new Size(900, 640);
        MinimumSize = new Size(560, 360);
        StartPosition = FormStartPosition.CenterScreen;

        var toolbar = new Panel { Dock = DockStyle.Top, Height = 38 };
        var windowLabel = new Label { Text = "Window (s):", Location = new Point(10, 12), AutoSize = true };
        _windowNumeric = new NumericUpDown
        {
            Location = new Point(86, 8),
            Width = 70,
            Minimum = 5,
            Maximum = 3600,
            Increment = 5,
            Value = 60
        };
        _pauseCheckBox = new CheckBox { Text = "Pause", Location = new Point(172, 10), AutoSize = true };
        var clearButton = new Button { Text = "Clear", Location = new Point(250, 6), Width = 70, Height = 26 };
        _infoLabel = new Label { Location = new Point(336, 12), AutoSize = true, ForeColor = Color.DimGray };
        toolbar.Controls.AddRange([windowLabel, _windowNumeric, _pauseCheckBox, clearButton, _infoLabel]);

        _view = new TrendView { Store = store, WindowSeconds = (double)_windowNumeric.Value };
        _host = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
        _host.Controls.Add(_view);

        // Fill 컨트롤을 먼저 추가해야 Top 도킹(툴바)이 먼저 영역을 차지한다.
        Controls.Add(_host);
        Controls.Add(toolbar);

        _windowNumeric.ValueChanged += (_, _) => _view.WindowSeconds = (double)_windowNumeric.Value;
        _pauseCheckBox.CheckedChanged += (_, _) =>
            _view.FixedNow = _pauseCheckBox.Checked ? _store.XNow : null;
        clearButton.Click += (_, _) => _store.Clear();
        _host.SizeChanged += (_, _) => UpdateViewSize();

        _timer = new System.Windows.Forms.Timer { Interval = 200 };
        _timer.Tick += (_, _) =>
        {
            int count = _store.PlottedCount;
            _infoLabel.Text = count == 0 ? "표시 중인 신호 없음" : $"표시 중인 신호: {count}개";
            UpdateViewSize();
            _view.Invalidate();
        };
        _timer.Start();

        UpdateViewSize();
    }

    /// <summary>신호가 많아 최소 높이를 넘으면 세로 스크롤이 생기도록 TrendView 크기를 맞춘다.</summary>
    private void UpdateViewSize()
    {
        int height = Math.Max(_host.ClientSize.Height, TrendView.RequiredHeight(_store.PlottedCount));
        var size = new Size(_host.ClientSize.Width, height);
        if (_view.Size != size) _view.Size = size;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _timer.Dispose();
        base.Dispose(disposing);
    }
}
