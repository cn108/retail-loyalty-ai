import { HttpClient, HttpErrorResponse, HttpParams } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { AuthService } from '../../core/auth/auth.service';
import {
  Catalogue,
  CatalogueSort,
  MatchStateFilter,
  dateTimeLabel,
  matchMethodLabels,
  matchStateLabels,
  money,
} from '../../core/catalogue/catalogue.models';

@Component({
  selector: 'app-catalogue-page',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [RouterLink],
  template: `
    <section class="mx-auto max-w-6xl px-4 py-10 sm:px-6">
      <p class="text-sm font-medium uppercase tracking-wide text-brand-700">Retailer catalogue</p>
      <h1 class="mt-2 text-3xl font-semibold tracking-tight text-ink-950">Catalogue</h1>
      <p class="mt-2 max-w-3xl text-sm text-ink-600">
        Every price and product here is simulated. No real retailer account is connected and no
        external catalogue was read.
      </p>

      @if (summary(); as counts) {
        <dl class="mt-6 grid gap-3 sm:grid-cols-3">
          <div class="card !p-4">
            <dt class="text-sm text-ink-600">Listings</dt>
            <dd class="mt-1 text-2xl font-semibold text-ink-950">{{ counts.listings }}</dd>
          </div>
          <div class="card !p-4">
            <dt class="text-sm text-ink-600">Canonical products</dt>
            <dd class="mt-1 text-2xl font-semibold text-ink-950">{{ counts.canonicalProducts }}</dd>
          </div>
          <div class="card !p-4">
            <dt class="text-sm text-ink-600">Need review</dt>
            <dd class="mt-1 text-2xl font-semibold text-ink-950">{{ counts.needsReview }}</dd>
          </div>
        </dl>
      }

      <div class="mt-8 grid gap-3 sm:grid-cols-[1fr_auto_auto] sm:items-end">
        <label class="block text-sm">
          <span class="font-medium text-ink-800">Search</span>
          <input
            type="search"
            class="mt-1 w-full rounded-md border border-surface-200 bg-surface-0 px-3 py-2 text-ink-950"
            placeholder="Product, brand or GTIN"
            [value]="search()"
            (input)="onSearchInput($event)"
          />
        </label>

        <div class="text-sm">
          <span class="font-medium text-ink-800">Match state</span>
          <div class="mt-1 flex gap-2" role="group" aria-label="Match state filter">
            @for (option of matchStateOptions; track option.value) {
              <button
                type="button"
                class="rounded-md border px-3 py-2 text-sm"
                [class.border-brand-600]="matchState() === option.value"
                [class.bg-brand-50]="matchState() === option.value"
                [class.text-brand-700]="matchState() === option.value"
                [class.border-surface-200]="matchState() !== option.value"
                [class.text-ink-600]="matchState() !== option.value"
                [attr.aria-pressed]="matchState() === option.value"
                (click)="setMatchState(option.value)"
              >
                {{ option.label }}
              </button>
            }
          </div>
        </div>

        <label class="block text-sm">
          <span class="font-medium text-ink-800">Sort</span>
          <select
            class="mt-1 w-full rounded-md border border-surface-200 bg-surface-0 px-3 py-2 text-ink-950"
            [value]="sort()"
            (change)="setSort($event)"
          >
            <option value="name">Product name</option>
            <option value="price">Lowest price first</option>
            <option value="confidence">Lowest confidence first</option>
          </select>
        </label>
      </div>

      @if (loading()) {
        <p class="mt-6 text-ink-600" role="status">Loading the catalogue…</p>
      } @else if (error()) {
        <div
          class="mt-6 rounded-md border border-status-down/30 bg-status-down/5 px-4 py-3 text-sm text-status-down"
          role="alert"
        >
          {{ error() }}
        </div>
      } @else {
        @if (listings().length === 0) {
          <p class="mt-6 text-ink-600" role="status">
            No listing matches this search. Import a catalogue from the
            <a routerLink="/admin/connectors" class="text-brand-700 underline">connectors page</a>.
          </p>
        } @else {
          <p class="mt-6 text-sm text-ink-600" role="status">
            Showing {{ listings().length }} of {{ summary()?.listings ?? listings().length }} listings.
          </p>

          <div class="mt-3 overflow-x-auto rounded-xl border border-surface-200 bg-surface-0">
            <table class="min-w-full text-left text-sm">
              <caption class="sr-only">
                Retailer listings with canonical product, unit, price, source and match state
              </caption>
              <thead class="bg-surface-50 text-ink-600">
                <tr>
                  <th scope="col" class="px-4 py-3 font-medium">Product</th>
                  <th scope="col" class="px-4 py-3 font-medium">GTIN</th>
                  <th scope="col" class="px-4 py-3 font-medium">Unit</th>
                  <th scope="col" class="px-4 py-3 font-medium">Price</th>
                  <th scope="col" class="px-4 py-3 font-medium">Match</th>
                  <th scope="col" class="px-4 py-3 font-medium">Source</th>
                  <th scope="col" class="px-4 py-3 font-medium"><span class="sr-only">Open</span></th>
                </tr>
              </thead>
              <tbody class="divide-y divide-surface-200">
                @for (listing of listings(); track listing.canonicalProductId + listing.gtin) {
                  <tr>
                    <td class="px-4 py-3">
                      <span class="block font-medium text-ink-950">{{ listing.canonicalName }}</span>
                      @if (listing.name !== listing.canonicalName) {
                        <span class="block text-xs text-ink-600">Listed as “{{ listing.name }}”</span>
                      }
                      <span class="block text-xs text-ink-600">{{ listing.brand }} · {{ listing.category }}</span>
                    </td>
                    <td class="px-4 py-3 font-mono text-xs text-ink-800">{{ listing.gtin }}</td>
                    <td class="px-4 py-3 text-ink-800">{{ listing.unit }}</td>
                    <td class="px-4 py-3 font-medium text-ink-950">
                      {{ price(listing.price, listing.currency) }}
                    </td>
                    <td class="px-4 py-3">
                      <span
                        class="status-pill text-xs"
                        [class.border-status-up/40]="listing.matchState === 'Matched'"
                        [class.bg-status-up/10]="listing.matchState === 'Matched'"
                        [class.text-status-up]="listing.matchState === 'Matched'"
                        [class.border-status-wait/40]="listing.matchState === 'NeedsReview'"
                        [class.bg-status-wait/10]="listing.matchState === 'NeedsReview'"
                        [class.text-status-wait]="listing.matchState === 'NeedsReview'"
                      >
                        {{ stateLabel(listing.matchState) }} · {{ listing.matchConfidence }}
                      </span>
                      <span class="mt-1 block text-xs text-ink-600">{{ methodLabel(listing.matchMethod) }}</span>
                    </td>
                    <td class="px-4 py-3 text-xs text-ink-600">
                      <span class="block">{{ listing.sourceLabel }}</span>
                      <span class="block">{{ stamp(listing.sourceTimestamp) }}</span>
                    </td>
                    <td class="px-4 py-3 text-right">
                      <a
                        [routerLink]="['/admin/catalogue/products', listing.canonicalProductId]"
                        class="text-brand-700 underline"
                      >
                        Open
                      </a>
                    </td>
                  </tr>
                }
              </tbody>
            </table>
          </div>
        }
      }
    </section>
  `,
})
export class CataloguePage {
  private readonly http = inject(HttpClient);
  private readonly auth = inject(AuthService);

  protected readonly listings = computed(() => this.catalogue()?.listings ?? []);
  protected readonly summary = computed(() => this.catalogue()?.summary ?? null);

  protected readonly catalogue = signal<Catalogue | null>(null);
  protected readonly loading = signal(true);
  protected readonly error = signal<string | null>(null);
  protected readonly search = signal('');
  protected readonly matchState = signal<MatchStateFilter>('all');
  protected readonly sort = signal<CatalogueSort>('name');

  protected readonly matchStateOptions: ReadonlyArray<{ value: MatchStateFilter; label: string }> = [
    { value: 'all', label: 'All' },
    { value: 'Matched', label: 'Matched' },
    { value: 'NeedsReview', label: 'Needs review' },
  ];

  private searchTimer: ReturnType<typeof setTimeout> | null = null;

  constructor() {
    void this.load();
  }

  protected price(amount: number, currency: string): string {
    return money(amount, currency);
  }

  protected stateLabel(state: 'Matched' | 'NeedsReview'): string {
    return matchStateLabels[state];
  }

  protected methodLabel(method: 'GtinNew' | 'GtinExact'): string {
    return matchMethodLabels[method];
  }

  protected stamp(isoDate: string): string {
    return dateTimeLabel(isoDate);
  }

  protected onSearchInput(event: Event): void {
    this.search.set((event.target as HTMLInputElement).value);

    if (this.searchTimer) {
      clearTimeout(this.searchTimer);
    }

    this.searchTimer = setTimeout(() => void this.load(), 250);
  }

  protected setMatchState(value: MatchStateFilter): void {
    this.matchState.set(value);
    void this.load();
  }

  protected setSort(event: Event): void {
    this.sort.set((event.target as HTMLSelectElement).value as CatalogueSort);
    void this.load();
  }

  private async load(): Promise<void> {
    const retailerId = this.auth.user()?.retailerId;
    if (!retailerId) {
      this.loading.set(false);
      this.error.set('This account has no retailer tenant.');
      return;
    }

    this.loading.set(true);
    this.error.set(null);

    try {
      let params = new HttpParams().set('sort', this.sort());
      const search = this.search().trim();
      if (search) {
        params = params.set('search', search);
      }
      if (this.matchState() !== 'all') {
        params = params.set('matchState', this.matchState());
      }

      this.catalogue.set(
        await firstValueFrom(
          this.http.get<Catalogue>(`/api/v1/admin/retailer/${retailerId}/catalogue`, { params }),
        ),
      );
    } catch (error) {
      const status = error instanceof HttpErrorResponse ? error.status : 0;
      this.error.set(
        status === 403
          ? 'The server refused this catalogue for your account.'
          : 'The catalogue could not be loaded. Check that the API is running.',
      );
    } finally {
      this.loading.set(false);
    }
  }
}
