import { ChangeDetectionStrategy, Component } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { BrandHeader } from './brand-header';

@Component({
  selector: 'app-customer-shell',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [BrandHeader, RouterLink, RouterLinkActive, RouterOutlet],
  template: `
    <app-brand-header />

    <div class="border-b border-surface-200 bg-surface-0">
      <nav aria-label="Customer" class="mx-auto max-w-5xl px-4 sm:px-6">
        <ul class="flex gap-6 text-sm">
          <li>
            <a
              routerLink="/app"
              routerLinkActive="border-brand-600 font-medium text-ink-950"
              [routerLinkActiveOptions]="{ exact: true }"
              class="inline-block border-b-2 border-transparent py-3 text-ink-600"
            >
              Overview
            </a>
          </li>
          <li>
            <a
              routerLink="/app/purchases"
              routerLinkActive="border-brand-600 font-medium text-ink-950"
              class="inline-block border-b-2 border-transparent py-3 text-ink-600"
            >
              Purchases
            </a>
          </li>
          <li>
            <a
              routerLink="/app/insights"
              routerLinkActive="border-brand-600 font-medium text-ink-950"
              class="inline-block border-b-2 border-transparent py-3 text-ink-600"
            >
              Insights
            </a>
          </li>
          <li>
            <a
              routerLink="/app/offers"
              routerLinkActive="border-brand-600 font-medium text-ink-950"
              class="inline-block border-b-2 border-transparent py-3 text-ink-600"
            >
              Offers
            </a>
          </li>
        </ul>
      </nav>
    </div>

    <main id="main-content" class="min-h-[55vh]">
      <router-outlet />
    </main>
  `,
})
export class CustomerShell {}
