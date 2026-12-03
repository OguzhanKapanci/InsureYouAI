using InsureYouAI.Context;
using InsureYouAI.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InsureYouAI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace InsureYouAI.Controllers;

public class BlogController : Controller
{
    private readonly InsureContext _context;
    private readonly UserManager<AppUser> _userManager;
    private readonly CommentModerationService _moderation;

    public BlogController(InsureContext context, UserManager<AppUser> userManager, CommentModerationService moderation)
    {
        _context = context;
        _userManager = userManager;
        _moderation = moderation;
    }

    public IActionResult BlogList()
    {
        return View();
    }

    public async Task<IActionResult> BlogDetail(int id)
    {
        ViewBag.i = id;

        var comments = await _context.Comments
            .Include(x => x.AppUser) // Kullanıcı adını görmek için
            .Where(x => x.ArticleId == id)
            .OrderByDescending(x => x.CommentDate)
            .ToListAsync();

        return View(comments);
    }
    [HttpGet]
    public PartialViewResult AddComment(int id)
    {
        ViewBag.ArticleId = id;
        return PartialView();
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddComment(Comment comment)
    {
        var userId = _userManager.GetUserId(User);
        if (userId == null)
        {
            return Challenge();
        }

        comment.CommentDate = DateTime.Now;
        comment.AppUserId = userId;
        comment.CommentStatus = "Onaylandı";

        var moderation = await _moderation.AnalyzeAsync(comment.CommentDetail);
        if (moderation is { IsToxic: true })
        {
            TempData["CommentError"] = "Yorumunuz uygunsuz içerik filtresine takıldı ve yayınlanmadı.";
            return RedirectToAction("BlogDetail", new { id = comment.ArticleId });
        }

        _context.Comments.Add(comment);
        await _context.SaveChangesAsync();
        return RedirectToAction("BlogDetail", new { id = comment.ArticleId });
    }
}
