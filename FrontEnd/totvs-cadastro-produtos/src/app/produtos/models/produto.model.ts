export interface Produto {
  id: number;
  nome: string;
  descricao?: string | null;
  preco: number;
  ativo: boolean;
  dataCadastro: string;
}

export interface ProdutoRequest {
  nome: string;
  descricao?: string | null;
  preco: number;
  ativo: boolean;
}
