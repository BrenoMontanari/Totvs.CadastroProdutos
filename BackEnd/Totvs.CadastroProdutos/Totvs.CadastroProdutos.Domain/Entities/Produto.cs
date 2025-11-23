namespace Totvs.CadastroProdutos.Domain.Entities
{
    public class Produto
    {
        public int Id { get; private set; }

        public string Nome { get; private set; } = string.Empty;

        public string? Descricao { get; private set; }

        public decimal Preco { get; private set; }

        public bool Ativo { get; private set; } = true;

        public DateTime DataCadastro { get; private set; } = DateTime.UtcNow;

        public Produto(string nome, decimal preco, string? descricao = null)
        {
            AtualizarDados(nome, preco, descricao);
            Ativo = true;
            DataCadastro = DateTime.UtcNow;
        }

        public void AtualizarDados(string nome, decimal preco, string? descricao = null)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("Nome do produto é obrigatório.", nameof(nome));

            if (preco <= 0)
                throw new ArgumentException("Preço deve ser maior que zero.", nameof(preco));

            Nome = nome;
            Preco = preco;
            Descricao = descricao;
        }

        public void Desativar() => Ativo = false;
        public void Ativar() => Ativo = true;
    }
}
