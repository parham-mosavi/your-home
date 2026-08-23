using api.Interfaces;

namespace api.DTOs;

public static class Mappers
{
    // RegisterDto to Appuser
    public static Models.AppUser RegisterToAppUser(RegisterDTO registerDTO)
    {
        Models.AppUser buildingManeger = new Models.AppUser
        {
            UserName = registerDTO.UserName,
            FirstName = registerDTO.FirstName,
            LastName = registerDTO.LastName,
            PhoneNumber = registerDTO.PhoneNumber,
            LastActive = DateTime.UtcNow
        };

        return buildingManeger;
    }

    // AppUser to LoggedinDto
    public static LoggedInDto AppUserToLoggedinDto(Models.AppUser appUser, string tokenValue)
    {
        LoggedInDto loggedInDto = new LoggedInDto
        {
            UserName = appUser.UserName,
            PhoneNumber = appUser.PhoneNumber,
            FirstName = appUser.FirstName,
            LastName = appUser.LastName,
            Token = tokenValue

        };
        return loggedInDto;
    }

    // AppUser to MemberDto
    public static MemberDto AppUserToMemberDto(Models.AppUser appUser)
    {
        MemberDto memberDto = new MemberDto(
            UserName: appUser.UserName!,
            FirstName: appUser.FirstName,
            LastName: appUser.LastName,
            PhoneNumber: appUser.PhoneNumber!,
            City: appUser.City,
            Country: appUser.Country,
            Address: appUser.Address,
            PostCode: appUser.PostCode,
            Floor: appUser.Floor,
            Unit: appUser.Unit,
            Job: appUser.Job,
            LastActive: appUser.LastActive
        );

        return memberDto;
    }

    // public static LoggedInTecDto TechnicianToLoggedInTecDto(Technician technician)
    // {
    //     LoggedInTecDto loggedInTecDto = new LoggedInTecDto(
    //         PhoneNumber: technician.PhoneNumber,
    //         Technique: technician.Technique,
    //         Country: technician.Country,
    //         // Token: tokenValue,
    //         City: technician.City
    //     );

    //     return loggedInTecDto;
    // }
}