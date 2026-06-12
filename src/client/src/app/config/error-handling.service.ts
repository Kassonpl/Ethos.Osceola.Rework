import { Injectable } from '@angular/core';
import { AuthEventsService } from '@ethos/shell';

@Injectable({
  providedIn: 'root'
})
export class ErrorHandlingService {

  constructor(
    private readonly authService: AuthEventsService
  ) { }

  start(): void {
    this.authService.onUnauthorized$.subscribe(() => this.onUnauthorized());
    this.authService.onUnauthenticated$.subscribe(() => this.onUnauthenticated());
  }

  onUnauthorized(): void {
    console.log('unauthorized!');
  }

  onUnauthenticated(): void {
    console.log('unauthenticated!');
    this.authService.login();
  }
}
