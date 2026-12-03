using InsureYouAI.Context;
using InsureYouAI.Entities;
using InsureYouAI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InsureYouAI.Controllers;

[Authorize(Roles = AppRoles.Admin)]
public class AppUserController : Controller
{
    private readonly UserManager<AppUser> _userManager;
    private readonly InsureContext _context;
    private readonly OpenAIService _openAI;

    public AppUserController(UserManager<AppUser> userManager, InsureContext context, OpenAIService openAI)
    {
        _userManager = userManager;
        _context = context;
        _openAI = openAI;
    }

    public IActionResult UserList()
    {
        var values = _userManager.Users.ToList();
        return View(values);
    }

    public async Task<IActionResult> UserProfileWithAI(string id)
    {
        var user = await LoadUserAsync(id);
        if (user == null)
        {
            return NotFound("Sistemde bu ID ile eşleşen bir kullanıcı bulunamadı.");
        }

        var articles = await _context.Articles
            .Where(x => x.AppUserId == id)
            .Select(y => y.Content)
            .ToListAsync();

        if (articles.Count == 0)
        {
            ViewBag.AIResult = "Bu kullanıcıya ait analiz yapılacak makale bulunamadı!";
            return View();
        }

        var allArticles = string.Join("\n\n", articles);

        var prompt = $@" Sen bir sigorta şirketinde uzman bir içerik analistisin. Elinizde, bir sigorta şirketinin çalışanının yazdığı tüm makaleler var. Bu makaleler üzerinden çalışanın içerik üretim tarzını analiz et. 
                         Analiz Başlıkları:
                            1.) Konu çeşitliliği ve odak alanları (sağlık, hayat, kasko, tamamlayıcı, Bes vb. 
                            2.) Hedef kitle tahmini (bireysel/kurumsal, segment, persona
                            3.) Dil ve anlatım tarzı (tekniklik seviyesi, okunabilirlik, ikna gücü)
                            4.) Sigorta terimlerini kullanma ve doğruluk düzeyi
                            5.) Müşteri ihtiyaçlarına ve risk yönetimine odaklanma
                            6.) Pazarlama/satış vurgusu, CTA netliği
                            7.) Geliştirilmesi gereken alanlar ve net aksiyon maddeleri
                            
                            Makaleler:

                            {allArticles}
                            
                            Lütfen çıktıyı profosyonel rapor formatında, madde madde ve en sonda 5 maddelik aksiyon listesi ile ver.
        ";

        ViewBag.AIResult = await AskAIAsync("Sen sigorta sektöründe içerik analizi yapan bir uzmansın.", prompt);
        return View();
    }

    public async Task<IActionResult> UserCommentsProfileWithAI(string id)
    {
        var user = await LoadUserAsync(id);
        if (user == null)
        {
            return NotFound("Sistemde bu ID ile eşleşen bir kullanıcı bulunamadı.");
        }

        var comments = await _context.Comments
            .Where(x => x.AppUserId == id)
            .Select(y => y.CommentDetail)
            .ToListAsync();

        if (comments.Count == 0)
        {
            ViewBag.AIResult = "Bu kullanıcıya ait analiz yapılacak yorum bulunamadı!";
            return View();
        }

        var allComments = string.Join("\n\n", comments);

        var prompt = $@" Sen kullanıcı davranış analizi yapan bir yapay zeka uzmanısın. Aşşağıdaki Yorumlara göre kullanıcıyı değerlendir.
                         Analiz Başlıkları:
                            1.)  Genel duygu durumu(pozitif,negatif,nötr)
                            2.)  Toksik içerik var mı? (örnekleriyle)
                            3.)  İlgi alanları / konu başlıkları
                            4.)  İletişim tarzı (samimi, resmi, agresif vb.)
                            5.)  Geliştirilmesi gereken iletişim alanları
                            6.)  5 maddelik kısa özet

                            Yorumlar:

                            {allComments}
        ";

        ViewBag.AIResult = await AskAIAsync("Sen kullanıcı yorum analizi yapan bir uzmansın.", prompt);
        return View();
    }

    /// <summary>Kullanıcıyı bulur ve profil kartı için ViewBag'i doldurur.</summary>
    private async Task<AppUser?> LoadUserAsync(string id)
    {
        if (string.IsNullOrEmpty(id))
        {
            return null;
        }

        var user = await _userManager.FindByIdAsync(id);
        if (user != null)
        {
            ViewBag.name = user.Name;
            ViewBag.surname = user.SurName;
            ViewBag.imageUrl = user.ImageUrl;
            ViewBag.description = user.Description;
            ViewBag.city = user.City;
            ViewBag.education = user.Education;
            ViewBag.title = user.Title;
        }
        return user;
    }

    private async Task<string> AskAIAsync(string systemPrompt, string prompt)
    {
        try
        {
            var result = await _openAI.ChatAsync(systemPrompt, prompt, temperature: 0.2, maxTokens: 1000);
            return string.IsNullOrWhiteSpace(result) ? "Boş yanıt döndü." : result;
        }
        catch (OpenAIException ex)
        {
            return ex.Message;
        }
    }
}
