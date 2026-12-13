import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { money } from '../../core/catalogue/catalogue.models';

interface EligibilityReason {
  code: string;
  text: string;
}

interface Offer {
  promotionId: string;
  retailerId: string;
  retailerName: string;
  title: string;
  terms: string;
  status: string;
  startsAt: string;
  endsAt: string;
  listPrice: number;
  offerPrice: number;
  potentialSaving: number | null;
  currency: string;
  eligible: boolean;
  memberOnly: boolean;
  stackable: boolean;
  productNames: string[];
  reasons: EligibilityReason[];
  referenceBasis: string;
}

interface SavingLine {
  productName: string;
  referencePrice: number;
  comparisonPrice: number;
  quantity: number;
  amount: number;
  basis: string;
}

interface SavingGroup {
  kind: string;
  label: string;
  definition: string;
  total: number;
  currency: string;
  itemCount: number;
  lines: SavingLine[];
}

interface SavingsSummary {
  potential: SavingGroup;
  observed: SavingGroup;
  realisedDemo: SavingGroup;
  separationNote: string;
  calculationVersion: string;
  calculatedAt: string;
}

@Component({
  selector: 'app-offers-page',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [RouterLink],
  template: `
    <section class="mx-auto max-w-5xl px-4 py-10 sm:px-6">
      <p class="text-sm font-medium uppercase text-brand-700 tracking-wide">Offers</p>
      <h1 class="mt-2 text-3xl font-semibold text-ink-950 tracking-tight">
        Offers you can use now
      </h1>
      <p class="mt-2 max-w-3xl text-sm text-ink-600">
        Every offer is simulated by a demo retailer and applies to the products you have bought.
        Eligibility is checked on the server. A potential saving is not money you have already
        saved.
      </p>

      @if (loading()) {
        <p class="mt-6 text-ink-600" role="status">Loading your offers…</p>
      } @else if (error()) {
        <div
          class="mt-6 rounded-md border border-status-down/30 bg-status-down/5 px-4 py-3 text-sm text-status-down"
          role="alert"
        >
          {{ error() }}
        </div>
      } @else {
        @if (savings(); as summary) {
          <h2 class="mt-8 text-xl font-semibold text-ink-950">Your savings, three ways</h2>
          <p class="mt-1 text-sm text-ink-600">{{ summary.separationNote }}</p>

          <div class="mt-4 grid gap-4 sm:grid-cols-3">
            @for (group of groups(summary); track group.kind) {
              <article class="card">
                <h3 class="text-base font-semibold text-ink-950">{{ group.label }}</h3>
                <p class="mt-2 text-2xl font-semibold text-ink-950">
                  {{ amount(group.total, group.currency) }}
                </p>
                <p class="text-xs text-ink-600">across {{ group.itemCount }} product(s)</p>
                <p class="mt-2 text-sm text-ink-600">{{ group.definition }}</p>

                @if (group.lines.length > 0) {
                  <ul class="mt-3 space-y-1 text-sm text-ink-800">
                    @for (line of group.lines; track line.productName + line.amount) {
                      <li>
                        {{ line.productName }}:
                        {{ amount(line.amount, group.currency) }}
                        <span class="text-ink-600">
                          ({{ amount(line.referencePrice, group.currency) }} →
                          {{ amount(line.comparisonPrice, group.currency) }})
                        </span>
                      </li>
                    }
                  </ul>
                } @else {
                  <p class="mt-3 text-sm text-ink-600">Nothing to show for this measure yet.</p>
                }
              </article>
            }
          </div>

          <p class="mt-2 text-xs text-ink-600">
            Calculated {{ stamp(summary.calculatedAt) }} · {{ summary.calculationVersion }}
          </p>
        }

        <h2 class="mt-10 text-xl font-semibold text-ink-950">Live offers</h2>

        @if (offers().length === 0) {
          <p class="mt-3 text-ink-600" role="status">
            No eligible offer covers your purchases today. Offers appear here when a simulated
            retailer publishes one for a product you bought.
            <a routerLink="/app/purchases" class="text-brand-700 underline">Import demo purchases</a>
            if your history is empty.
          </p>
        } @else {
          <ul class="mt-3 space-y-4">
            @for (offer of offers(); track offer.promotionId) {
              <li class="card">
                <div class="flex flex-wrap items-start justify-between gap-3">
                  <div>
                    <h3 class="text-lg font-semibold text-ink-950">{{ offer.title }}</h3>
                    <p class="text-sm text-ink-600">
                      {{ offer.retailerName }} · {{ offer.productNames.join(', ') }}
                    </p>
                  </div>
                  @if (offer.potentialSaving !== null) {
                    <span class="status-pill bg-brand-50 text-brand-700">
                      Save {{ amount(offer.potentialSaving, offer.currency) }}
                    </span>
                  }
                </div>

                <dl class="mt-4 grid gap-3 text-sm sm:grid-cols-3">
                  <div>
                    <dt class="text-ink-600">Was</dt>
                    <dd class="text-ink-950">{{ amount(offer.listPrice, offer.currency) }}</dd>
                  </div>
                  <div>
                    <dt class="text-ink-600">Now</dt>
                    <dd class="font-medium text-ink-950">
                      {{ amount(offer.offerPrice, offer.currency) }}
                    </dd>
                  </div>
                  <div>
                    <dt class="text-ink-600">Ends</dt>
                    <dd class="text-ink-950">{{ day(offer.endsAt) }}</dd>
                  </div>
                </dl>

                <p class="mt-3 text-sm text-ink-800">{{ offer.terms }}</p>
                <p class="mt-2 text-xs text-ink-600">
                  {{ offer.memberOnly ? 'Simulated member price' : 'Open to all demo accounts' }} ·
                  {{ offer.stackable ? 'May stack with another offer' : 'Does not stack' }}
                  @if (offer.potentialSaving !== null) {
                    · {{ offer.referenceBasis }}
                  }
                </p>

                <ul class="mt-2 space-y-1 text-sm text-ink-800">
                  @for (reason of offer.reasons; track reason.code) {
                    <li>• {{ reason.text }}</li>
                  }
                </ul>
              </li>
            }
          </ul>
        }
      }
    </section>
  `,
})
export class OffersPage {
  private readonly http = inject(HttpClient);

  protected readonly offers = signal<Offer[]>([]);
  protected readonly savings = signal<SavingsSummary | null>(null);
  protected readonly loading = signal(true);
  protected readonly error = signal<string | null>(null);

  constructor() {
    void this.load();
  }

  protected groups(summary: SavingsSummary): SavingGroup[] {
    return [summary.potential, summary.observed, summary.realisedDemo];
  }

  protected amount(value: number, currency: string): string {
    return money(value, currency);
  }

  protected day(isoDate: string): string {
    return new Date(isoDate).toLocaleDateString('en-GB', {
      day: 'numeric',
      month: 'short',
      year: 'numeric',
    });
  }

  protected stamp(isoDate: string): string {
    return new Date(isoDate).toLocaleString('en-GB', {
      day: 'numeric',
      month: 'short',
      year: 'numeric',
      hour: '2-digit',
      minute: '2-digit',
    });
  }

  private async load(): Promise<void> {
    try {
      const [offers, savings] = await Promise.all([
        firstValueFrom(this.http.get<Offer[]>('/api/v1/offers')),
        firstValueFrom(this.http.get<SavingsSummary>('/api/v1/offers/savings')),
      ]);

      this.offers.set(offers);
      this.savings.set(savings);
    } catch (error) {
      this.error.set(this.describe(error));
    } finally {
      this.loading.set(false);
    }
  }

  private describe(error: unknown): string {
    if (error instanceof HttpErrorResponse) {
      if (error.status === 403) {
        return 'The server refused offers for your account.';
      }
      const detail = (error.error as { detail?: string } | null)?.detail;
      if (detail) {
        return detail;
      }
    }

    return 'Offers could not be loaded. Check that the API is running.';
  }
}
