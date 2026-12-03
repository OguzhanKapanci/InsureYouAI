using InsureYouAI.Services;
using Microsoft.AspNetCore.Authorization;
using InsureYouAI.Context;
using InsureYouAI.Entities;
using Microsoft.AspNetCore.Mvc;
namespace InsureYouAI.Controllers;

[Authorize(Roles = AppRoles.Admin)]
public class ServiceController : Controller
{
    private readonly InsureContext _context;
    //Dependency Injection = uzun vadede sürdürülebilir kod yazmayı sağlar..
    public ServiceController(InsureContext context)
    {
        _context = context;
    }

    public IActionResult ServiceList()
    {
        var values = _context.Services.ToList();
        return View(values);
    }
    [HttpGet]
    public IActionResult CreateService()
    {
        return View();
    }
    [HttpPost]
    public IActionResult CreateService(Service service)
    {
        _context.Services.Add(service);
        _context.SaveChanges();
        return RedirectToAction("ServiceList");
    }

    [HttpGet]
    public IActionResult UpdateService(int id)
    {
        var value = _context.Services.Find(id);
        return View(value);
    }
    [HttpPost]
    public IActionResult UpdateService(Service service)
    {
        _context.Services.Update(service);
        _context.SaveChanges();
        return RedirectToAction("ServiceList");
    }
    [HttpGet]
    public IActionResult DeleteService(int id)
    {
        var value = _context.Services.Find(id);
        _context.Services.Remove(value);
        _context.SaveChanges();
        return RedirectToAction("ServiceList");
    }

}


