using InsureYouAI.Dtos;
using InsureYouAI.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace InsureYouAI.Controllers
{
    public class RegisterController : Controller
    {
        private readonly UserManager<AppUser> _userManager;

        public RegisterController(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

        [HttpGet]
        public IActionResult CreateUser()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser(CreateUserRegisterDto createUserRegisterDto)
        {
            // 1. DTO üzerindeki [Required] ve [Range] gibi kısıtlamaları kontrol et
            if (!ModelState.IsValid)
            {
                return View(createUserRegisterDto);
            }

            // 2. Mantıksal kontrol (DTO'da IsTermsAccepted false gelirse)
            if (!createUserRegisterDto.IsTermsAccepted)
            {
                ModelState.AddModelError("IsTermsAccepted", "Kullanım şartlarını kabul etmeden devam edemezsiniz.");
                return View(createUserRegisterDto);
            }

            AppUser appUser = new AppUser()
            {
                Name = createUserRegisterDto.Name,
                Email = createUserRegisterDto.Email,
                SurName = createUserRegisterDto.Surname,
                UserName = createUserRegisterDto.UserName,
                ImageUrl = "Test",
                Description = "Açıklama",
            };

            // 3. Kullanıcıyı oluştur ve Identity sonuçlarını kontrol et
            var result = await _userManager.CreateAsync(appUser, createUserRegisterDto.Password);

            if (result.Succeeded)
            {
                return RedirectToAction("Index", "Login");
            }

            // 4. Eğer Identity tarafında hata varsa (şifre zayıfsa vs.) bunları Model'e ekle
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }

            return View(createUserRegisterDto);
        }

    }
}
