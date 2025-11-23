using Totvs.CadastroProdutos.Application.Dtos;

namespace Totvs.CadastroProdutos.Application.Interfaces
{
    public interface IProdutoAppService
    {
        Task<IEnumerable<ProdutoResponse>> GetAllAsync();
        Task<ProdutoResponse?> GetByIdAsync(int id);
        Task<ProdutoResponse> CreateAsync(ProdutoRequest request);
        Task<bool> UpdateAsync(int id, ProdutoRequest request);
        Task<bool> DeleteAsync(int id);
    }
}
