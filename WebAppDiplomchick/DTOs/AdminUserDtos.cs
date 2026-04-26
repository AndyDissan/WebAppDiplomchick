namespace WebAppDiplomchick.DTOs;

public class AdminUserReadDto
{
    public int Id { get; set; }
    public string Login { get; set; } = null!;
    public string Role { get; set; } = null!;
}

public class UpdateUserRoleDto
{
    public string Role { get; set; } = null!;
}
