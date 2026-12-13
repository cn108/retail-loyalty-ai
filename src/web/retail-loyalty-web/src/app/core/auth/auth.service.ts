import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { CsrfTokenStore } from './csrf-token.store';
import { CurrentUser, Role, SessionState } from './auth.models';

/**
 * Browser session. The session credential is an HttpOnly cookie set by the API,
 * so this service keeps only the user summary and the anti-forgery token in memory.
 */
@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly csrf = inject(CsrfTokenStore);

  readonly user = signal<CurrentUser | null>(null);
  readonly state = signal<SessionState>('unknown');
  readonly isSignedIn = computed(() => this.state() === 'signed-in');

  hasRole(role: Role): boolean {
    return this.user()?.roles.includes(role) ?? false;
  }

  /** Reads the session once. A 401 means signed out, not an error. */
  async ensureSession(): Promise<void> {
    if (this.state() !== 'unknown') {
      return;
    }

    try {
      const me = await firstValueFrom(this.http.get<CurrentUser>('/api/v1/me'));
      this.user.set(me);
      this.state.set('signed-in');
    } catch {
      this.user.set(null);
      this.state.set('signed-out');
    }
  }

  async signIn(email: string, password: string): Promise<CurrentUser> {
    await this.loadCsrfToken();
    const me = await firstValueFrom(
      this.http.post<CurrentUser>('/api/v1/auth/login', { email, password }),
    );
    this.user.set(me);
    this.state.set('signed-in');
    return me;
  }

  /** Creates a demo customer account. The API signs the new account in. */
  async register(email: string, password: string, displayName: string): Promise<CurrentUser> {
    await this.loadCsrfToken();
    const me = await firstValueFrom(
      this.http.post<CurrentUser>('/api/v1/auth/register', { email, password, displayName }),
    );
    this.user.set(me);
    this.state.set('signed-in');
    return me;
  }

  async signOut(): Promise<void> {
    await this.loadCsrfToken();
    await firstValueFrom(this.http.post<void>('/api/v1/auth/logout', {}));
    this.user.set(null);
    this.state.set('signed-out');
    this.csrf.clear();
  }

  /** Where a user should land after sign-in, based on their role. */
  landingRoute(user: CurrentUser): string {
    if (user.roles.includes('PlatformAdmin')) {
      return '/platform';
    }
    if (user.roles.includes('RetailerAdmin')) {
      return '/admin';
    }
    return '/app';
  }

  /** Fetches the anti-forgery token when it is missing, before a write. */
  async ensureCsrfToken(): Promise<void> {
    if (this.csrf.token) {
      return;
    }

    await this.loadCsrfToken();
  }

  private async loadCsrfToken(): Promise<void> {
    const response = await firstValueFrom(
      this.http.get<{ token: string }>('/api/v1/auth/csrf'),
    );
    this.csrf.token = response.token;
  }
}
