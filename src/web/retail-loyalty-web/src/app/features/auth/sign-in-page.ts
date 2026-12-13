import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { AuthService } from '../../core/auth/auth.service';
import { demoAccounts, demoPassword } from '../../core/auth/auth.models';
import { BrandHeader } from '../../layout/brand-header';

@Component({
  selector: 'app-sign-in-page',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [BrandHeader, ReactiveFormsModule, RouterLink],
  template: `
    <app-brand-header />

    <main id="main-content" class="mx-auto max-w-5xl px-4 py-10 sm:px-6">
      <div class="grid gap-6 lg:grid-cols-2">
        <section class="card">
          <h1 class="text-2xl font-semibold tracking-tight text-ink-950">Sign in to the demo</h1>
          <p class="mt-2 text-sm text-ink-600">
            Every account, purchase and offer here is synthetic. No retailer account is connected.
          </p>

          <form class="mt-6 space-y-4" [formGroup]="form" (ngSubmit)="submit()" novalidate>
            <div>
              <label class="block text-sm font-medium text-ink-800" for="email">Email</label>
              <input
                id="email"
                type="email"
                formControlName="email"
                autocomplete="username"
                class="mt-1 w-full rounded-md border border-surface-200 px-3 py-2 text-sm"
                [attr.aria-describedby]="form.controls.email.invalid && form.controls.email.touched ? 'email-error' : null"
              />
              @if (form.controls.email.invalid && form.controls.email.touched) {
                <p id="email-error" class="mt-1 text-xs text-status-down">Enter a valid email address.</p>
              }
            </div>

            <div>
              <label class="block text-sm font-medium text-ink-800" for="password">Password</label>
              <input
                id="password"
                type="password"
                formControlName="password"
                autocomplete="current-password"
                class="mt-1 w-full rounded-md border border-surface-200 px-3 py-2 text-sm"
              />
            </div>

            @if (error()) {
              <p class="rounded-md border border-status-down/30 bg-status-down/5 px-3 py-2 text-sm text-status-down" role="alert">
                {{ error() }}
              </p>
            }

            <button
              type="submit"
              class="w-full rounded-md bg-brand-600 px-4 py-2 text-sm font-medium text-surface-0 hover:bg-brand-700 disabled:opacity-60"
              [disabled]="busy()"
            >
              {{ busy() ? 'Signing in…' : 'Sign in' }}
            </button>
          </form>

          <p class="mt-4 text-sm text-ink-600">
            New here?
            <a routerLink="/register" class="font-medium text-brand-700 underline">
              Create a demo account
            </a>
          </p>
        </section>

        <section class="card">
          <h2 class="text-lg font-semibold text-ink-950">Demo accounts</h2>
          <p class="mt-1 text-sm text-ink-600">
            Choose an account to fill the form. Password:
            <code class="rounded bg-surface-100 px-1 py-0.5">{{ password }}</code>
          </p>

          <ul class="mt-4 space-y-2">
            @for (account of accounts; track account.email) {
              <li>
                <button
                  type="button"
                  class="w-full rounded-md border border-surface-200 px-3 py-2 text-left text-sm hover:bg-surface-100"
                  (click)="useAccount(account.email)"
                >
                  <span class="font-medium text-ink-950">{{ account.label }}</span>
                  <span class="block text-xs text-ink-600">{{ account.email }}</span>
                </button>
              </li>
            }
          </ul>
        </section>
      </div>
    </main>
  `,
})
export class SignInPage {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);
  private readonly formBuilder = inject(FormBuilder);

  protected readonly accounts = demoAccounts;
  protected readonly password = demoPassword;
  protected readonly busy = signal(false);
  protected readonly error = signal<string | null>(null);

  protected readonly form = this.formBuilder.nonNullable.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required]],
  });

  protected useAccount(email: string): void {
    this.form.setValue({ email, password: demoPassword });
    this.error.set(null);
  }

  protected async submit(): Promise<void> {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.busy.set(true);
    this.error.set(null);

    try {
      const user = await this.auth.signIn(
        this.form.controls.email.value,
        this.form.controls.password.value,
      );

      const returnUrl = this.route.snapshot.queryParamMap.get('returnUrl');
      await this.router.navigateByUrl(returnUrl || this.auth.landingRoute(user));
    } catch {
      this.error.set('Sign-in failed. Check the email and password, then try again.');
    } finally {
      this.busy.set(false);
    }
  }
}
