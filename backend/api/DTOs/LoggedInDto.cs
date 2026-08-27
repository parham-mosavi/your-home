namespace api.DTOs;

public class LoggedInDto
{
    public string? Token { get; set; }
    public string? UserName { get; init; }
    public string? FirstName { get; init; }
    public string? LastName { get; init; }
    public string? PhoneNumber { get; set; }
    public List<string> Errors { get; set; } = [];
    public bool IsWrongCreds { get; set; }
    public string? ProfilePhotoUrl { get; init; }
}