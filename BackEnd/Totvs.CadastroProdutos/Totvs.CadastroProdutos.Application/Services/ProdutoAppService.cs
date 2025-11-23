using Totvs.CadastroProdutos.Application.Dtos;
using Totvs.CadastroProdutos.Application.Interfaces;
using Totvs.CadastroProdutos.Application.Repositories;
using Totvs.CadastroProdutos.Domain.Entities;

namespace Totvs.CadastroProdutos.Application.Services
{
    public class ProdutoAppService : IProdutoAppService
    {
        private readonly IProdutoRepository _produtoRepository;

        public ProdutoAppService(IProdutoRepository produtoRepository)
        {
            _produtoRepository = produtoRepository;
        }

        public async Task<IEnumerable<ProdutoResponse>> GetAllAsync()
        {
            var produtos = await _produtoRepository.GetAllAsync();

            return produtos.Select(p => new ProdutoResponse
            {
                Id = p.Id,
                Nome = p.Nome,
                Descricao = p.Descricao,
                Preco = p.Preco,
                Ativo = p.Ativo,
                DataCadastro = p.DataCadastro
            });
        }

        public async Task<ProdutoResponse?> GetByIdAsync(int id)
        {
            var produto = await _produtoRepository.GetByIdAsync(id);

            if (produto is null)
                return null;

            return new ProdutoResponse
            {
                Id = produto.Id,
                Nome = produto.Nome,
                Descricao = produto.Descricao,
                Preco = produto.Preco,
                Ativo = produto.Ativo,
                DataCadastro = produto.DataCadastro
            };
        }

        public async Task<ProdutoResponse> CreateAsync(ProdutoRequest request)
        {
            var produto = new Produto(
                nome: request.Nome,
                preco: request.Preco,
                descricao: request.Descricao
            );

            if (!request.Ativo)
                produto.Desativar();

            await _produtoRepository.AddAsync(produto);
            await _produtoRepository.SaveChangesAsync();

            return new ProdutoResponse
            {
                Id = produto.Id,
                Nome = produto.Nome,
                Descricao = produto.Descricao,
                Preco = produto.Preco,
                Ativo = produto.Ativo,
                DataCadastro = produto.DataCadastro
            };
        }

        public async Task<bool> UpdateAsync(int id, ProdutoRequest request)
        {
            var produto = await _produtoRepository.GetByIdAsync(id);

            if (produto is null)
                return false;

            produto.AtualizarDados(request.Nome, request.Preco, request.Descricao);

            if (request.Ativo)
                produto.Ativar();
            else
                produto.Desativar();

            await _produtoRepository.UpdateAsync(produto);
            return await _produtoRepository.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var produto = await _produtoRepository.GetByIdAsync(id);

            if (produto is null)
                return false;

            await _produtoRepository.DeleteAsync(produto);
            return await _produtoRepository.SaveChangesAsync();
        }
    }
}
