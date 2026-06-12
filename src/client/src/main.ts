import { enableProdMode } from '@angular/core';
import { platformBrowserDynamic } from '@angular/platform-browser-dynamic';
import { AppModule } from './app/app.module';
import { InitConfigurationService } from '@ethos/config';

InitConfigurationService.loadConfig().then(async () => {
  if (InitConfigurationService.production) {
    enableProdMode();
  }
  try {
    const p = platformBrowserDynamic().bootstrapModule(AppModule);
    p.then(() => (<any>window).appBootstrap && (<any>window).appBootstrap());
    return p;
  } catch (err) {
    return console.error(err);
  }
});
