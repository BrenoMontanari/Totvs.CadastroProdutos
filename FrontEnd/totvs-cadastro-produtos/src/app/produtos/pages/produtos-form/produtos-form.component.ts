import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ProdutosService } from '../../../core/services/produtos.service';
import { ProdutoRequest } from '../../models/produto.model';

@Component({
  selector: 'app-produtos-form',
  templateUrl: './produtos-form.component.html',
  styleUrls: ['./produtos-form.component.scss']
})
export class ProdutosFormComponent implements OnInit {

  form!: FormGroup;
  titulo = 'Novo Produto';
  idEdicao?: number;
  salvando = false;
  erro?: string;

  constructor(
    private fb: FormBuilder,
    private route: ActivatedRoute,
    private router: Router,
    private produtosService: ProdutosService
  ) { }

  ngOnInit(): void {
    this.criarForm();

    const idParam = this.route.snapshot.paramMap.get('id');
    if (idParam) {
      this.idEdicao = Number(idParam);
      this.titulo = 'Editar Produto';
      this.carregarProduto(this.idEdicao);
    }
  }

  criarForm(): void {
    this.form = this.fb.group({
      nome: ['', [Validators.required, Validators.maxLength(100)]],
      descricao: [''],
      preco: [null, [Validators.required, Validators.min(0.01)]],
      ativo: [true]
    });
  }

  carregarProduto(id: number): void {
    this.produtosService.obterPorId(id).subscribe({
      next: produto => {
        this.form.patchValue({
          nome: produto.nome,
          descricao: produto.descricao,
          preco: produto.preco,
          ativo: produto.ativo
        });
      },
      error: () => {
        this.erro = 'Erro ao carregar produto.';
      }
    });
  }

  salvar(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const request: ProdutoRequest = this.form.value;

    this.salvando = true;
    this.erro = undefined;

    if (this.idEdicao) {
      this.produtosService.atualizar(this.idEdicao, request).subscribe({
        next: () => this.voltar(),
        error: () => {
          this.erro = 'Erro ao atualizar produto.';
          this.salvando = false;
        }
      });
    } else {
      this.produtosService.criar(request).subscribe({
        next: () => this.voltar(),
        error: () => {
          this.erro = 'Erro ao criar produto.';
          this.salvando = false;
        }
      });
    }
  }

  voltar(): void {
    this.router.navigate(['/produtos']);
  }

  mostrarErro(campo: string, tipo: string): boolean {
    const control = this.form.get(campo);
    if (!control) {
      return false;
    }
    return control.hasError(tipo) && (control.dirty || control.touched);
  }
}
