namespace OpcUaPollSubTest.Models;

public class NodeItem
{
    public string NodeId { get; set; } = "";
    public string Value { get; set; } = "";
    public string Timestamp { get; set; } = "";
    public string Status { get; set; } = "";
    public int UpdateCount { get; set; }

    /// <summary>체크하면 Trend 창에 time-series로 표시한다.</summary>
    public bool Plot { get; set; }

    /// <summary>Subscription 탭에서 현재 서버에 구독 중인지 여부.</summary>
    public bool Subscribed { get; set; }

    // ── struct / array ────────────────────────────────────────────────────

    /// <summary>true이면 부모 행(struct/array)의 하위 항목을 보여 주는 행이다.</summary>
    public bool IsChild { get; set; }

    /// <summary>하위 행이면 속한 부모 행.</summary>
    public NodeItem? Parent { get; set; }

    /// <summary>하위 행의 항목 경로. 예: "Hour", "Time.Min", "[2]".</summary>
    public string ElementPath { get; set; } = "";

    /// <summary>부모 행이 struct/array일 때 펼쳐진 말단 항목 수. 스칼라이면 0.</summary>
    public int ElementCount { get; set; }

    /// <summary>항목이 너무 많아 일부만 펼쳤는지 여부.</summary>
    public bool ElementsTruncated { get; set; }

    /// <summary>그리드의 Node ID 칸에 표시할 문자열. 하위 행은 들여써서 부모와 구분한다.</summary>
    public string DisplayText => IsChild ? "      └ " + ElementPath : NodeId;

    /// <summary>Trend 신호 식별자. 하위 행은 "부모NodeId.항목경로" 또는 "부모NodeId[인덱스]".</summary>
    public string TrendKey =>
        !IsChild ? NodeId
        : ElementPath.StartsWith('[') ? NodeId + ElementPath
        : NodeId + "." + ElementPath;
}
