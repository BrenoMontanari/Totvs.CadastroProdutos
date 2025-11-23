import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { ProdutosService } from '../../../core/services/produtos.service';
import { Produto } from '../../models/produto.model';

@Component({
  selector: 'app-produtos-lista',
  templateUrl: './produtos-lista.component.html',
  styleUrls: ['./produtos-lista.component.scss']
})
export class ProdutosListaComponent implements OnInit {

  produtos: Produto[] = [];
  carregando = false;
  erro?: string;

  constructor(
    private produtosService: ProdutosService,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.carregarProdutos();
  }

  carregarProdutos(): void {
    this.carregando = true;
    this.erro = undefined;

    this.produtosService.listar().subscribe({
      next: itens => {
        this.produtos = itens;
        this.carregando = false;
      },
      error: () => {
        this.erro = 'Erro ao carregar produtos.';
        this.carregando = false;
      }
    });
  }

  novo(): void {
    this.router.navigate(['/produtos/novo']);
  }

  editar(produto: Produto): void {
    this.router.navigate(['/produtos/editar', produto.id]);
  }

  excluir(produto: Produto): void {
    const confirmado = confirm(`Tem certeza que deseja excluir o produto "${produto.nome}"?`);

    if (!confirmado) {
      return;
    }

    this.produtosService.excluir(produto.id).subscribe({
      next: () => this.carregarProdutos(),
      error: () => alert('Erro ao excluir produto.')
    });
  }
}
