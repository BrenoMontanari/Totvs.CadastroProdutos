using Microsoft.EntityFrameworkCore;
using System;
using Totvs.CadastroProdutos.Application.Repositories;
using Totvs.CadastroProdutos.Domain.Entities;
using Totvs.CadastroProdutos.Infrastructure.Data;

namespace Totvs.CadastroProdutos.Infrastructure.Repositories
{
    public class ProdutoRepository : IProdutoRepository
    {
        private readonly AppDbContext _context;

        public ProdutoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Produto>> GetAllAsync()
        {
            return await _context.Produtos.AsNoTracking().ToListAsync();
        }

        public async Task<Produto?> GetByIdAsync(int id)
        {
            return await _context.Produtos.FindAsync(id);
        }

        public async Task AddAsync(Produto produto)
        {
            await _context.Produtos.AddAsync(produto);
        }

        public Task UpdateAsync(Produto produto)
        {
            _context.Produtos.Update(produto);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(Produto produto)
        {
            _context.Produtos.Remove(produto);
            return Task.CompletedTask;
        }

        public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
