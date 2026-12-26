using Carter;
using EcommerceBusinessHub.API;
using Scalar.AspNetCore;

public partial class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();
        builder.Services.AddCarter();
        builder.Services.AddApiServices(builder.Configuration, builder.Environment);
        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference("/scalar/v1");

        }
      

        app.UseHttpsRedirection();
        app.UseCors("Ecommerce");
        app.UseStaticFiles();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapCarter();
        app.Run();
    }
}
