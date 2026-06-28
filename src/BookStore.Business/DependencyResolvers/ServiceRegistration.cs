using BookStore.Business.Abstract;
using BookStore.Business.Concrete;
using BookStore.Business.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BookStore.Business.DependencyResolvers;

public static class ServiceRegistration
{
    public static IServiceCollection AddBusinessServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IBookService, BookManager>();

        services.AddScoped<IAuthService, AuthManager>();
        services.AddScoped<ITokenService,JwtTokenManager>();

        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));

        services.AddAutoMapper(cfg => cfg.AddMaps(typeof(ServiceRegistration).Assembly));
        return services;
    }
}
    