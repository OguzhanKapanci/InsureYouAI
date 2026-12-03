using InsureYouAI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InsureYouAI.Controllers;

[Authorize(Roles = AppRoles.Admin)]
public class ImageAIController : Controller
{
    private readonly OpenAIService _openAI;

    public ImageAIController(OpenAIService openAI)
    {
        _openAI = openAI;
    }

    [HttpGet]
    public IActionResult CreateImageWithOpenAI()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> CreateImageWithOpenAI(string prompt)
    {
        try
        {
            var imageUrl = await _openAI.CreateImageAsync(prompt);
            return View(model: imageUrl);
        }
        catch (OpenAIException ex)
        {
            ViewBag.error = ex.Message;
            return View();
        }
    }
}
