import { ChangeDetectionStrategy, Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { BrandHeader } from '../../layout/brand-header';

@Component({
  selector: 'app-forbidden-page',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [BrandHeader, RouterLink],
  template: `
    <app-brand-header />

    <main id="main-content" class="mx-auto max-w-3xl px-4 py-16 sm:px-6">
      <p class="text-sm font-medium uppercase tracking-wide text-status-down">Permission denied</p>
      <h1 class="mt-2 text-3xl font-semibold tracking-tight text-ink-950">
        This area is not available to your role
      </h1>
      <p class="mt-3 text-ink-600">
        Your account does not have permission for that page. Sign in with an account that has the
        required role, or return to your own area.
      </p>
      <a
        routerLink="/"
        class="mt-6 inline-block rounded-md bg-brand-600 px-4 py-2 text-sm font-medium text-surface-0 hover:bg-brand-700"
      >
        Go back
      </a>
    </main>
  `,
})
export class ForbiddenPage {}
