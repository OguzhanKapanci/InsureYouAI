using InsureYouAI.Services;
using Microsoft.AspNetCore.Authorization;
using InsureYouAI.Context;
using InsureYouAI.Entities;
using Microsoft.AspNetCore.Mvc;

namespace InsureYouAI.Controllers;

[Authorize(Roles = AppRoles.Admin)]
public class AboutItemController : Controller
{
    private readonly InsureContext _context;
    //Dependency Injection = uzun vadede sürdürülebilir kod yazmayı sağlar..
    public AboutItemController(InsureContext context)
    {
        _context = context;
    }

    public IActionResult AboutItemList()
    {
        var values = _context.AboutItems.ToList();
        return View(values);
    }
    [HttpGet]
    public IActionResult CreateAboutItem()
    {
        return View();
    }
    [HttpPost]
    public IActionResult CreateAboutItem(AboutItem aboutItem)
    {
        _context.AboutItems.Add(aboutItem);
        _context.SaveChanges();
        return RedirectToAction("AboutItemList");
    }

    [HttpGet]
    public IActionResult UpdateAboutItem(int id)
    {
        var value = _context.AboutItems.Find(id);
        return View(value);
    }
    [HttpPost]
    public IActionResult UpdateAboutItem(AboutItem aboutItem)
    {
        _context.AboutItems.Update(aboutItem);
        _context.SaveChanges();
        return RedirectToAction("AboutItemList");
    }
    [HttpGet]
    public IActionResult DeleteAboutItem(int id)
    {
        var value = _context.AboutItems.Find(id);
        _context.AboutItems.Remove(value);
        _context.SaveChanges();
        return RedirectToAction("AboutItemList");
    }

}

