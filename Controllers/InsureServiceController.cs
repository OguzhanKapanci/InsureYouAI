using InsureYouAI.Services;
using Microsoft.AspNetCore.Authorization;
using InsureYouAI.Context;
using InsureYouAI.Entities;
using Microsoft.AspNetCore.Mvc;

namespace InsureYouAI.Controllers;

[Authorize(Roles = AppRoles.Admin)]
public class InsureServiceController : Controller
{
    private readonly InsureContext _context;
    //Dependency Injection = uzun vadede sürdürülebilir kod yazmayı sağlar..
    public InsureServiceController(InsureContext context)
    {
        _context = context;
    }

    public IActionResult InsureServiceList()
    {
        var values = _context.InsureServices.ToList();
        return View(values);
    }
    [HttpGet]
    public IActionResult CreateInsureService()
    {
        return View();
    }
    [HttpPost]
    public IActionResult CreateInsureService(InsureService insureService)
    {
        _context.InsureServices.Add(insureService);
        _context.SaveChanges();
        return RedirectToAction("InsureServiceList");
    }

    [HttpGet]
    public IActionResult UpdateInsureService(int id)
    {
        var value = _context.InsureServices.Find(id);
        return View(value);
    }
    [HttpPost]
    public IActionResult UpdateInsureService(InsureService insureService)
    {
        _context.InsureServices.Update(insureService);
        _context.SaveChanges();
        return RedirectToAction("InsureServiceList");
    }
    [HttpGet]
    public IActionResult DeleteInsureService(int id)
    {
        var value = _context.InsureServices.Find(id);
        _context.InsureServices.Remove(value);
        _context.SaveChanges();
        return RedirectToAction("InsureServiceList");
    }
}

