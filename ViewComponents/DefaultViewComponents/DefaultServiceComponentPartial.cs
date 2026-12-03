using InsureYouAI.Context;
using Microsoft.AspNetCore.Mvc;

namespace InsureYouAI.ViewComponents.DefaultViewComponents;

public class DefaultServiceComponentPartial : ViewComponent
{
    private readonly InsureContext _context;

    public DefaultServiceComponentPartial(InsureContext context)
    {
        _context = context;
    }
    public IViewComponentResult Invoke()
    {
        var values = _context.Services.ToList();
        return View(values);
    }
}
