import { HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import {
  AbstractControl,
  FormBuilder,
  ReactiveFormsModule,
  ValidationErrors,
  Validators,
} from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { AuthService } from '../../core/auth/auth.service';
import { BrandHeader } from '../../layout/brand-header';

/**
 * Creates a demo customer account through POST /api/v1/auth/register.
 * The new account is synthetic and gets the Customer role only.
 */
@Component({
  selector: 'app-register-page',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [BrandHeader, ReactiveFormsModule, RouterLink],
  template: `
    <app-brand-header />

    <main id="main-content" class="mx-auto max-w-3xl px-4 py-10 sm:px-6">
      <section class="card">
        <h1 class="text-2xl font-semibold tracking-tight text-ink-950">Create a demo account</h1>
        <p class="mt-2 text-sm text-ink-600">
          This creates a synthetic customer account in the demo database. It is not a real
          retailer account and connects to no retailer system.
        </p>

        <form class="mt-6 space-y-4" [formGroup]="form" (ngSubmit)="submit()" novalidate>
          <div>
            <label class="block text-sm font-medium text-ink-800" for="displayName">
              Display name
            </label>
            <input
              id="displayName"
              type="text"
              formControlName="displayName"
              autocomplete="name"
              class="mt-1 w-full rounded-md border border-surface-200 px-3 py-2 text-sm"
            />
            <p class="mt-1 text-xs text-ink-600">Optional. The email name is used when it is empty.</p>
          </div>

          <div>
            <label class="block text-sm font-medium text-ink-800" for="email">Email</label>
            <input
              id="email"
              type="email"
              formControlName="email"
              autocomplete="username"
              class="mt-1 w-full rounded-md border border-surface-200 px-3 py-2 text-sm"
              [attr.aria-describedby]="
                form.controls.email.invalid && form.controls.email.touched ? 'email-error' : null
              "
            />
            @if (form.controls.email.invalid && form.controls.email.touched) {
              <p id="email-error" class="mt-1 text-xs text-status-down">
                Enter a valid email address.
              </p>
            }
          </div>

          <div>
            <label class="block text-sm font-medium text-ink-800" for="password">Password</label>
            <input
              id="password"
              type="password"
              formControlName="password"
              autocomplete="new-password"
              class="mt-1 w-full rounded-md border border-surface-200 px-3 py-2 text-sm"
              [attr.aria-describedby]="
                form.controls.password.invalid && form.controls.password.touched
                  ? 'password-error'
                  : 'password-hint'
              "
            />
            @if (form.controls.password.invalid && form.controls.password.touched) {
              <p id="password-error" class="mt-1 text-xs text-status-down">
                Use at least 8 characters.
              </p>
            }
            <p id="password-hint" class="mt-1 text-xs text-ink-600">
              At least 8 characters, with an upper-case letter, a lower-case letter, a number and
              a symbol.
            </p>
          </div>

          <div>
            <label class="block text-sm font-medium text-ink-800" for="confirmPassword">
              Confirm password
            </label>
            <input
              id="confirmPassword"
              type="password"
              formControlName="confirmPassword"
              autocomplete="new-password"
              class="mt-1 w-full rounded-md border border-surface-200 px-3 py-2 text-sm"
              [attr.aria-describedby]="
                form.controls.confirmPassword.invalid && form.controls.confirmPassword.touched
                  ? 'confirm-password-error'
                  : null
              "
            />
            @if (
              form.controls.confirmPassword.invalid && form.controls.confirmPassword.touched
            ) {
              <p id="confirm-password-error" class="mt-1 text-xs text-status-down">
                The two passwords do not match.
              </p>
            }
          </div>

          @if (errors().length > 0) {
            <div
              class="rounded-md border border-status-down/30 bg-status-down/5 px-3 py-2 text-sm text-status-down"
              role="alert"
            >
              <p class="font-medium">The account was not created.</p>
              <ul class="mt-1 list-disc space-y-1 pl-5">
                @for (message of errors(); track message) {
                  <li>{{ message }}</li>
                }
              </ul>
            </div>
          }

          <button
            type="submit"
            class="w-full rounded-md bg-brand-600 px-4 py-2 text-sm font-medium text-surface-0 hover:bg-brand-700 disabled:opacity-60"
            [disabled]="busy()"
          >
            {{ busy() ? 'Creating account…' : 'Create account' }}
          </button>
        </form>

        <p class="mt-4 text-sm text-ink-600">
          Already have an account?
          <a routerLink="/sign-in" class="font-medium text-brand-700 underline">Sign in</a>
        </p>
      </section>
    </main>
  `,
})
export class RegisterPage {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);
  private readonly formBuilder = inject(FormBuilder);

  protected readonly busy = signal(false);
  protected readonly errors = signal<string[]>([]);

  protected readonly form = this.formBuilder.nonNullable.group(
    {
      displayName: [''],
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required, Validators.minLength(8)]],
      confirmPassword: ['', [Validators.required]],
    },
    { validators: passwordsMatch },
  );

  protected async submit(): Promise<void> {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.busy.set(true);
    this.errors.set([]);

    try {
      const user = await this.auth.register(
        this.form.controls.email.value.trim(),
        this.form.controls.password.value,
        this.form.controls.displayName.value.trim(),
      );

      const returnUrl = this.route.snapshot.queryParamMap.get('returnUrl');
      await this.router.navigateByUrl(returnUrl || this.auth.landingRoute(user));
    } catch (error) {
      this.errors.set(describeError(error));
    } finally {
      this.busy.set(false);
    }
  }
}

/** Marks the group invalid when the two password fields differ. */
function passwordsMatch(control: AbstractControl): ValidationErrors | null {
  const password = control.get('password')?.value;
  const confirmation = control.get('confirmPassword')?.value;
  return password === confirmation ? null : { passwordsMismatch: true };
}

function describeError(error: unknown): string[] {
  if (error instanceof HttpErrorResponse) {
    if (error.status === 429) {
      return ['Too many attempts. Wait a minute, then try again.'];
    }

    const problem = error.error as
      | { errors?: Record<string, string[]>; detail?: string }
      | null;

    const messages = problem?.errors ? Object.values(problem.errors).flat() : [];
    if (messages.length > 0) {
      return messages;
    }

    if (problem?.detail) {
      return [problem.detail];
    }
  }

  return ['Check your details and try again.'];
}
