import { Injectable } from '@angular/core';

/**
 * Holds the anti-forgery token for state-changing requests. It lives in memory
 * only: no credential or token is written to local or session storage.
 */
@Injectable({ providedIn: 'root' })
export class CsrfTokenStore {
  private tokenValue = '';

  get token(): string {
    return this.tokenValue;
  }

  set token(value: string) {
    this.tokenValue = value;
  }

  clear(): void {
    this.tokenValue = '';
  }
}
