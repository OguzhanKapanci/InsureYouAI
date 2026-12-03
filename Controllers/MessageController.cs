using InsureYouAI.Services;
using Microsoft.AspNetCore.Authorization;
using InsureYouAI.Context;
using InsureYouAI.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InsureYouAI.Controllers;

[Authorize(Roles = AppRoles.Admin)]
public class MessageController : Controller
{
    private readonly InsureContext _context;
    //Dependency Injection = uzun vadede sürdürülebilir kod yazmayı sağlar..
    public MessageController(InsureContext context)
    {
        _context = context;
    }

    public IActionResult MessageList()
    {
        var values = _context.Messages.ToList();
        return View(values);
    }
    [HttpGet]
    public IActionResult CreateMessage()
    {
        return View();
    }
    [HttpPost]
    public IActionResult CreateMessage(Message message)
    {
        message.IsRead = false;
        message.SendDate = DateTime.Now;
        _context.Messages.Add(message);
        _context.SaveChanges();
        return RedirectToAction("MessageList");
    }

    [HttpGet]
    public IActionResult UpdateMessage(int id)
    {
        var value = _context.Messages.Find(id);
        return View(value);
    }
    [HttpPost]
    public IActionResult UpdateMessage(Message message)
    {
        _context.Messages.Update(message);
        _context.SaveChanges();
        return RedirectToAction("MessageList");
    }
    [HttpGet]
    public IActionResult DeleteMessage(int id)
    {
        var value = _context.Messages.Find(id);
        _context.Messages.Remove(value);
        _context.SaveChanges();
        return RedirectToAction("MessageList");
    }
}

