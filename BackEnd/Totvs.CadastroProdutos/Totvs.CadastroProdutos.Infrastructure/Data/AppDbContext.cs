using Microsoft.EntityFrameworkCore;
using Totvs.CadastroProdutos.Domain.Entities;

namespace Totvs.CadastroProdutos.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Produto> Produtos => Set<Produto>();
    }
}
