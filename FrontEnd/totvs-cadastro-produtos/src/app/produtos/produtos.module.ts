import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule } from '@angular/forms';

import { ProdutosRoutingModule } from './produtos-routing.module';
import { ProdutosListaComponent } from './pages/produtos-lista/produtos-lista.component';
import { ProdutosFormComponent } from './pages/produtos-form/produtos-form.component';

@NgModule({
  declarations: [
    ProdutosListaComponent,
    ProdutosFormComponent
  ],
  imports: [
    CommonModule,
    ReactiveFormsModule,
    ProdutosRoutingModule
  ]
})
export class ProdutosModule { }
