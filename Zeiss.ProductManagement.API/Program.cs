
using Microsoft.EntityFrameworkCore;
using Zeiss.ProductManagement.Infrastructure.Persistence;
using Zeiss.ProductManagement.Application.Interfaces;
using Zeiss.ProductManagement.Application.Services;
using Zeiss.ProductManagement.Infrastructure.Repositories;

namespace Zeiss.ProductManagement.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Register Database Context
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection")));
            // Register Application Services
            builder.Services.AddScoped<IProductService, ProductService>();

            // Register Infrastructure Repositories
            builder.Services.AddScoped<IProductRepository, ProductRepository>();

            // Add services to the container.
            builder.Services.AddControllers();

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
