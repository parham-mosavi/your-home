
namespace api.DTOs;

public record RegisterDTO(
    string UserName,
    string FirstName,
    string LastName,
    [MaxLength(11),MinLength(11)]
    string PhoneNumber,
    string? Job,
    string Password,
    string ConfirmPassword
);



// public class RegisterDTO
// {
//     public string? UserName { get; set; }
//     public string? FirstName { get; set; }
//     public string? LastName { get; set; }
//     public string? PhoneNumber { get; set; }
//     public string? Password { get; set; }
//     public string? ConfirmPassword { get; set; }
// }