using InsureYouAI.Context;
using Microsoft.AspNetCore.Mvc;

namespace InsureYouAI.ViewComponents.DefaultViewComponents;

public class DefaultSliderComponentPartial : ViewComponent
{
    private readonly InsureContext _context;

    public DefaultSliderComponentPartial(InsureContext context)
    {
        _context = context;
    }

    public IViewComponentResult Invoke()
    {
        var values = _context.Sliders.ToList();
        return View(values);
    }

}

