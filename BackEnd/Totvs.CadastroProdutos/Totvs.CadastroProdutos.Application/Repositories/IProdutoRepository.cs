using Totvs.CadastroProdutos.Domain.Entities;

namespace Totvs.CadastroProdutos.Application.Repositories
{
    public interface IProdutoRepository
    {
        Task<List<Produto>> GetAllAsync();
        Task<Produto?> GetByIdAsync(int id);
        Task AddAsync(Produto produto);
        Task UpdateAsync(Produto produto);
        Task DeleteAsync(Produto produto);
        Task<bool> SaveChangesAsync();
    }
}
