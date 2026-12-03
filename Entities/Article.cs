namespace InsureYouAI.Entities;

public class Article
{
    public Article()
    {
        CreatedDate = DateTime.Now;
    }
    public int ArticleId { get; set; }
    public string Title { get; set; } = null!;
    public DateTime CreatedDate { get; set; }
    public string Content { get; set; } = null!;
    public string MainCoverImageUrl { get; set; } = null!;
    public string CoverImageUrl { get; set; } = null!;
    public  int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    public List<Comment> Comments { get; set; }
    public string? AppUserId { get; set; }
    public AppUser AppUser { get; set; }

}

