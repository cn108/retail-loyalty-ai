import { HttpClient } from '@angular/common/http';
import { Injectable, inject, signal } from '@angular/core';

export type CheckState = 'checking' | 'up' | 'down';

/**
 * Reads the API liveness and readiness endpoints. The shell uses this to show
 * whether the local API and database are reachable. It shows no invented data.
 */
@Injectable({ providedIn: 'root' })
export class HealthService {
  private readonly http = inject(HttpClient);

  readonly live = signal<CheckState>('checking');
  readonly ready = signal<CheckState>('checking');
  readonly checkedAt = signal<Date | null>(null);

  check(): void {
    this.live.set('checking');
    this.ready.set('checking');

    // The health endpoints answer text/plain, so the body must be read as text;
    // Angular's default JSON parse would turn a 200 into a parse error.
    this.http.get('/health/live', { observe: 'response', responseType: 'text' }).subscribe({
      next: () => this.live.set('up'),
      error: () => this.live.set('down'),
    });

    this.http.get('/health/ready', { observe: 'response', responseType: 'text' }).subscribe({
      next: () => {
        this.ready.set('up');
        this.checkedAt.set(new Date());
      },
      error: () => {
        this.ready.set('down');
        this.checkedAt.set(new Date());
      },
    });
  }
}
