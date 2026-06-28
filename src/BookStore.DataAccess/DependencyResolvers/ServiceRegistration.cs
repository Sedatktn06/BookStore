using BookStore.DataAccess.Abstract;
using BookStore.DataAccess.Concrete.Contexts;
using BookStore.DataAccess.Concrete.EntityFramework.Repositories;
using BookStore.DataAccess.UnitOfWork;
using BookStore.Entities.Concrete;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BookStore.DataAccess.DependencyResolvers;

public static class ServiceRegistration
{
    public static IServiceCollection AddDataAccessServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<BookStoreDbContext>(options =>
        {
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
        });

        services.AddIdentityCore<ApplicationUser>(options => { 
            options.Password.RequireDigit = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireNonAlphanumeric = true;
            options.Password.RequiredLength = 8;

            options.User.RequireUniqueEmail = true;
        })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<BookStoreDbContext>()
            .AddDefaultTokenProviders();

        services.AddScoped<IBookDal, EfBookDal>();
        services.AddScoped<IUnitOfWork, EfUnitOfWork>();

        return services;
    }
}
