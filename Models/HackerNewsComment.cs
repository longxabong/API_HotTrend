public class HackerNewsComment
{
    public int Id { get; set; }
    public string By { get; set; }
    public string Text { get; set; }
    public long Time { get; set; }
    public int Parent { get; set; }
    public int[] Kids { get; set; }
}
