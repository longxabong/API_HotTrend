using System.Collections.Generic;

namespace SocialMediaTrends.Models;

public class HackerNewsTopic
{
    public string Title { get; set; }
    public string Url { get; set; }
    public string By { get; set; }      // tác giả
    public int Score { get; set; }      // điểm
    public string Text { get; set; }    // nội dung gốc (HTML)
    public List<int> Kids { get; set; } // danh sách comment ID
}
