namespace OpcUaPollSubTest.Models;

public class NodeItem
{
    public string NodeId { get; set; } = "";
    public string Value { get; set; } = "";
    public string Timestamp { get; set; } = "";
    public string Status { get; set; } = "";
    public int UpdateCount { get; set; }
}
