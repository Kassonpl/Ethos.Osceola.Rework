import { NgModule } from '@angular/core';
import { EthosRoutes } from '@ethos/shell';
import { HomeComponent } from './home/home.component';
import { RouterModule } from '@angular/router';

const routes: EthosRoutes = [
  {
    path: '',
    component: HomeComponent
  }
]

@NgModule({
  declarations: [],
  imports: [
    RouterModule.forChild(routes)
  ],
  exports: [
    RouterModule
  ]
})
export class HomePageRoutesModule { }
