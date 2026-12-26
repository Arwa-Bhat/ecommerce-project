
using EcommerceBusinessHub.Application.Abstraction.IAppEncryption;
using EcommerceBusinessHub.Application.Abstraction.IContextService;
using EcommerceBusinessHub.Application.Abstraction.IJwtProvider;
using EcommerceBusinessHub.Application.Abstraction.IStorageService;
using EcommerceBusinessHub.Infrastructure.StorsgeService;
using Microsoft.Extensions.DependencyInjection;

namespace EcommerceBusinessHub.Infrastructure
{
    public static class AssemblyReferences
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, string webRootPath, bool isDevelopment)
        {
            services.AddSingleton<IStorageService>(new LocalStorageService(webRootPath));
            services.AddScoped<IAppEncryption, EcommerceBusinessHub.Infrastructure.AppEncryption.AppEncryption>();
            services.AddScoped<IJwtProvider, EcommerceBusinessHub.Infrastructure.JwtProvider.JwtProvider>();
            services.AddScoped<IContextService, EcommerceBusinessHub.Infrastructure.ContextService.ContextService>();
            return services;
        }
    }
}
