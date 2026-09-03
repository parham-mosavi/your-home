using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.DTOs;

public record UserWithRoleDto(
    string UserName,
    string PhoneNumber,
    IEnumerable<string> Roles,
    string? ProfilePhotoUrl
);