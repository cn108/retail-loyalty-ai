import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../core/auth/auth.service';

@Component({
  selector: 'app-customer-home-page',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [RouterLink],
  template: `
    <section class="mx-auto max-w-5xl px-4 py-10 sm:px-6">
      @if (auth.user(); as user) {
        <p class="text-sm font-medium uppercase tracking-wide text-brand-700">Customer overview</p>
        <h1 class="mt-2 text-3xl font-semibold tracking-tight text-ink-950">
          Hello, {{ user.displayName }}
        </h1>
        <p class="mt-3 max-w-2xl text-ink-600">
          Your demo session is active. Purchase history and repeat-purchase insights are ready;
          offers, stock and the assistant arrive in later slices. Nothing on this page is a real
          retailer record.
        </p>

        <div class="mt-8 grid gap-4 sm:grid-cols-2">
          <article class="card">
            <h2 class="text-lg font-semibold text-ink-950">Account</h2>
            <dl class="mt-3 space-y-2 text-sm">
              <div class="flex justify-between gap-3">
                <dt class="text-ink-600">Email</dt>
                <dd class="text-ink-950">{{ user.email }}</dd>
              </div>
              <div class="flex justify-between gap-3">
                <dt class="text-ink-600">Role</dt>
                <dd class="text-ink-950">Customer</dd>
              </div>
              <div class="flex justify-between gap-3">
                <dt class="text-ink-600">Data source</dt>
                <dd class="text-ink-950">Simulated demo account</dd>
              </div>
            </dl>
          </article>

          <article class="card">
            <h2 class="text-lg font-semibold text-ink-950">What exists today</h2>
            <ul class="mt-3 space-y-2 text-sm text-ink-600">
              <li>Cookie session with server-side role and ownership checks</li>
              <li>Seeded demo profile for this account</li>
              <li>Route guards for customer, retailer and platform areas</li>
            </ul>
          </article>
        </div>

        <p class="mt-8 max-w-2xl text-sm text-ink-600">
          <a routerLink="/app/purchases" class="text-brand-700 underline">Purchase history</a> shows
          synthetic receipts with their source and import date.
          <a routerLink="/app/insights" class="text-brand-700 underline">Insights</a> shows what you
          buy again, with confidence and the reason for each predicted window.
        </p>
      }
    </section>
  `,
})
export class CustomerHomePage {
  protected readonly auth = inject(AuthService);
}
