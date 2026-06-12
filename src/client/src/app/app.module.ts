import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { AppComponent } from './app.component';
import { EthosAuthModule } from '@ethos/shell';
import { InitConfigurationService } from '@ethos/config';
import { ErrorHandlingService } from './config/error-handling.service';
import { RoutesModule } from './routes/routes.module';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';

@NgModule({
  declarations: [
    AppComponent
  ],
  imports: [
    BrowserModule,
    BrowserAnimationsModule,
    EthosAuthModule.forRoot(InitConfigurationService.getAuthSettings),
    RoutesModule
  ],
  providers: [],
  bootstrap: [AppComponent]
})
export class AppModule {
  constructor(errorService: ErrorHandlingService) {
    errorService.start();
  }
}
