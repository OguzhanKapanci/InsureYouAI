using Microsoft.AspNetCore.Mvc;

namespace InsureYouAI.ViewComponents.BlogViewComponents;

public class BlogListBreadcrumbComponentPartial: ViewComponent
{
    public IViewComponentResult Invoke()
    {
        return View();
    }

}

