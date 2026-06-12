import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AppRoutingModule } from './app-routing.module';
import { HttpClientModule } from '@angular/common/http';
import { LayoutComponent } from '../layout/layout.component';
import { EthosLayoutModule } from '@ethos/shell';


@NgModule({
  declarations:[
    LayoutComponent
  ],
  imports: [
    CommonModule,
    HttpClientModule,
    AppRoutingModule,
    EthosLayoutModule
  ]
})
export class RoutesModule { }
