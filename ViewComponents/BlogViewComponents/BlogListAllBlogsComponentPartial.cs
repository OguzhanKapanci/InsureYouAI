using InsureYouAI.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InsureYouAI.ViewComponents.BlogViewComponents;

public class BlogListAllBlogsComponentPartial : ViewComponent
{
    private readonly InsureContext _context;

    public BlogListAllBlogsComponentPartial(InsureContext context)
    {
        _context = context;
    }

    public IViewComponentResult Invoke()
    {
        var values = _context.Articles
            .Include(x => x.Category)
            .Include(y => y.AppUser)
            .ToList();
        return View(values);
    }

}

