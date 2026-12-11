
namespace api.Extensions;

public static class RepositoryServiceExtensions
{
    public static IServiceCollection AddRepositoryService(this IServiceCollection services)
    {
        services.AddScoped<ITecAccountRepository, TecAccountRepository>();
        services.AddScoped<IBMAccountRepository, BMAccountRepository>();
        services.AddScoped<IMemberRepository, MemberRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IAccountRepository, AccountRepository>();
        services.AddScoped<IAdminRepository, AdminRepository>();
        services.AddScoped<IBuildingRepository, BuildingRepository>();

        services.AddScoped<IPhotoService, PhotoService>();
        services.AddScoped<IPhotoModifySaveService, PhotoModifySaveService>();
        services.AddScoped<ITokenService, TokenService>();

        return services;
    }
}
