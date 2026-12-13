import { ChangeDetectionStrategy, Component } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { BrandHeader } from './brand-header';

@Component({
  selector: 'app-retailer-admin-shell',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [BrandHeader, RouterLink, RouterLinkActive, RouterOutlet],
  template: `
    <app-brand-header />

    <div class="border-b border-surface-200 bg-surface-0">
      <nav aria-label="Retailer administration" class="mx-auto max-w-5xl px-4 sm:px-6">
        <ul class="flex gap-6 text-sm">
          <li>
            <a
              routerLink="/admin"
              routerLinkActive="border-brand-600 font-medium text-ink-950"
              [routerLinkActiveOptions]="{ exact: true }"
              class="inline-block border-b-2 border-transparent py-3 text-ink-600"
            >
              Workspace
            </a>
          </li>
          <li>
            <a
              routerLink="/admin/connectors"
              routerLinkActive="border-brand-600 font-medium text-ink-950"
              class="inline-block border-b-2 border-transparent py-3 text-ink-600"
            >
              Connectors
            </a>
          </li>
          <li>
            <a
              routerLink="/admin/catalogue"
              routerLinkActive="border-brand-600 font-medium text-ink-950"
              class="inline-block border-b-2 border-transparent py-3 text-ink-600"
            >
              Catalogue
            </a>
          </li>
          <li>
            <a
              routerLink="/admin/promotions"
              routerLinkActive="border-brand-600 font-medium text-ink-950"
              class="inline-block border-b-2 border-transparent py-3 text-ink-600"
            >
              Promotions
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
export class RetailerAdminShell {}
