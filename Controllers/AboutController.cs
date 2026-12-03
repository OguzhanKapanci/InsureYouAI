using InsureYouAI.Services;
using Microsoft.AspNetCore.Authorization;
using InsureYouAI.Context;
using InsureYouAI.Entities;
using Microsoft.AspNetCore.Mvc;

namespace InsureYouAI.Controllers;

[Authorize(Roles = AppRoles.Admin)]
public class AboutController : Controller
{
    private readonly InsureContext _context;
    //Dependency Injection = uzun vadede sürdürülebilir kod yazmayı sağlar..
    public AboutController(InsureContext context)
    {
        _context = context;
    }

    public IActionResult AboutList()
    {
        var values = _context.Abouts.ToList();
        return View(values);
    }
    [HttpGet]
    public IActionResult CreateAbout()
    {
        return View();
    }
    [HttpPost]
    public IActionResult CreateAbout(About about)
    {
        _context.Abouts.Add(about);
        _context.SaveChanges();
        return RedirectToAction("AboutList");
    }

    [HttpGet]
    public IActionResult UpdateAbout(int id)
    {
        var value = _context.Abouts.Find(id);
        return View(value);
    }
    [HttpPost]
    public IActionResult UpdateAbout(About about)
    {
        _context.Abouts.Update(about);
        _context.SaveChanges();
        return RedirectToAction("AboutList");
    }
    [HttpGet]
    public IActionResult DeleteAbout(int id)
    {
        var value = _context.Abouts.Find(id);
        _context.Abouts.Remove(value);
        _context.SaveChanges();
        return RedirectToAction("AboutList");
    }

}

