using EcommerceBusinessHub.Application;
using EcommerceBusinessHub.Infrastructure;
using EcommerceBusinessHub.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace EcommerceBusinessHub.API
{
    public static class AssemblyReferences
    {
        public static IServiceCollection AddApiServices(this IServiceCollection services,IConfiguration configuration,IWebHostEnvironment environment)
        {
            services.AddApplicationServices();
            services.AddHttpContextAccessor();
            services.AddAuthorization();
            services.AddCors(option =>
            {
                option.AddPolicy("Ecommerce", builder =>
                {
                    builder.AllowAnyOrigin();
                    builder.AllowAnyMethod();
                    builder.AllowAnyHeader();

                });
            });
            services.AddInfrastructureServices(environment.WebRootPath,environment.IsDevelopment());
            services.AddPersistenceServices(configuration);
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = configuration["JWT:Issuer"],
                    ValidAudience = configuration["JWT:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JWT:Secret"]))
                };
                options.Events = new JwtBearerEvents
                {
                    OnChallenge = context =>
                    {
                        context.HandleResponse();
                        context.Response.StatusCode = 401;
                        context.Response.ContentType = "application/json";
                        return context.Response.WriteAsync("{\"Error\" : \" You are not authorized to access this resource.Please login again...\"}");
                    }
                };
            });
            return services;
        }
    }
}
