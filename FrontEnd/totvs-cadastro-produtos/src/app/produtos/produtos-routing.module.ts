import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { ProdutosListaComponent } from './pages/produtos-lista/produtos-lista.component';
import { ProdutosFormComponent } from './pages/produtos-form/produtos-form.component';

const routes: Routes = [
  { path: '', component: ProdutosListaComponent },
  { path: 'novo', component: ProdutosFormComponent },
  { path: 'editar/:id', component: ProdutosFormComponent }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class ProdutosRoutingModule {}
