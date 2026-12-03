using InsureYouAI.Context;
using Microsoft.AspNetCore.Mvc;

namespace InsureYouAI.ViewComponents.DefaultViewComponents;

    public class DefaultTestimonialComponentPartial : ViewComponent
    {
    private readonly InsureContext _context;

    public DefaultTestimonialComponentPartial(InsureContext context)
    {
        _context = context;
    }

    public IViewComponentResult Invoke()
        {
        var values = _context.Testimonials.ToList();
        return View(values);
        }
    }

