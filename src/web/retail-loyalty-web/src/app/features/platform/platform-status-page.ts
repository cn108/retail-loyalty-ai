import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';

interface PlatformStatus {
  environment: string;
  dataMode: string;
  retailers: number;
}

@Component({
  selector: 'app-platform-status-page',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <section class="mx-auto max-w-5xl px-4 py-10 sm:px-6">
      <p class="text-sm font-medium uppercase tracking-wide text-brand-700">Platform administration</p>
      <h1 class="mt-2 text-3xl font-semibold tracking-tight text-ink-950">Environment status</h1>

      @if (loading()) {
        <p class="mt-4 text-ink-600" role="status">Loading status…</p>
      } @else if (error()) {
        <div class="mt-4 rounded-md border border-status-down/30 bg-status-down/5 px-4 py-3 text-sm text-status-down" role="alert">
          {{ error() }}
        </div>
      } @else if (status(); as data) {
        <div class="mt-8 grid gap-4 sm:grid-cols-3">
          <article class="card">
            <h2 class="text-sm font-medium text-ink-600">Environment</h2>
            <p class="mt-2 text-2xl font-semibold text-ink-950">{{ data.environment }}</p>
          </article>
          <article class="card">
            <h2 class="text-sm font-medium text-ink-600">Data mode</h2>
            <p class="mt-2 text-2xl font-semibold text-ink-950">{{ data.dataMode }}</p>
          </article>
          <article class="card">
            <h2 class="text-sm font-medium text-ink-600">Simulated retailers</h2>
            <p class="mt-2 text-2xl font-semibold text-ink-950">{{ data.retailers }}</p>
          </article>
        </div>

        <p class="mt-8 text-sm text-ink-600">
          Seed, reset and connector controls are not built yet. These values come from the API, not
          from the browser.
        </p>
      }
    </section>
  `,
})
export class PlatformStatusPage {
  private readonly http = inject(HttpClient);

  protected readonly status = signal<PlatformStatus | null>(null);
  protected readonly loading = signal(true);
  protected readonly error = signal<string | null>(null);

  constructor() {
    void this.load();
  }

  private async load(): Promise<void> {
    try {
      this.status.set(await firstValueFrom(this.http.get<PlatformStatus>('/api/v1/platform/status')));
    } catch (error) {
      const status = error instanceof HttpErrorResponse ? error.status : 0;
      this.error.set(
        status === 403
          ? 'The server refused this page for your role.'
          : 'Status could not be loaded. Check that the API is running.',
      );
    } finally {
      this.loading.set(false);
    }
  }
}
