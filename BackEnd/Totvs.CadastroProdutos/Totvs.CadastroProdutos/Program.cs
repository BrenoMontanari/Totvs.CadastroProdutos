using Microsoft.EntityFrameworkCore;
using Totvs.CadastroProdutos.Application.Interfaces;
using Totvs.CadastroProdutos.Application.Repositories;
using Totvs.CadastroProdutos.Application.Services;
using Totvs.CadastroProdutos.Infrastructure.Data;
using Totvs.CadastroProdutos.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore.InMemory;

namespace Totvs.CadastroProdutos.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAngularClient",
                    policy =>
                    {
                        policy.WithOrigins("http://localhost:4200") 
                              .AllowAnyHeader()
                              .AllowAnyMethod();
                    });
            });

            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseInMemoryDatabase("ProdutosDb"));

            builder.Services.AddScoped<IProdutoRepository, ProdutoRepository>();
            builder.Services.AddScoped<IProdutoAppService, ProdutoAppService>();

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                if (!db.Produtos.Any())
                {
                    db.Produtos.AddRange(
                        new Domain.Entities.Produto("Teclado", 350m, "Teclado mecânico"),
                        new Domain.Entities.Produto("Mouse", 150m, "Mouse gamer"),
                        new Domain.Entities.Produto("Monitor", 900m, "Monitor 24\"")
                    );

                    db.SaveChanges();
                }
            }

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseCors("AllowAngularClient");

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
