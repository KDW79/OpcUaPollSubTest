using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Globalization;

namespace OpcUaPollSubTest.Trend;

/// <summary>
/// 체크된 신호마다 패널을 하나씩 세로로 쌓아 그리고, X축(초)은 맨 아래에 하나만 둔다.
/// </summary>
[DesignerCategory("Code")]
public class TrendView : Control
{
    public const int MinPanelHeight = 120;
    private const int PanelGap = 8;
    private const int TopMargin = 8;
    private const int AxisHeight = 40;
    private const int LeftMargin = 72;
    private const int RightMargin = 16;

    private static readonly Color[] Palette =
    [
        Color.FromArgb(31, 119, 180), Color.FromArgb(214, 39, 40), Color.FromArgb(44, 160, 44),
        Color.FromArgb(255, 127, 14), Color.FromArgb(148, 103, 189), Color.FromArgb(23, 190, 207),
        Color.FromArgb(140, 86, 75), Color.FromArgb(227, 119, 194)
    ];

    private readonly Font _font = new("Segoe UI", 8f);
    private readonly Font _titleFont = new("Segoe UI", 8.5f, FontStyle.Bold);

    private TrendStore _store = new();

    public TrendView()
    {
        DoubleBuffered = true;
        SetStyle(ControlStyles.ResizeRedraw, true);
        BackColor = Color.White;
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public TrendStore Store
    {
        get => _store;
        set { _store = value; Invalidate(); }
    }

    /// <summary>화면에 보여 줄 최근 구간(초).</summary>
    [DefaultValue(60.0)]
    public double WindowSeconds { get; set; } = 60;

    /// <summary>값이 있으면 그 X(초)에서 화면을 멈춘다(Pause). null이면 현재 시각을 따라간다.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public double? FixedNow { get; set; }

    /// <summary>신호 n개를 모두 최소 높이로 그리는 데 필요한 높이.</summary>
    public static int RequiredHeight(int seriesCount) =>
        seriesCount <= 0 ? 0 : TopMargin + AxisHeight + seriesCount * MinPanelHeight + (seriesCount - 1) * PanelGap;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _font.Dispose();
            _titleFont.Dispose();
        }
        base.Dispose(disposing);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var series = _store.PlottedSeries();
        if (series.Count == 0)
        {
            DrawCentered(g, "Polling / Subscription 탭에서 Trend 체크박스를 선택하면 여기에 표시됩니다.", ClientRectangle);
            return;
        }

        double window = Math.Max(1, WindowSeconds);
        double xNow = FixedNow ?? _store.XNow;
        double xMax = Math.Max(xNow, window);
        double xMin = xMax - window;

        int plotLeft = LeftMargin;
        int plotRight = Width - RightMargin;
        if (plotRight - plotLeft < 60) return;

        int n = series.Count;
        int available = Height - TopMargin - AxisHeight - PanelGap * (n - 1);
        int panelHeight = Math.Max(40, available / n);

        var xTicks = NiceTicks(xMin, xMax, Math.Max(2, (plotRight - plotLeft) / 90));

        for (int i = 0; i < n; i++)
        {
            int top = TopMargin + i * (panelHeight + PanelGap);
            var rect = new Rectangle(plotLeft, top, plotRight - plotLeft, panelHeight);
            DrawPanel(g, series[i], rect, Palette[i % Palette.Length], xMin, xMax, xTicks);
        }

        // 모든 패널이 공유하는 X축
        int axisTop = TopMargin + n * panelHeight + (n - 1) * PanelGap;
        using var tickPen = new Pen(Color.Gray);
        using var textBrush = new SolidBrush(Color.FromArgb(60, 60, 60));
        using var centerFormat = new StringFormat { Alignment = StringAlignment.Center };
        g.DrawLine(tickPen, plotLeft, axisTop, plotRight, axisTop);
        foreach (double t in xTicks)
        {
            float px = MapX(t, xMin, xMax, plotLeft, plotRight - plotLeft);
            g.DrawLine(tickPen, px, axisTop, px, axisTop + 4);
            g.DrawString(Format(t), _font, textBrush, px, axisTop + 5, centerFormat);
        }
        g.DrawString("Time (s)", _font, textBrush, (plotLeft + plotRight) / 2f, axisTop + 22, centerFormat);
    }

    private void DrawPanel(Graphics g, TrendSeries series, Rectangle rect, Color color,
        double xMin, double xMax, List<double> xTicks)
    {
        using var backBrush = new SolidBrush(Color.FromArgb(250, 250, 252));
        using var borderPen = new Pen(Color.Silver);
        using var gridPen = new Pen(Color.Gainsboro) { DashStyle = DashStyle.Dash };
        using var textBrush = new SolidBrush(Color.FromArgb(60, 60, 60));
        using var titleBrush = new SolidBrush(color);

        g.FillRectangle(backBrush, rect);

        foreach (double t in xTicks)
        {
            float px = MapX(t, xMin, xMax, rect.Left, rect.Width);
            g.DrawLine(gridPen, px, rect.Top, px, rect.Bottom);
        }

        var points = series.Points;
        int start = Math.Max(0, LowerBound(points, xMin) - 1);

        double yMin = double.PositiveInfinity, yMax = double.NegativeInfinity;
        int visible = 0;
        for (int k = start; k < points.Count && points[k].X <= xMax; k++)
        {
            yMin = Math.Min(yMin, points[k].Y);
            yMax = Math.Max(yMax, points[k].Y);
            visible++;
        }

        g.DrawRectangle(borderPen, rect);
        g.DrawString(series.Name, _titleFont, titleBrush, rect.Left + 6, rect.Top + 3);

        if (visible == 0)
        {
            DrawCentered(g, points.Count == 0 ? "데이터 대기 중..." : "이 구간에 데이터 없음", rect);
            return;
        }

        if (yMax - yMin < 1e-12)
        {
            yMin -= 1;
            yMax += 1;
        }
        else
        {
            double pad = (yMax - yMin) * 0.1;
            yMin -= pad;
            yMax += pad;
        }

        // Y축 눈금 / 격자
        using var rightFormat = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };
        foreach (double t in NiceTicks(yMin, yMax, Math.Max(2, rect.Height / 35)))
        {
            float py = MapY(t, yMin, yMax, rect.Top, rect.Height);
            g.DrawLine(gridPen, rect.Left, py, rect.Right, py);
            g.DrawString(Format(t), _font, textBrush, rect.Left - 4, py, rightFormat);
        }

        // 선 / 마커 (패널 밖으로 나가는 부분은 잘라낸다)
        var line = new List<PointF>(visible);
        for (int k = start; k < points.Count; k++)
        {
            line.Add(new PointF(
                MapX(points[k].X, xMin, xMax, rect.Left, rect.Width),
                MapY(points[k].Y, yMin, yMax, rect.Top, rect.Height)));
            if (points[k].X > xMax) break;
        }

        var oldClip = g.Clip;
        g.SetClip(rect);
        using (var linePen = new Pen(color, 1.6f) { LineJoin = LineJoin.Round })
        {
            if (line.Count >= 2) g.DrawLines(linePen, line.ToArray());
        }
        if (line.Count <= 150 || line.Count == 1)
        {
            using var markerBrush = new SolidBrush(color);
            foreach (var p in line) g.FillEllipse(markerBrush, p.X - 2.5f, p.Y - 2.5f, 5f, 5f);
        }
        g.Clip = oldClip;

        // 가장 최근 값
        using var farFormat = new StringFormat { Alignment = StringAlignment.Far };
        g.DrawString($"현재 값: {Format(points[^1].Y)}", _titleFont, titleBrush, rect.Right - 6, rect.Top + 3, farFormat);
    }

    private void DrawCentered(Graphics g, string text, Rectangle bounds)
    {
        using var brush = new SolidBrush(Color.Gray);
        using var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        g.DrawString(text, _font, brush, bounds, format);
    }

    private static float MapX(double x, double xMin, double xMax, int left, int width) =>
        (float)(left + (x - xMin) / (xMax - xMin) * width);

    private static float MapY(double y, double yMin, double yMax, int top, int height) =>
        (float)(top + height - (y - yMin) / (yMax - yMin) * height);

    /// <summary>X가 x 이상인 첫 샘플의 위치(정렬된 목록 기준).</summary>
    private static int LowerBound(List<TrendPoint> points, double x)
    {
        int lo = 0, hi = points.Count;
        while (lo < hi)
        {
            int mid = (lo + hi) / 2;
            if (points[mid].X < x) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }

    private static List<double> NiceTicks(double min, double max, int targetCount)
    {
        var ticks = new List<double>();
        double range = max - min;
        if (!(range > 0) || double.IsInfinity(range)) return ticks;

        double raw = range / Math.Max(1, targetCount);
        double magnitude = Math.Pow(10, Math.Floor(Math.Log10(raw)));
        double norm = raw / magnitude;
        double step = (norm < 1.5 ? 1 : norm < 3 ? 2 : norm < 7 ? 5 : 10) * magnitude;

        double first = Math.Ceiling(min / step) * step;
        for (int i = 0; i < 200; i++)
        {
            double v = first + i * step;
            if (v > max + step * 1e-9) break;
            ticks.Add(Math.Round(v, 10));
        }
        return ticks;
    }

    private static string Format(double value) => value.ToString("G6", CultureInfo.InvariantCulture);
}
