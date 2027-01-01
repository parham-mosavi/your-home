using api.Enums;

namespace api.DTOs;

public static class Mappers
{
    // RegisterDto to Appuser
    public static AppUser RegisterToAppUser(RegisterDTO registerDTO)
    {
        AppUser buildingManeger = new AppUser
        {
            UserName = registerDTO.PhoneNumber,
            PhoneNumber = registerDTO.PhoneNumber,
            Job = registerDTO.Job!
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
            AboutMe: appUser.AboutMe,
            City: appUser.City,
            Country: appUser.Country,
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

    public static Building ConvertAddBuildingDtoToBuilding(AddBuildingDto userInpot, ObjectId managerId)
    {
        List<Unit> units = Enumerable
        .Range(1, userInpot.AllUnit)
        .Select(i => new Unit(
            PhoneNumber: null,
            UnitNumber: i,
            Debt: 0,
            ResidentId: null,
            ResidentCount: 0
        ))
        .ToList();

        Building building = new Building
        {
            Id = ObjectId.GenerateNewId(),
            BuildingName = userInpot.BuildingName,
            City = userInpot.City,
            Country = userInpot.Country,
            Address = userInpot.Address,
            PostCode = userInpot.PostCode,
            Plaque = userInpot.Plaque,
            Floors = userInpot.Floors,
            AllUnit = userInpot.AllUnit,
            Units = units,
            Managers = [managerId]
        };

        return building;
    }

    public static ShowBuildingDto ConvertBuildingToShowBuildingDto(Building building, AccessMode accessMode)
    {
        ShowBuildingDto showBuildingDto = new ShowBuildingDto(
            Id: building.Id.ToString(),
            BuildingName: building.BuildingName,
            City: building.City,
            Country: building.Country,
            Address: building.Address,
            PostCode: building.PostCode,
            Plaque: building.Plaque,
            Floors: building.Floors,
            AllUnit: building.AllUnit,
            AccessMode: accessMode
        );

        return showBuildingDto;
    }

    // public static ShowBuildingForManager ConvertBuildingToShowBuildingForManager(Building building)
    // {
    //     ShowBuildingForManager buildingForManager = new ShowBuildingForManager
    //     (
    //         BuildingName: building.BuildingName,
    //         City: building.City,
    //         Country: building.Country,
    //         Address: building.Address,
    //         PostCode: building.PostCode,
    //         Plaque: building.Plaque,
    //         Floors: building.Floors,
    //         AllUnit: building.AllUnit,
    //         Units: building.Units,
    //         Managers: building.Managers
    //     );
    //     return buildingForManager;
    // }

    public static ShowBuildingForManager ConvertBuildingToShowBuildingForManager(Building building)
    {
        ShowBuildingForManager buildingForManager = new ShowBuildingForManager
        (
            BuildingName: building.BuildingName,
            City: building.City,
            Country: building.Country,
            Address: building.Address,
            PostCode: building.PostCode,
            Plaque: building.Plaque,
            Floors: building.Floors,
            AllUnit: building.AllUnit,
            Units: building.Units.Select(u =>
                new ShowbuildingForResident(
                    u.PhoneNumber,
                    u.UnitNumber,
                    u.Debt,
                    u.ResidentCount
                )
            ).ToList(),

            Managers: building.Managers
        );

        return buildingForManager;
    }

    public static ShowbuildingForResident ConvertBuildingToShowBuildingForResident(Unit unit)
    {
        ShowbuildingForResident showbuildingForResident = new(
            PhoneNumber: unit.PhoneNumber,
            UnitNumber: unit.UnitNumber,
            Debt: unit.Debt,
            ResidentCount: unit.ResidentCount
        );

        return showbuildingForResident;
    }
}

// public record Unit(
//     string? PhoneNumber,
//     int UnitNumber,
//     int Debt,
//     ObjectId? ResidentId,
//     int ResidentCount
// );

// namespace api.DTOs;

// public record ShowbuildingForResident
// (
//     string? PhoneNumber,
//     int UnitNumber,
//     int Debt,
//     int ResidentCount
// );