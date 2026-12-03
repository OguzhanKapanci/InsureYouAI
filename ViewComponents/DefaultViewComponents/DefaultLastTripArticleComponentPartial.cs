using InsureYouAI.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InsureYouAI.ViewComponents.DefaultViewComponents;

public class DefaultLastTripArticleComponentPartial : ViewComponent
{
    private readonly InsureContext _context;

    public DefaultLastTripArticleComponentPartial(InsureContext context)
    {
        _context = context;
    }
    public IViewComponentResult Invoke()
    {
        var values = _context.Articles.OrderByDescending(x => x.ArticleId)
            .Include(x => x.Category)
            .Take(3)
            .ToList();
        return View(values);
    }
}

