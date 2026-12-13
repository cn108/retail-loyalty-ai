import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../core/auth/auth.service';
import { roleLabels } from '../core/auth/auth.models';

@Component({
  selector: 'app-brand-header',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [RouterLink],
  template: `
    <header class="border-b border-surface-200 bg-surface-0">
      <div
        class="mx-auto flex max-w-5xl flex-col gap-3 px-4 py-4 sm:flex-row sm:items-center sm:justify-between sm:px-6"
      >
        <a routerLink="/" class="flex items-center gap-3 rounded-md">
          <span
            aria-hidden="true"
            class="flex h-9 w-9 items-center justify-center rounded-lg bg-brand-600 text-sm font-semibold text-surface-0"
          >
            RL
          </span>
          <span>
            <span class="block text-sm font-semibold leading-tight text-ink-950">
              Retail Loyalty Intelligence
            </span>
            <span class="block text-xs text-ink-600">Independent demonstration platform</span>
          </span>
        </a>

        <div class="flex flex-wrap items-center gap-3 text-sm">
          @if (auth.user(); as user) {
            <span class="text-ink-800">{{ user.displayName }}</span>
            <span class="status-pill border-surface-200 text-ink-600">
              {{ roleLabel(user.roles[0]) }}
            </span>
            <button
              type="button"
              class="rounded-md border border-surface-200 px-3 py-1.5 font-medium text-ink-800 hover:bg-surface-100"
              (click)="signOut()"
            >
              Sign out
            </button>
          } @else {
            <a
              routerLink="/sign-in"
              class="rounded-md bg-brand-600 px-3 py-1.5 font-medium text-surface-0 hover:bg-brand-700"
            >
              Sign in
            </a>
          }
        </div>
      </div>
    </header>
  `,
})
export class BrandHeader {
  protected readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  protected roleLabel(role: keyof typeof roleLabels | undefined): string {
    return role ? roleLabels[role] : '';
  }

  protected async signOut(): Promise<void> {
    await this.auth.signOut();
    await this.router.navigateByUrl('/sign-in');
  }
}
