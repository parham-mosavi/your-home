using api.Interfaces;

namespace api.DTOs;

public static class Mappers
{
    // RegisterDto to Appuser
    public static AppUser RegisterToAppUser(RegisterDTO registerDTO)
    {
        AppUser buildingManeger = new AppUser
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
    public static LoggedInDto AppUserToLoggedinDto(AppUser appUser, string tokenValue)
    {
        LoggedInDto loggedInDto = new LoggedInDto
        {
            UserName = appUser.UserName,
            PhoneNumber = appUser.PhoneNumber,
            FirstName = appUser.FirstName,
            LastName = appUser.LastName,
            ProfilePhotoUrl = appUser.Photos.FirstOrDefault(photo => photo.IsMain)?.Url_165,
            Token = tokenValue

        };
        return loggedInDto;
    }

    // AppUser to MemberDto
    public static MemberDto AppUserToMemberDto(AppUser appUser)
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
            LastActive: DateTime.UtcNow,
            Photos: appUser.Photos
        );

        return memberDto;
    }

    public static Photo ConvertPhotoUrlsToPhoto(string[] photoUrls, bool isMain)
    {
        Photo photo = new Photo(
            Url_165: photoUrls[0],
            Url_256: photoUrls[1],
            Url_enlarged: photoUrls[2],
            IsMain: isMain
        );

        return photo;
    }
}