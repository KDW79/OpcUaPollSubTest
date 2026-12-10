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
}
