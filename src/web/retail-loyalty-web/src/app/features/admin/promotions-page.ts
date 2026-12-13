import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { AuthService } from '../../core/auth/auth.service';
import { Catalogue, dateTimeLabel, money } from '../../core/catalogue/catalogue.models';

interface PromotionProduct {
  canonicalProductId: string;
  name: string;
  unit: string;
  listPrice: number | null;
  currency: string;
}

interface Promotion {
  id: string;
  retailerId: string;
  retailerName: string;
  title: string;
  terms: string;
  status: string;
  discountType: 'FixedAmount' | 'Percentage';
  discountValue: number;
  currency: string;
  startsAt: string;
  endsAt: string;
  minimumQuantity: number;
  memberOnly: boolean;
  stackable: boolean;
  products: PromotionProduct[];
  updatedAt: string;
}

interface PromotionsResponse {
  promotions: Promotion[];
  summary: {
    total: number;
    active: number;
    scheduled: number;
    paused: number;
    expired: number;
  };
}

interface ProductChoice {
  canonicalProductId: string;
  name: string;
  price: number;
  currency: string;
}

const statusClasses: Record<string, string> = {
  Active: 'bg-brand-50 text-brand-700',
  Scheduled: 'bg-surface-100 text-ink-800',
  Paused: 'bg-status-wait/10 text-status-wait',
  Draft: 'bg-surface-100 text-ink-600',
  Expired: 'bg-status-down/10 text-status-down',
  Archived: 'bg-surface-100 text-ink-600',
};

@Component({
  selector: 'app-promotions-page',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <section class="mx-auto max-w-6xl px-4 py-10 sm:px-6">
      <p class="text-sm font-medium uppercase text-brand-700 tracking-wide">Retailer promotions</p>
      <h1 class="mt-2 text-3xl font-semibold text-ink-950 tracking-tight">Simulated offers</h1>
      <p class="mt-2 max-w-3xl text-sm text-ink-600">
        Every offer here is simulated and applies only to this retailer's own catalogue. Eligibility
        is decided on the server, and an offer that would make a price negative is refused.
      </p>

      @if (notice()) {
        <div
          class="mt-4 rounded-md border border-brand-600/30 bg-brand-50 px-4 py-3 text-sm text-ink-800"
          role="status"
        >
          {{ notice() }}
        </div>
      }

      @if (error()) {
        <div
          class="mt-4 rounded-md border border-status-down/30 bg-status-down/5 px-4 py-3 text-sm text-status-down"
          role="alert"
        >
          {{ error() }}
        </div>
      }

      <form class="card mt-6" (submit)="create($event)">
        <h2 class="text-lg font-semibold text-ink-950">New promotion</h2>

        <div class="mt-4 grid gap-3 sm:grid-cols-2">
          <label class="block text-sm">
            <span class="font-medium text-ink-800">Title</span>
            <input
              required
              maxlength="120"
              class="mt-1 w-full rounded-md border border-surface-200 bg-surface-0 px-3 py-2 text-ink-950"
              [value]="title()"
              (input)="title.set(valueOf($event))"
            />
          </label>

          <label class="block text-sm">
            <span class="font-medium text-ink-800">Terms</span>
            <input
              required
              maxlength="400"
              placeholder="One pack per customer. Simulated offer."
              class="mt-1 w-full rounded-md border border-surface-200 bg-surface-0 px-3 py-2 text-ink-950"
              [value]="terms()"
              (input)="terms.set(valueOf($event))"
            />
          </label>

          <label class="block text-sm">
            <span class="font-medium text-ink-800">Discount type</span>
            <select
              class="mt-1 w-full rounded-md border border-surface-200 bg-surface-0 px-3 py-2 text-ink-950"
              [value]="discountType()"
              (change)="discountType.set(valueOf($event))"
            >
              <option value="Percentage">Percentage</option>
              <option value="FixedAmount">Fixed amount</option>
            </select>
          </label>

          <label class="block text-sm">
            <span class="font-medium text-ink-800">Discount value</span>
            <input
              required
              type="number"
              min="0.01"
              step="0.01"
              class="mt-1 w-full rounded-md border border-surface-200 bg-surface-0 px-3 py-2 text-ink-950"
              [value]="discountValue()"
              (input)="discountValue.set(numberOf($event))"
            />
          </label>

          <label class="block text-sm">
            <span class="font-medium text-ink-800">Starts</span>
            <input
              type="datetime-local"
              class="mt-1 w-full rounded-md border border-surface-200 bg-surface-0 px-3 py-2 text-ink-950"
              [value]="startsAt()"
              (change)="startsAt.set(valueOf($event))"
            />
          </label>

          <label class="block text-sm">
            <span class="font-medium text-ink-800">Ends</span>
            <input
              type="datetime-local"
              class="mt-1 w-full rounded-md border border-surface-200 bg-surface-0 px-3 py-2 text-ink-950"
              [value]="endsAt()"
              (change)="endsAt.set(valueOf($event))"
            />
          </label>

          <label class="block text-sm">
            <span class="font-medium text-ink-800">Minimum quantity</span>
            <input
              type="number"
              min="1"
              max="99"
              class="mt-1 w-full rounded-md border border-surface-200 bg-surface-0 px-3 py-2 text-ink-950"
              [value]="minimumQuantity()"
              (input)="minimumQuantity.set(numberOf($event))"
            />
          </label>

          <div class="flex flex-col justify-end gap-2 text-sm">
            <label class="flex items-center gap-2">
              <input
                type="checkbox"
                [checked]="memberOnly()"
                (change)="memberOnly.set(checkedOf($event))"
              />
              <span class="text-ink-800">Member-only (simulated)</span>
            </label>
            <label class="flex items-center gap-2">
              <input
                type="checkbox"
                [checked]="stackable()"
                (change)="stackable.set(checkedOf($event))"
              />
              <span class="text-ink-800">May stack with another offer</span>
            </label>
          </div>
        </div>

        <fieldset class="mt-4">
          <legend class="text-sm font-medium text-ink-800">Products</legend>
          @if (products().length === 0) {
            <p class="mt-1 text-sm text-ink-600">
              No catalogue product is stored yet. Import a catalogue from the connectors page first.
            </p>
          } @else {
            <div class="mt-2 grid gap-1 sm:grid-cols-2">
              @for (product of products(); track product.canonicalProductId) {
                <label class="flex items-center gap-2 text-sm">
                  <input
                    type="checkbox"
                    [checked]="selected().has(product.canonicalProductId)"
                    (change)="toggleProduct(product.canonicalProductId, checkedOf($event))"
                  />
                  <span class="text-ink-800">{{ product.name }}</span>
                  <span class="text-ink-600">{{ money(product.price, product.currency) }}</span>
                </label>
              }
            </div>
          }
        </fieldset>

        <button
          type="submit"
          class="mt-4 rounded-md bg-brand-600 px-4 py-2 text-sm font-medium text-white disabled:opacity-40"
          [disabled]="saving()"
        >
          {{ saving() ? 'Creating…' : 'Create draft promotion' }}
        </button>
      </form>

      @if (loading()) {
        <p class="mt-6 text-ink-600" role="status">Loading promotions…</p>
      } @else if (data(); as list) {
        <p class="mt-8 text-sm text-ink-600" role="status">
          {{ list.summary.total }} promotions ·
          {{ list.summary.active }} active · {{ list.summary.scheduled }} scheduled ·
          {{ list.summary.expired }} expired
        </p>

        @if (list.promotions.length === 0) {
          <p class="mt-3 text-ink-600">No promotion exists yet for this retailer.</p>
        } @else {
          <ul class="mt-3 space-y-3">
            @for (promotion of list.promotions; track promotion.id) {
              <li class="card">
                <div class="flex flex-wrap items-start justify-between gap-3">
                  <div>
                    <h3 class="text-lg font-semibold text-ink-950">{{ promotion.title }}</h3>
                    <p class="text-sm text-ink-600">{{ promotion.terms }}</p>
                  </div>
                  <span class="status-pill" [class]="statusClass(promotion.status)">
                    {{ promotion.status }}
                  </span>
                </div>

                <dl class="mt-3 grid gap-2 text-sm sm:grid-cols-3">
                  <div>
                    <dt class="text-ink-600">Discount</dt>
                    <dd class="text-ink-950">
                      {{ discountLabel(promotion) }}
                    </dd>
                  </div>
                  <div>
                    <dt class="text-ink-600">Window</dt>
                    <dd class="text-ink-950">
                      {{ stamp(promotion.startsAt) }} to {{ stamp(promotion.endsAt) }}
                    </dd>
                  </div>
                  <div>
                    <dt class="text-ink-600">Products</dt>
                    <dd class="text-ink-950">
                      {{ promotion.products.length }} ·
                      {{ promotion.minimumQuantity }}+ per basket
                    </dd>
                  </div>
                </dl>

                <p class="mt-2 text-xs text-ink-600">
                  {{ promotion.memberOnly ? 'Member-only (simulated)' : 'Open to all demo accounts' }}
                  · {{ promotion.stackable ? 'May stack' : 'Does not stack' }}
                </p>

                <div class="mt-3 flex flex-wrap gap-2">
                  @if (canActivate(promotion)) {
                    <button
                      type="button"
                      class="rounded-md border border-surface-200 px-3 py-1 text-sm text-ink-800"
                      (click)="act(promotion, 'Activate')"
                    >
                      Activate
                    </button>
                  }
                  @if (canPause(promotion)) {
                    <button
                      type="button"
                      class="rounded-md border border-surface-200 px-3 py-1 text-sm text-ink-800"
                      (click)="act(promotion, 'Pause')"
                    >
                      Pause
                    </button>
                  }
                  @if (canExpire(promotion)) {
                    <button
                      type="button"
                      class="rounded-md border border-surface-200 px-3 py-1 text-sm text-ink-800"
                      (click)="act(promotion, 'Expire')"
                    >
                      Expire
                    </button>
                  }
                  @if (canArchive(promotion)) {
                    <button
                      type="button"
                      class="rounded-md border border-surface-200 px-3 py-1 text-sm text-ink-800"
                      (click)="act(promotion, 'Archive')"
                    >
                      Archive
                    </button>
                  }
                </div>
              </li>
            }
          </ul>
        }
      }
    </section>
  `,
})
export class PromotionsPage {
  private readonly http = inject(HttpClient);
  private readonly auth = inject(AuthService);

  protected readonly data = signal<PromotionsResponse | null>(null);
  protected readonly products = signal<ProductChoice[]>([]);
  protected readonly loading = signal(true);
  protected readonly saving = signal(false);
  protected readonly error = signal<string | null>(null);
  protected readonly notice = signal<string | null>(null);

  protected readonly title = signal('20p off porridge');
  protected readonly terms = signal('One pack per customer. Simulated offer.');
  protected readonly discountType = signal('FixedAmount');
  protected readonly discountValue = signal(0.2);
  protected readonly startsAt = signal(toLocalInput(new Date(Date.now() - 86_400_000)));
  protected readonly endsAt = signal(toLocalInput(new Date(Date.now() + 14 * 86_400_000)));
  protected readonly minimumQuantity = signal(1);
  protected readonly memberOnly = signal(true);
  protected readonly stackable = signal(false);
  protected readonly selected = signal<ReadonlySet<string>>(new Set());

  protected readonly retailerId = computed(() => this.auth.user()?.retailerId ?? null);

  constructor() {
    void this.load();
  }

  protected valueOf(event: Event): string {
    return (event.target as HTMLInputElement | HTMLSelectElement).value;
  }

  protected numberOf(event: Event): number {
    return Number((event.target as HTMLInputElement).value);
  }

  protected checkedOf(event: Event): boolean {
    return (event.target as HTMLInputElement).checked;
  }

  protected toggleProduct(id: string, checked: boolean): void {
    const next = new Set(this.selected());
    if (checked) {
      next.add(id);
    } else {
      next.delete(id);
    }
    this.selected.set(next);
  }

  protected money(value: number, currency: string): string {
    return money(value, currency);
  }

  protected stamp(isoDate: string): string {
    return dateTimeLabel(isoDate);
  }

  protected discountLabel(promotion: Promotion): string {
    return promotion.discountType === 'Percentage'
      ? `${promotion.discountValue}% off`
      : `${money(promotion.discountValue, promotion.currency)} off`;
  }

  protected statusClass(status: string): string {
    return statusClasses[status] ?? 'bg-surface-100 text-ink-600';
  }

  protected canActivate(promotion: Promotion): boolean {
    return ['Draft', 'Scheduled', 'Paused'].includes(promotion.status);
  }

  protected canPause(promotion: Promotion): boolean {
    return ['Active', 'Scheduled'].includes(promotion.status);
  }

  protected canExpire(promotion: Promotion): boolean {
    return !['Expired', 'Archived'].includes(promotion.status);
  }

  protected canArchive(promotion: Promotion): boolean {
    return ['Draft', 'Expired'].includes(promotion.status);
  }

  protected async create(event: Event): Promise<void> {
    event.preventDefault();
    this.error.set(null);
    this.notice.set(null);

    const retailerId = this.retailerId();
    if (!retailerId) {
      this.error.set('This account has no retailer tenant.');
      return;
    }

    if (this.selected().size === 0) {
      this.error.set('Choose at least one product for the promotion.');
      return;
    }

    this.saving.set(true);

    try {
      await this.auth.ensureCsrfToken();
      await firstValueFrom(
        this.http.post(`/api/v1/admin/retailer/${retailerId}/promotions`, {
          title: this.title(),
          terms: this.terms(),
          discountType: this.discountType(),
          discountValue: this.discountValue(),
          currency: 'GBP',
          startsAt: new Date(this.startsAt()).toISOString(),
          endsAt: new Date(this.endsAt()).toISOString(),
          minimumQuantity: this.minimumQuantity(),
          memberOnly: this.memberOnly(),
          stackable: this.stackable(),
          productIds: [...this.selected()],
        }),
      );
      this.notice.set('Draft promotion created. Activate it to make it visible to customers.');
      this.selected.set(new Set());
      await this.load(false);
    } catch (error) {
      this.error.set(this.describe(error));
    } finally {
      this.saving.set(false);
    }
  }

  protected async act(promotion: Promotion, action: string): Promise<void> {
    const retailerId = this.retailerId();
    if (!retailerId) {
      return;
    }

    this.error.set(null);
    this.notice.set(null);

    try {
      await this.auth.ensureCsrfToken();
      await firstValueFrom(
        this.http.post(
          `/api/v1/admin/retailer/${retailerId}/promotions/${promotion.id}/status`,
          { action },
        ),
      );
      this.notice.set(`${action} applied to ${promotion.title}.`);
      await this.load(false);
    } catch (error) {
      this.error.set(this.describe(error));
    }
  }

  private async load(showSpinner = true): Promise<void> {
    const retailerId = this.retailerId();
    if (!retailerId) {
      this.loading.set(false);
      this.error.set('This account has no retailer tenant.');
      return;
    }

    if (showSpinner) {
      this.loading.set(true);
    }

    try {
      const [promotions, catalogue] = await Promise.all([
        firstValueFrom(
          this.http.get<PromotionsResponse>(`/api/v1/admin/retailer/${retailerId}/promotions`),
        ),
        firstValueFrom(
          this.http.get<Catalogue>(`/api/v1/admin/retailer/${retailerId}/catalogue`),
        ),
      ]);

      this.data.set(promotions);
      this.products.set(
        catalogue.listings.map((listing) => ({
          canonicalProductId: listing.canonicalProductId,
          name: listing.name,
          price: listing.price,
          currency: listing.currency,
        })),
      );
    } catch (error) {
      this.error.set(this.describe(error));
    } finally {
      this.loading.set(false);
    }
  }

  private describe(error: unknown): string {
    if (error instanceof HttpErrorResponse) {
      if (error.status === 403) {
        return 'The server refused this promotion change for your account.';
      }
      const detail = (error.error as { detail?: string } | null)?.detail;
      if (detail) {
        return detail;
      }
    }

    return 'The promotion could not be saved. Check that the API is running.';
  }
}

function toLocalInput(date: Date): string {
  const offset = date.getTimezoneOffset() * 60_000;
  return new Date(date.getTime() - offset).toISOString().slice(0, 16);
}
