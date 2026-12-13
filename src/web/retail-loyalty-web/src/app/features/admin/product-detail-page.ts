import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { AuthService } from '../../core/auth/auth.service';
import {
  ProductDetail,
  dateTimeLabel,
  matchMethodLabels,
  matchStateLabels,
  money,
} from '../../core/catalogue/catalogue.models';

@Component({
  selector: 'app-product-detail-page',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [RouterLink],
  template: `
    <section class="mx-auto max-w-5xl px-4 py-10 sm:px-6">
      <a routerLink="/admin/catalogue" class="text-sm text-brand-700 underline">Back to catalogue</a>

      @if (loading()) {
        <p class="mt-4 text-ink-600" role="status">Loading the product…</p>
      } @else if (error()) {
        <div
          class="mt-4 rounded-md border border-status-down/30 bg-status-down/5 px-4 py-3 text-sm text-status-down"
          role="alert"
        >
          {{ error() }}
        </div>
      } @else if (product(); as item) {
        <p class="mt-4 text-sm font-medium uppercase tracking-wide text-brand-700">Product detail</p>
        <h1 class="mt-2 text-3xl font-semibold tracking-tight text-ink-950">{{ item.name }}</h1>
        <p class="mt-1 text-ink-600">{{ item.brand }} · {{ item.category }}</p>

        <dl class="mt-6 grid gap-3 sm:grid-cols-3">
          <div class="card !p-4">
            <dt class="text-sm text-ink-600">GTIN</dt>
            <dd class="mt-1 font-mono text-sm text-ink-950">{{ item.gtin }}</dd>
          </div>
          <div class="card !p-4">
            <dt class="text-sm text-ink-600">Unit</dt>
            <dd class="mt-1 text-lg font-semibold text-ink-950">{{ item.unit }}</dd>
          </div>
          <div class="card !p-4">
            <dt class="text-sm text-ink-600">Lowest comparable price</dt>
            <dd class="mt-1 text-lg font-semibold text-ink-950">
              @if (item.lowestComparablePrice !== null) {
                {{ price(item.lowestComparablePrice, item.listings[0].currency) }}
              } @else {
                No comparable price
              }
            </dd>
          </div>
        </dl>

        <section class="mt-10" aria-labelledby="comparison-heading">
          <h2 id="comparison-heading" class="text-xl font-semibold text-ink-950">Retailer comparison</h2>
          <p class="mt-2 max-w-3xl text-sm text-ink-600">
            The same GTIN links these listings to one product. Every retailer below is simulated.
            Your own listing is marked. Prices are only compared when the unit matches
            {{ item.unit }}.
          </p>

          <div class="mt-4 overflow-x-auto rounded-xl border border-surface-200 bg-surface-0">
            <table class="min-w-full text-left text-sm">
              <caption class="sr-only">Simulated retailer prices for this product, lowest first</caption>
              <thead class="bg-surface-50 text-ink-600">
                <tr>
                  <th scope="col" class="px-4 py-3 font-medium">Retailer</th>
                  <th scope="col" class="px-4 py-3 font-medium">Listed name</th>
                  <th scope="col" class="px-4 py-3 font-medium">Unit</th>
                  <th scope="col" class="px-4 py-3 font-medium">Price</th>
                  <th scope="col" class="px-4 py-3 font-medium">Match</th>
                  <th scope="col" class="px-4 py-3 font-medium">Source</th>
                </tr>
              </thead>
              <tbody class="divide-y divide-surface-200">
                @for (listing of item.listings; track listing.retailerId) {
                  <tr [class.bg-brand-50]="listing.retailerId === cheapestRetailerId()">
                    <td class="px-4 py-3">
                      <span class="font-medium text-ink-950">{{ listing.retailerName }}</span>
                      @if (listing.isOwnRetailer) {
                        <span class="status-pill ml-2 border-surface-200 text-xs text-ink-600">Your listing</span>
                      }
                      @if (listing.retailerId === cheapestRetailerId()) {
                        <span class="status-pill ml-2 border-status-up/40 bg-status-up/10 text-xs text-status-up">
                          Lowest price
                        </span>
                      }
                    </td>
                    <td class="px-4 py-3 text-ink-800">{{ listing.name }}</td>
                    <td class="px-4 py-3 text-ink-800">
                      {{ listing.unit }}
                      @if (!listing.unitComparable) {
                        <span class="mt-1 block text-xs text-status-wait">Not comparable</span>
                      }
                    </td>
                    <td class="px-4 py-3 font-medium text-ink-950">{{ price(listing.price, listing.currency) }}</td>
                    <td class="px-4 py-3 text-xs text-ink-600">
                      {{ stateLabel(listing.matchState) }} · {{ listing.matchConfidence }}<br />
                      {{ methodLabel(listing.matchMethod) }}
                    </td>
                    <td class="px-4 py-3 text-xs text-ink-600">
                      {{ listing.sourceLabel }}<br />
                      {{ stamp(listing.sourceTimestamp) }}
                    </td>
                  </tr>
                }
              </tbody>
            </table>
          </div>

          @if (item.comparableListings < item.listings.length) {
            <p class="mt-3 text-sm text-status-wait">
              {{ item.listings.length - item.comparableListings }} listing(s) are excluded from the
              price comparison because their unit differs.
            </p>
          }

          @if (item.priceDifference !== null) {
            <p class="mt-3 text-sm text-ink-600">
              Price difference across the {{ item.comparableListings }} comparable simulated listings:
              <strong class="text-ink-950">{{ price(item.priceDifference, item.listings[0].currency) }}</strong>.
              Illustrative only: these are not real shop prices.
            </p>
          }
        </section>
      }
    </section>
  `,
})
export class ProductDetailPage {
  private readonly http = inject(HttpClient);
  private readonly auth = inject(AuthService);
  private readonly route = inject(ActivatedRoute);

  protected readonly product = signal<ProductDetail | null>(null);
  protected readonly loading = signal(true);
  protected readonly error = signal<string | null>(null);

  /** The retailer with the lowest comparable price, for the highlight. */
  protected readonly cheapestRetailerId = computed(() => {
    const item = this.product();
    if (!item || item.lowestComparablePrice === null) {
      return null;
    }

    return (
      item.listings.find(
        (listing) => listing.unitComparable && listing.price === item.lowestComparablePrice,
      )?.retailerId ?? null
    );
  });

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

  private async load(): Promise<void> {
    const retailerId = this.auth.user()?.retailerId;
    const productId = this.route.snapshot.paramMap.get('productId');

    if (!retailerId || !productId) {
      this.loading.set(false);
      this.error.set('This product is not part of your retailer catalogue.');
      return;
    }

    try {
      this.product.set(
        await firstValueFrom(
          this.http.get<ProductDetail>(
            `/api/v1/admin/retailer/${retailerId}/catalogue/products/${productId}`,
          ),
        ),
      );
    } catch (error) {
      const status = error instanceof HttpErrorResponse ? error.status : 0;
      this.error.set(
        status === 404
          ? 'This product is not part of your retailer catalogue.'
          : status === 403
            ? 'The server refused this product for your account.'
            : 'The product could not be loaded. Check that the API is running.',
      );
    } finally {
      this.loading.set(false);
    }
  }
}
