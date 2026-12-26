using EcommerceBusinessHub.Application.Abstraction.IRepository;
using EcommerceBusinessHub.Persistence.Data;
using EcommerceBusinessHub.Persistence.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EcommerceBusinessHub.Persistence
{
    public  static class AssemblyReferences
    {
        public static IServiceCollection AddPersistenceServices(this IServiceCollection services,IConfiguration configuration)
        {
            services.AddDbContext<EcommerceBusinessHubContext>(x => 
            x.UseSqlServer(configuration.GetConnectionString("ECommerceContext")));
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IAddressRepository, AddressRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<IAuthRepository, AuthRepository>();
            services.AddScoped<ISubCategoryRepository, SubCategoryRepository>();
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<IProductDetailsRepository, ProductDetailsRepository>();
            services.AddScoped<ICartRepository, CartRepository>();
            services.AddScoped<ICartItemsRepository, CartItemsRepository>();
            services.AddScoped<IAppFileRepository, AppFileRepository>();
           
            return services;
        }

    }
}
