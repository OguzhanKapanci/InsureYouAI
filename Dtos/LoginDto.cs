using System.ComponentModel.DataAnnotations;

namespace InsureYouAI.Dtos;

public class LoginDto
{
    [Required(ErrorMessage = "Kullanıcı adı boş bırakılamaz")]
    public string UserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifre alanı boş bırakılamaz")]
    public string Password { get; set; } = string.Empty;

    public bool RememberMe { get; set; }
}
