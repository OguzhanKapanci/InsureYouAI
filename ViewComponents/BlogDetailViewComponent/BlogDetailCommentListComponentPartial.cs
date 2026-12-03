using InsureYouAI.Context; 
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; 
using System.Linq;

namespace InsureYouAI.ViewComponents.BlogDetailViewComponent;

public class BlogDetailCommentListComponentPartial : ViewComponent
{
    private readonly InsureContext _context;

    public BlogDetailCommentListComponentPartial(InsureContext context)
    {
        _context = context;
    }

    public IViewComponentResult Invoke(int id)
    {
        var values = _context.Comments
            .Include(x => x.AppUser)
            .Where(x => x.ArticleId == id)
            .OrderByDescending(x => x.CommentDate)
            .ToList();

        return View(values);
    }
}