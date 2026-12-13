import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { AuthService } from '../../core/auth/auth.service';

interface RetailerWorkspace {
  retailerId: string;
  retailerName: string;
  simulated: boolean;
  createdAt: string;
}

@Component({
  selector: 'app-retailer-workspace-page',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [RouterLink],
  template: `
    <section class="mx-auto max-w-5xl px-4 py-10 sm:px-6">
      <p class="text-sm font-medium uppercase tracking-wide text-brand-700">Retailer workspace</p>

      @if (loading()) {
        <p class="mt-4 text-ink-600" role="status">Loading your retailer workspace…</p>
      } @else if (error()) {
        <div class="mt-4 rounded-md border border-status-down/30 bg-status-down/5 px-4 py-3 text-sm text-status-down" role="alert">
          {{ error() }}
        </div>
      } @else if (workspace(); as data) {
        <h1 class="mt-2 text-3xl font-semibold tracking-tight text-ink-950">{{ data.retailerName }}</h1>
        <p class="mt-2 text-sm text-ink-600">
          This workspace is scoped to your retailer tenant. Another retailer's data is refused by the
          server, not hidden in the browser.
        </p>

        <div class="mt-8 grid gap-4 sm:grid-cols-2">
          <article class="card">
            <h2 class="text-lg font-semibold text-ink-950">Connector</h2>
            <p class="mt-3">
              <span class="status-pill border-status-wait/40 bg-status-wait/10 text-status-wait">
                Simulated integration
              </span>
            </p>
            <p class="mt-3 text-sm text-ink-600">
              No real retailer account is connected. The simulator, catalogue and product comparison
              are in the
              <a routerLink="/admin/connectors" class="text-brand-700 underline">connector</a> and
              <a routerLink="/admin/catalogue" class="text-brand-700 underline">catalogue</a> pages.
            </p>
          </article>

          <article class="card">
            <h2 class="text-lg font-semibold text-ink-950">Tenant</h2>
            <dl class="mt-3 space-y-2 text-sm">
              <div class="flex justify-between gap-3">
                <dt class="text-ink-600">Retailer id</dt>
                <dd class="font-mono text-xs text-ink-950">{{ data.retailerId }}</dd>
              </div>
              <div class="flex justify-between gap-3">
                <dt class="text-ink-600">Created</dt>
                <dd class="text-ink-950">{{ createdLabel(data.createdAt) }}</dd>
              </div>
            </dl>
          </article>
        </div>
      }
    </section>
  `,
})
export class RetailerWorkspacePage {
  private readonly http = inject(HttpClient);
  private readonly auth = inject(AuthService);

  protected readonly workspace = signal<RetailerWorkspace | null>(null);

  protected createdLabel(isoDate: string): string {
    return new Date(isoDate).toLocaleDateString('en-GB', {
      day: 'numeric',
      month: 'short',
      year: 'numeric',
    });
  }

  protected readonly loading = signal(true);
  protected readonly error = signal<string | null>(null);

  constructor() {
    void this.load();
  }

  private async load(): Promise<void> {
    const user = this.auth.user();
    if (!user?.retailerId) {
      this.loading.set(false);
      this.error.set('This account has no retailer tenant.');
      return;
    }

    try {
      const workspace = await firstValueFrom(
        this.http.get<RetailerWorkspace>(`/api/v1/admin/retailer/${user.retailerId}/workspace`),
      );
      this.workspace.set(workspace);
    } catch (error) {
      const status = error instanceof HttpErrorResponse ? error.status : 0;
      this.error.set(
        status === 403
          ? 'The server refused this retailer workspace for your account.'
          : 'The workspace could not be loaded. Check that the API is running.',
      );
    } finally {
      this.loading.set(false);
    }
  }
}
