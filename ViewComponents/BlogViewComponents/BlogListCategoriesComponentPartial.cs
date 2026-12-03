using InsureYouAI.Context;
using Microsoft.AspNetCore.Mvc;

namespace InsureYouAI.ViewComponents.BlogViewComponents;

public class BlogListCategoriesComponentPartial : ViewComponent
{
    private readonly InsureContext _context;
    public BlogListCategoriesComponentPartial(InsureContext context)
    {
        _context = context;
    }

    public IViewComponentResult Invoke()
    {
        var values = _context.Categories.ToList();
        return View(values);
    }

}

