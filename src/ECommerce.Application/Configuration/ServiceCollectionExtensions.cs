using ECommerce.Application.Services;
using ECommerce.Application.Mappings;
using ECommerce.Application.Validators;
using ECommerce.Application.Behaviors;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace ECommerce.Application.Configuration;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddAutoMapper(typeof(MappingProfile));
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssemblyContaining<CreateProductValidator>();
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        });
        services.AddValidatorsFromAssemblyContaining<CreateProductValidator>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IAuthenticationService, AuthenticationService>();

        return services;
    }

    public static IServiceCollection AddJwtTokenService(this IServiceCollection services, string secretKey, int expirationMinutes = 60)
    {
        services.AddScoped<IJwtTokenService>(_ => new JwtTokenService(secretKey, expirationMinutes));
        return services;
    }
}
