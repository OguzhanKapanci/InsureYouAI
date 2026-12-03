using InsureYouAI.Context;
using Microsoft.AspNetCore.Mvc;

namespace InsureYouAI.ViewComponents.DefaultViewComponents;

public class DefaultCounterComponentPartial : ViewComponent
{
    private readonly InsureContext _context;

    public DefaultCounterComponentPartial(InsureContext context)
    {
        _context = context;
    }

    public IViewComponentResult Invoke()
    {
        ViewBag.CategoryCount = _context.Categories.Count();
        ViewBag.ServiceCount = _context.Services.Count();
        ViewBag.UserCount = _context.Users.Count();
        ViewBag.ArticleCount = _context.Articles.Count();
        return View();
    }

}
