using InsureYouAI.Context;
using InsureYouAI.Entities;
using Microsoft.AspNetCore.Mvc;
using InsureYouAI.Services;
using Microsoft.AspNetCore.Authorization;

namespace InsureYouAI.Controllers;

[Authorize(Roles = AppRoles.Admin)]
public class TestimonialController : Controller
{
    private readonly InsureContext _context;
    private readonly OpenAIService _openAI;

    public TestimonialController(InsureContext context, OpenAIService openAI)
    {
        _context = context;
        _openAI = openAI;
    }

    public IActionResult TestimonialList()
    {
        var values = _context.Testimonials.ToList();
        return View(values);
    }
    [HttpGet]
    public IActionResult CreateTestimonial()
    {
        return View();
    }
    [HttpPost]
    public IActionResult CreateTestimonial(Testimonial testimonial)
    {
        _context.Testimonials.Add(testimonial);
        _context.SaveChanges();
        return RedirectToAction("TestimonialList");
    }

    [HttpGet]
    public IActionResult UpdateTestimonial(int id)
    {
        var value = _context.Testimonials.Find(id);
        return View(value);
    }
    [HttpPost]
    public IActionResult UpdateTestimonial(Testimonial testimonial)
    {
        _context.Testimonials.Update(testimonial);
        _context.SaveChanges();
        return RedirectToAction("TestimonialList");
    }
    [HttpGet]
    public IActionResult DeleteTestimonial(int id)
    {
        var value = _context.Testimonials.Find(id);
        _context.Testimonials.Remove(value);
        _context.SaveChanges();
        return RedirectToAction("TestimonialList");
    }

    [HttpGet]
    public IActionResult CreateTestimonialWithOpenAI()
    {
        return View("CreateTestimonialWithOpenAI");
    }

    [HttpPost]
    public async Task<IActionResult> CreateTestimonialWithOpenAI(bool generate = true)
    {
        const string systemPrompt = "Sen bir sigorta şirketi için müşteri deneyimi üreten bir asistansın.";
        const string prompt =
            "Bir sigorta şirketi için Türkçe 6 adet müşteri yorumu (testimonial) oluştur. " +
            "Her yorum için müşteri adı soyadı ve ünvanı olsun. " +
            "Her birini ayrı satırda yaz.";

        try
        {
            var text = await _openAI.ChatAsync(systemPrompt, prompt, temperature: 0.5);
            ViewBag.testimonials = text
                .Split('\n')
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x.TrimStart('1', '2', '3', '4', '5', '6', '.', ' '))
                .ToList();
        }
        catch (OpenAIException ex)
        {
            ViewBag.testimonials = new List<string> { "OpenAI'den cevap alınamadı. " + ex.Message };
        }

        return View("CreateTestimonialWithOpenAI");
    }
}
