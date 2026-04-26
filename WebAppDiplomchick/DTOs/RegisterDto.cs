namespace WebAppDiplomchick.DTOs;

public class RegisterDto
{
    public string Login { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string ConfirmPassword { get; set; } = null!;
    public string? FullName { get; set; }
    public string? Email { get; set; }
}