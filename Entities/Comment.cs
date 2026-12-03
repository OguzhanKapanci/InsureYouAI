namespace InsureYouAI.Entities;

public class Comment
{
    public int CommentId { get; set; }
    public string CommentDetail { get; set; } = string.Empty;
    public DateTime CommentDate { get; set; }
    public AppUser? AppUser { get; set; }
    public string AppUserId { get; set; } = string.Empty;
    public Article? Article { get; set; }
    public int ArticleId { get; set; }
    public string CommentStatus { get; set; }

}

