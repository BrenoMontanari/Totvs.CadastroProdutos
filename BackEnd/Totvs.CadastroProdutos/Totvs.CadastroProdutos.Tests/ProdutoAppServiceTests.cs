using Moq;
using Totvs.CadastroProdutos.Application.Dtos;
using Totvs.CadastroProdutos.Application.Repositories;
using Totvs.CadastroProdutos.Application.Services;
using Totvs.CadastroProdutos.Domain.Entities;
using Xunit;

namespace Totvs.CadastroProdutos.Tests.Application.Services
{
    public class ProdutoAppServiceTests
    {
        private readonly Mock<IProdutoRepository> _produtoRepositoryMock;
        private readonly ProdutoAppService _produtoAppService;

        public ProdutoAppServiceTests()
        {
            _produtoRepositoryMock = new Mock<IProdutoRepository>();
            _produtoAppService = new ProdutoAppService(_produtoRepositoryMock.Object);
        }

        #region Helpers

        private Produto CriarProduto(
            int id = 1,
            string nome = "Produto Teste",
            decimal preco = 10m,
            string descricao = "Descrição teste",
            bool ativo = true)
        {
            var produto = new Produto(nome, preco, descricao);

            typeof(Produto)
                .GetProperty(nameof(Produto.Id))!
                .SetValue(produto, id);

            if (!ativo)
                produto.Desativar();

            return produto;
        }

        #endregion

        [Fact]
        public async Task GetAllAsync_DeveRetornarListaDeProdutoResponse()
        {
            // Arrange
            var produtos = new List<Produto>
            {
                CriarProduto(1, "Produto 1", 10m),
                CriarProduto(2, "Produto 2", 20m)
            };

            _produtoRepositoryMock
                .Setup(r => r.GetAllAsync())
                .ReturnsAsync(produtos);

            // Act
            var result = await _produtoAppService.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            var list = result.ToList();
            Assert.Equal(2, list.Count);

            Assert.Equal("Produto 1", list[0].Nome);
            Assert.Equal(10m, list[0].Preco);
            Assert.Equal(1, list[0].Id);

            Assert.Equal("Produto 2", list[1].Nome);
            Assert.Equal(20m, list[1].Preco);
            Assert.Equal(2, list[1].Id);

            _produtoRepositoryMock.Verify(r => r.GetAllAsync(), Times.Once);
        }

        [Fact]
        public async Task GetByIdAsync_QuandoProdutoExiste_DeveRetornarProdutoResponse()
        {
            // Arrange
            var produto = CriarProduto(5, "Mouse", 150m);

            _produtoRepositoryMock
                .Setup(r => r.GetByIdAsync(5))
                .ReturnsAsync(produto);

            // Act
            var result = await _produtoAppService.GetByIdAsync(5);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(5, result!.Id);
            Assert.Equal("Mouse", result.Nome);
            Assert.Equal(150m, result.Preco);

            _produtoRepositoryMock.Verify(r => r.GetByIdAsync(5), Times.Once);
        }

        [Fact]
        public async Task GetByIdAsync_QuandoProdutoNaoExiste_DeveRetornarNull()
        {
            // Arrange
            _produtoRepositoryMock
                .Setup(r => r.GetByIdAsync(It.IsAny<int>()))
                .ReturnsAsync((Produto?)null);

            // Act
            var result = await _produtoAppService.GetByIdAsync(99);

            // Assert
            Assert.Null(result);
            _produtoRepositoryMock.Verify(r => r.GetByIdAsync(99), Times.Once);
        }

        [Fact]
        public async Task CreateAsync_DeveAdicionarProdutoESalvarAlteracoes()
        {
            // Arrange
            var request = new ProdutoRequest
            {
                Nome = "Teclado",
                Descricao = "Teclado mecânico",
                Preco = 300m,
                Ativo = true
            };

            Produto? capturado = null;

            _produtoRepositoryMock
                .Setup(r => r.AddAsync(It.IsAny<Produto>()))
                .Callback<Produto>(p => capturado = p)
                .Returns(Task.CompletedTask);

            _produtoRepositoryMock
                .Setup(r => r.SaveChangesAsync())
                .ReturnsAsync(true);

            // Act
            var result = await _produtoAppService.CreateAsync(request);

            // Assert
            Assert.NotNull(result);
            Assert.NotNull(capturado);

            Assert.Equal(capturado!.Nome, result.Nome);
            Assert.Equal(capturado.Preco, result.Preco);
            Assert.Equal(capturado.Descricao, result.Descricao);
            Assert.Equal(capturado.Ativo, result.Ativo);

            _produtoRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Produto>()), Times.Once);
            _produtoRepositoryMock.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_QuandoProdutoExiste_DeveAtualizarERetornarTrue()
        {
            // Arrange
            var produto = CriarProduto(1, "Antigo", 50m, "Desc antiga");

            _produtoRepositoryMock
                .Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(produto);

            _produtoRepositoryMock
                .Setup(r => r.UpdateAsync(produto))
                .Returns(Task.CompletedTask);

            _produtoRepositoryMock
                .Setup(r => r.SaveChangesAsync())
                .ReturnsAsync(true);

            var request = new ProdutoRequest
            {
                Nome = "Novo nome",
                Descricao = "Nova desc",
                Preco = 99m,
                Ativo = false
            };

            // Act
            var result = await _produtoAppService.UpdateAsync(1, request);

            // Assert
            Assert.True(result);
            Assert.Equal("Novo nome", produto.Nome);
            Assert.Equal("Nova desc", produto.Descricao);
            Assert.Equal(99m, produto.Preco);
            Assert.False(produto.Ativo);

            _produtoRepositoryMock.Verify(r => r.GetByIdAsync(1), Times.Once);
            _produtoRepositoryMock.Verify(r => r.UpdateAsync(produto), Times.Once);
            _produtoRepositoryMock.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_QuandoProdutoNaoExiste_DeveRetornarFalse()
        {
            // Arrange
            _produtoRepositoryMock
                .Setup(r => r.GetByIdAsync(It.IsAny<int>()))
                .ReturnsAsync((Produto?)null);

            var request = new ProdutoRequest
            {
                Nome = "Novo",
                Preco = 10m
            };

            // Act
            var result = await _produtoAppService.UpdateAsync(123, request);

            // Assert
            Assert.False(result);

            _produtoRepositoryMock.Verify(r => r.GetByIdAsync(123), Times.Once);
            _produtoRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Produto>()), Times.Never);
            _produtoRepositoryMock.Verify(r => r.SaveChangesAsync(), Times.Never);
        }

        [Fact]
        public async Task DeleteAsync_QuandoProdutoExiste_DeveRemoverERetornarTrue()
        {
            // Arrange
            var produto = CriarProduto(10, "Produto X", 20m);

            _produtoRepositoryMock
                .Setup(r => r.GetByIdAsync(10))
                .ReturnsAsync(produto);

            _produtoRepositoryMock
                .Setup(r => r.DeleteAsync(produto))
                .Returns(Task.CompletedTask);

            _produtoRepositoryMock
                .Setup(r => r.SaveChangesAsync())
                .ReturnsAsync(true);

            // Act
            var result = await _produtoAppService.DeleteAsync(10);

            // Assert
            Assert.True(result);

            _produtoRepositoryMock.Verify(r => r.GetByIdAsync(10), Times.Once);
            _produtoRepositoryMock.Verify(r => r.DeleteAsync(produto), Times.Once);
            _produtoRepositoryMock.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_QuandoProdutoNaoExiste_DeveRetornarFalse()
        {
            // Arrange
            _produtoRepositoryMock
                .Setup(r => r.GetByIdAsync(It.IsAny<int>()))
                .ReturnsAsync((Produto?)null);

            // Act
            var result = await _produtoAppService.DeleteAsync(999);

            // Assert
            Assert.False(result);

            _produtoRepositoryMock.Verify(r => r.GetByIdAsync(999), Times.Once);
            _produtoRepositoryMock.Verify(r => r.DeleteAsync(It.IsAny<Produto>()), Times.Never);
            _produtoRepositoryMock.Verify(r => r.SaveChangesAsync(), Times.Never);
        }
    }
}