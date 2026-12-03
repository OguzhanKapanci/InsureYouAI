using InsureYouAI.Services;
using Microsoft.AspNetCore.Authorization;
using InsureYouAI.Context;
using InsureYouAI.Entities;
using Microsoft.AspNetCore.Mvc;

namespace InsureYouAI.Controllers;

[Authorize(Roles = AppRoles.Admin)]
public class CategoryController : Controller
{
    private readonly InsureContext _context;
    //Dependency Injection = uzun vadede sürdürülebilir kod yazmayı sağlar..
    public CategoryController(InsureContext context)
    {
        _context = context;
    }

    public IActionResult CategoryList()
    {
        var values = _context.Categories.ToList();
        return View(values);
    }
    [HttpGet]
    public IActionResult CreateCategory()
    {
        return View();
    }
    [HttpPost]
    public IActionResult CreateCategory(Category category)
    {
        _context.Categories.Add(category);
        _context.SaveChanges();
        return RedirectToAction("CategoryList");
    }

    [HttpGet]
    public IActionResult UpdateCategory(int id)
    {
        var value = _context.Categories.Find(id);
        return View(value);
    }
    [HttpPost]
    public IActionResult UpdateCategory(Category category)
    {
        _context.Categories.Update(category);
        _context.SaveChanges();
        return RedirectToAction("CategoryList");
    }
    [HttpGet]
    public IActionResult DeleteCategory(int id)
    {
        var value = _context.Categories.Find(id);
        _context.Categories.Remove(value);
        _context.SaveChanges();
        return RedirectToAction("CategoryList");
    }


}

