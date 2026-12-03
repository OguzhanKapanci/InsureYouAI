using System.ComponentModel.DataAnnotations;

namespace InsureYouAI.Dtos;

public class CreateUserRegisterDto
{
    [Required(ErrorMessage = "Ad alanı boş bırakılamaz")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Soyad alanı boş bırakılamaz")]
    public string Surname { get; set; } = string.Empty;

    [Required(ErrorMessage = "Kullanıcı adı boş bırakılamaz")]
    public string UserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email adresi boş bırakılamaz")]
    [EmailAddress(ErrorMessage = "Geçerli bir email adresi giriniz")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifre alanı boş bırakılamaz")]
    public string Password { get; set; } = string.Empty;
    public bool IsTermsAccepted { get; set; }
}