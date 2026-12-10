using System.Globalization;

namespace OpcUaPollSubTest.Trend;

public readonly record struct TrendPoint(double X, double Y);

/// <summary>Trend 창에 그릴 신호 하나(Polling 또는 Subscription의 Node 하나).</summary>
public class TrendSeries
{
    public TrendSeries(string source, string nodeId, string group)
    {
        Source = source;
        NodeId = nodeId;
        Group = group;
    }

    /// <summary>"Poll" 또는 "Sub".</summary>
    public string Source { get; }

    /// <summary>신호 식별자. struct/array의 항목이면 "부모NodeId.항목경로" 형태.</summary>
    public string NodeId { get; }

    /// <summary>이 신호가 속한 목록 행의 Node ID. struct/array 항목들은 부모의 Node ID를 공유한다.</summary>
    public string Group { get; }
    public string Name => $"[{Source}] {NodeId}";

    /// <summary>체크박스가 켜져 있어 Trend 창에 표시 중인지 여부.</summary>
    public bool Plotted { get; set; }

    /// <summary>X(초) 오름차순으로 쌓인 샘플.</summary>
    public List<TrendPoint> Points { get; } = [];
}

/// <summary>
/// Polling / Subscription에서 체크된 Node의 값을 시간순으로 모아 두는 저장소.
/// 모든 신호가 같은 기준 시각(StartUtc)을 쓰므로 X축(초)이 공통이다.
/// UI 스레드에서만 사용한다.
/// </summary>
public class TrendStore
{
    private const int MaxPointsPerSeries = 20000;
    private const int TrimCount = 2000;

    private readonly List<TrendSeries> _series = [];

    /// <summary>X=0에 해당하는 시각. 첫 샘플이 들어올 때 정해지고 Clear하면 초기화된다.</summary>
    public DateTime? StartUtc { get; private set; }

    /// <summary>지금 시각의 X값(초). 아직 샘플이 없으면 0.</summary>
    public double XNow => StartUtc is { } start ? (DateTime.UtcNow - start).TotalSeconds : 0;

    public int PlottedCount => _series.Count(s => s.Plotted);

    public IReadOnlyList<TrendSeries> PlottedSeries() => _series.Where(s => s.Plotted).ToList();

    /// <summary>
    /// 신호를 표시/숨김한다. 숨겨도 쌓인 데이터는 유지한다.
    /// group은 이 신호가 속한 목록 행의 Node ID(생략하면 nodeId 자신).
    /// </summary>
    public void SetPlotted(string source, string nodeId, bool plotted, string? group = null)
    {
        var series = Find(source, nodeId);
        if (series == null)
        {
            if (!plotted) return;
            series = new TrendSeries(source, nodeId, group ?? nodeId);
            _series.Add(series);
        }
        series.Plotted = plotted;
    }

    /// <summary>한 행(scalar이면 자기 자신, struct/array이면 모든 항목)에 속한 신호를 한꺼번에 표시/숨김한다.</summary>
    public void SetGroupPlotted(string source, string group, bool plotted)
    {
        foreach (var s in _series.Where(s => s.Source == source && s.Group == group))
            s.Plotted = plotted;
    }

    /// <summary>행을 목록에서 지울 때 그 행에 속한 모든 신호와 데이터를 같이 지운다.</summary>
    public void Remove(string source, string group) =>
        _series.RemoveAll(s => s.Source == source && s.Group == group);

    /// <summary>모든 신호를 목록에서 제거한다(체크 선택 초기화용). 데이터와 X축 기준 시각도 함께 사라진다.</summary>
    public void ClearAll()
    {
        _series.Clear();
        StartUtc = null;
    }

    /// <summary>쌓인 데이터를 모두 지우고 X축 기준 시각을 초기화한다. 체크 상태는 유지한다.</summary>
    public void Clear()
    {
        foreach (var s in _series) s.Points.Clear();
        StartUtc = null;
    }

    /// <summary>표시 중인 신호에만 샘플을 추가한다.</summary>
    public void Add(string source, string nodeId, DateTime utc, double value)
    {
        var series = Find(source, nodeId);
        if (series is not { Plotted: true }) return;

        StartUtc ??= utc;
        double x = (utc - StartUtc.Value).TotalSeconds;

        // 시각이 거꾸로 가면 X 정렬이 깨지므로 직전 샘플 이후로 맞춘다.
        if (series.Points.Count > 0 && x < series.Points[^1].X)
            x = series.Points[^1].X;

        series.Points.Add(new TrendPoint(x, value));
        if (series.Points.Count > MaxPointsPerSeries)
            series.Points.RemoveRange(0, TrimCount);
    }

    private TrendSeries? Find(string source, string nodeId) =>
        _series.FirstOrDefault(s => s.Source == source && s.NodeId == nodeId);

    /// <summary>값을 그래프용 숫자로 바꾼다. 숫자/bool만 가능하고 문자열 등은 false.</summary>
    public static bool TryToDouble(object? value, out double result)
    {
        switch (value)
        {
            case bool b:
                result = b ? 1 : 0;
                return true;
            case Enum:
            case sbyte or byte or short or ushort or int or uint or long or ulong or float or double or decimal:
                result = Convert.ToDouble(value, CultureInfo.InvariantCulture);
                return !double.IsNaN(result) && !double.IsInfinity(result);
            case string s:
                if (bool.TryParse(s, out bool parsedBool))
                {
                    result = parsedBool ? 1 : 0;
                    return true;
                }
                return double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out result)
                       && !double.IsNaN(result) && !double.IsInfinity(result);
            default:
                result = 0;
                return false;
        }
    }
}
