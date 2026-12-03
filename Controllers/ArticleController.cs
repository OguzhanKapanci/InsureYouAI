using InsureYouAI.Context;
using InsureYouAI.Entities;
using Microsoft.AspNetCore.Mvc;
using InsureYouAI.Services;
using Microsoft.AspNetCore.Authorization;

namespace InsureYouAI.Controllers;

[Authorize(Roles = AppRoles.Admin)]
public class ArticleController : Controller
{
    private readonly InsureContext _context;
    private readonly OpenAIService _openAI;

    public ArticleController(InsureContext context, OpenAIService openAI)
    {
        _context = context;
        _openAI = openAI;
    }

    public IActionResult ArticleList()
    {
        var values = _context.Articles.ToList();
        return View(values);
    }
    [HttpGet]
    public IActionResult CreateArticle()
    {
        return View();
    }
    [HttpPost]
    public IActionResult CreateArticle(Article article)
    {
        article.CreatedDate = DateTime.Now;
        _context.Articles.Add(article);
        _context.SaveChanges();
        return RedirectToAction("ArticleList");
    }

    [HttpGet]
    public IActionResult UpdateArticle(int id)
    {
        var value = _context.Articles.Find(id);
        return View(value);
    }
    [HttpPost]
    public IActionResult UpdateArticle(Article article)
    {
        _context.Articles.Update(article);
        _context.SaveChanges();
        return RedirectToAction("ArticleList");
    }
    [HttpGet]
    public IActionResult DeleteArticle(int id)
    {
        var value = _context.Articles.Find(id);
        _context.Articles.Remove(value);
        _context.SaveChanges();
        return RedirectToAction("ArticleList");
    }

    [HttpGet]
    public IActionResult CreateArticleWithOpenAI()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> CreateArticleWithOpenAI(string prompt)
    {
        const string systemPrompt = "Sen bir sigorta şirketi için çalışan, içerik yazarlığı yapan bir yapay zekasın. Kullanıcının verdiği özet ve anahtar kelimelere göre sigortacılık sektörüyle ilgili makale üret. En az 2000 karakter olsun.";

        try
        {
            ViewBag.article = await _openAI.ChatAsync(systemPrompt, prompt, temperature: 0.7);
        }
        catch (OpenAIException ex)
        {
            ViewBag.article = "Bir hata oluştu: " + ex.Message;
        }
        return View();
    }
}
