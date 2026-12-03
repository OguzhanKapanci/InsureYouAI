using InsureYouAI.Services;
using Microsoft.AspNetCore.Authorization;
using InsureYouAI.Context;
using InsureYouAI.Entities;
using Microsoft.AspNetCore.Mvc;

namespace InsureYouAI.Controllers;

[Authorize(Roles = AppRoles.Admin)]
public class PricingPlanController : Controller
{

    private readonly InsureContext _context;
    //Dependency Injection = uzun vadede sürdürülebilir kod yazmayı sağlar..
    public PricingPlanController(InsureContext context)
    {
        _context = context;
    }

    public IActionResult PricingPlanList()
    {
        var values = _context.PricingPlans.ToList();
        return View(values);
    }
    [HttpGet]
    public IActionResult CreatePricingPlan()
    {
        return View();
    }
    [HttpPost]
    public IActionResult CreatePricingPlan(PricingPlan pricingPlan)
    {
        _context.PricingPlans.Add(pricingPlan);
        _context.SaveChanges();
        return RedirectToAction("PricingPlanList");
    }
    [HttpGet]
    public IActionResult UpdatePricingPlan(int id)
    {
        var value = _context.PricingPlans.Find(id);
        return View(value);
    }
    [HttpPost]
    public IActionResult UpdatePricingPlan(PricingPlan pricingPlan)
    {
        _context.PricingPlans.Update(pricingPlan);
        _context.SaveChanges();
        return RedirectToAction("PricingPlanList");
    }
    [HttpGet]
    public IActionResult DeletePricingPlan(int id)
    {
        var value = _context.PricingPlans.Find(id);
        _context.PricingPlans.Remove(value);
        _context.SaveChanges();
        return RedirectToAction("PricingPlanList");
    }
}

