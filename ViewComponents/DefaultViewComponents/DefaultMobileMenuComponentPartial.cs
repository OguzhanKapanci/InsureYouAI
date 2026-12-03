using InsureYouAI.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InsureYouAI.ViewComponents.DefaultViewComponents;

public class DefaultMobileMenuComponentPartial : ViewComponent
{
    private readonly InsureContext _context;

    public DefaultMobileMenuComponentPartial(InsureContext context)
    {
        _context = context;
    }
    public IViewComponentResult Invoke()
    {
        ViewBag.email = _context.Contacts.Select(x => x.Email).FirstOrDefault();
        ViewBag.phone = _context.Contacts.Select(x => x.Phone).FirstOrDefault();
        return View();
    }
}

