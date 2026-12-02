using System.ComponentModel.DataAnnotations;

namespace BeFitAPI.DTOs;

public class CreateUser
{
    [Required(ErrorMessage = "Podaj adres e-mail.")]
    [EmailAddress(ErrorMessage = "Podaj poprawny adres e-mail.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Podaj hasło.")]
    public string Password { get; set; } = "";
}

public class LoginUser
{
    [Required(ErrorMessage = "Podaj adres e-mail.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Podaj hasło.")]
    public string Password { get; set; } = "";
}

public record ShowUser(string Id, string Email, IList<string> Roles);

public record AuthenticationResponse(string Token, DateTime Expiration, IList<string> Roles);