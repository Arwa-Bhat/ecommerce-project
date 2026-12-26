using ECommerce.Application.Services;
using EcommerceBusinessHub.Application.Abstraction.IService;
using EcommerceBusinessHub.Application.Service;
using Microsoft.Extensions.DependencyInjection;

namespace EcommerceBusinessHub.Application
{
    public static class AssemblyReferences
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IAddressService, AddressService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<ISubCategoryService, SubCategoryService>();
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IProductDetailsService, ProductDetailsService>();
            services.AddScoped<ICartService, CartService>();
          
            //services.AddScoped<ICartItemsService, cartitemser>();
            services.AddAutoMapper(cfg => { }, typeof(MapperProfile.CategoryProfile));
            return services;
        }

    }
}
