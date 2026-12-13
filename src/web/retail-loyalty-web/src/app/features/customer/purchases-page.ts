import { HttpClient, HttpErrorResponse, HttpParams } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { AuthService } from '../../core/auth/auth.service';
import { dateTimeLabel, money } from '../../core/catalogue/catalogue.models';

interface PurchaseItem {
  rawDescription: string;
  gtin: string | null;
  canonicalProductId: string | null;
  canonicalName: string | null;
  quantity: number;
  unitPrice: number;
  lineTotal: number;
  resolved: boolean;
}

interface Purchase {
  id: string;
  retailerId: string;
  retailerName: string;
  storeName: string | null;
  occurredAt: string;
  currency: string;
  total: number;
  sourceLabel: string;
  importedAt: string;
  items: PurchaseItem[];
}

interface PagedPurchases {
  purchases: Purchase[];
  page: number;
  pageSize: number;
  totalCount: number;
  totalSpend: number;
}

interface ImportResult {
  batchId: string;
  status: string;
  purchasesImported: number;
  purchasesSkipped: number;
  rowsRejected: number;
  duplicate: boolean;
  issues: { lineNumber: number; reason: string }[];
}

@Component({
  selector: 'app-purchases-page',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <section class="mx-auto max-w-6xl px-4 py-10 sm:px-6">
      <p class="text-sm font-medium uppercase tracking-wide text-brand-700">Purchase history</p>
      <h1 class="mt-2 text-3xl font-semibold tracking-tight text-ink-950">Your purchases</h1>
      <p class="mt-2 max-w-3xl text-sm text-ink-600">
        Every purchase here is synthetic demo data. No real shop, payment or loyalty account is
        involved. Each row shows where the data came from and when it was imported.
      </p>

      <div class="mt-6 flex flex-wrap items-end gap-3">
        <button
          type="button"
          class="rounded-md bg-brand-600 px-4 py-2 text-sm font-medium text-white disabled:opacity-40"
          [disabled]="importing()"
          (click)="importDemo()"
        >
          {{ importing() ? 'Importing…' : 'Import demo purchases' }}
        </button>
        <p class="text-sm text-ink-600">
          Loads a fixed twelve-week history. A second import reports the stored batch and adds
          nothing.
        </p>
      </div>

      @if (importMessage()) {
        <div
          class="mt-3 rounded-md border border-brand-600/30 bg-brand-50 px-4 py-3 text-sm text-ink-800"
          role="status"
        >
          {{ importMessage() }}
        </div>
      }

      <div class="mt-6 grid gap-3 sm:grid-cols-3">
        <label class="block text-sm">
          <span class="font-medium text-ink-800">From</span>
          <input
            type="date"
            class="mt-1 w-full rounded-md border border-surface-200 bg-surface-0 px-3 py-2 text-ink-950"
            [value]="from()"
            (change)="setFrom($event)"
          />
        </label>
        <label class="block text-sm">
          <span class="font-medium text-ink-800">To</span>
          <input
            type="date"
            class="mt-1 w-full rounded-md border border-surface-200 bg-surface-0 px-3 py-2 text-ink-950"
            [value]="to()"
            (change)="setTo($event)"
          />
        </label>
        <label class="block text-sm">
          <span class="font-medium text-ink-800">Search item</span>
          <input
            type="search"
            class="mt-1 w-full rounded-md border border-surface-200 bg-surface-0 px-3 py-2 text-ink-950"
            placeholder="Product text on the receipt"
            [value]="search()"
            (input)="onSearch($event)"
          />
        </label>
      </div>

      @if (loading()) {
        <p class="mt-6 text-ink-600" role="status">Loading your purchase history…</p>
      } @else if (error()) {
        <div
          class="mt-6 rounded-md border border-status-down/30 bg-status-down/5 px-4 py-3 text-sm text-status-down"
          role="alert"
        >
          {{ error() }}
        </div>
      } @else if (summary(); as data) {
        @if (data.totalCount === 0) {
          <p class="mt-6 text-ink-600" role="status">
            You have no purchases yet. Use “Import demo purchases” to load the fixed demo history.
          </p>
        } @else {
          <p class="mt-6 text-sm text-ink-600" role="status">
            {{ data.totalCount }} purchases ·
            <strong class="text-ink-950">{{ total(data.totalSpend) }}</strong> in total across the
            current filter.
          </p>

          <div class="mt-3 overflow-x-auto rounded-xl border border-surface-200 bg-surface-0">
            <table class="min-w-full text-left text-sm">
              <caption class="sr-only">Your purchases, newest first</caption>
              <thead class="bg-surface-50 text-ink-600">
                <tr>
                  <th scope="col" class="px-4 py-3 font-medium">Date</th>
                  <th scope="col" class="px-4 py-3 font-medium">Retailer</th>
                  <th scope="col" class="px-4 py-3 font-medium">Items</th>
                  <th scope="col" class="px-4 py-3 font-medium">Total</th>
                  <th scope="col" class="px-4 py-3 font-medium">Source</th>
                  <th scope="col" class="px-4 py-3 font-medium"><span class="sr-only">Lines</span></th>
                </tr>
              </thead>
              <tbody class="divide-y divide-surface-200">
                @for (purchase of data.purchases; track purchase.id) {
                  <tr>
                    <td class="px-4 py-3 text-ink-800">{{ stamp(purchase.occurredAt) }}</td>
                    <td class="px-4 py-3">
                      <span class="block font-medium text-ink-950">{{ purchase.retailerName }}</span>
                      @if (purchase.storeName) {
                        <span class="block text-xs text-ink-600">{{ purchase.storeName }}</span>
                      }
                    </td>
                    <td class="px-4 py-3 text-ink-800">{{ purchase.items.length }}</td>
                    <td class="px-4 py-3 font-medium text-ink-950">
                      {{ amount(purchase.total, purchase.currency) }}
                    </td>
                    <td class="px-4 py-3 text-xs text-ink-600">
                      <span class="block">{{ purchase.sourceLabel }}</span>
                      <span class="block">Imported {{ stamp(purchase.importedAt) }}</span>
                    </td>
                    <td class="px-4 py-3 text-right">
                      <button
                        type="button"
                        class="text-sm text-brand-700 underline"
                        [attr.aria-expanded]="expandedId() === purchase.id"
                        (click)="toggle(purchase.id)"
                      >
                        {{ expandedId() === purchase.id ? 'Hide lines' : 'Show lines' }}
                      </button>
                    </td>
                  </tr>

                  @if (expandedId() === purchase.id) {
                    <tr class="bg-surface-50">
                      <td colspan="6" class="px-4 py-3">
                        <table class="min-w-full text-left text-sm">
                          <caption class="sr-only">Receipt lines for this purchase</caption>
                          <thead class="text-ink-600">
                            <tr>
                              <th scope="col" class="py-1 pr-4 font-medium">Receipt line</th>
                              <th scope="col" class="py-1 pr-4 font-medium">Matched product</th>
                              <th scope="col" class="py-1 pr-4 font-medium">Qty</th>
                              <th scope="col" class="py-1 pr-4 font-medium">Unit price</th>
                              <th scope="col" class="py-1 pr-4 font-medium">Line total</th>
                            </tr>
                          </thead>
                          <tbody>
                            @for (item of purchase.items; track item.rawDescription) {
                              <tr>
                                <td class="py-1 pr-4 text-ink-800">{{ item.rawDescription }}</td>
                                <td class="py-1 pr-4 text-ink-800">
                                  @if (item.resolved) {
                                    {{ item.canonicalName }}
                                  } @else {
                                    <span class="text-status-wait">Not matched to a catalogue product</span>
                                  }
                                </td>
                                <td class="py-1 pr-4 text-ink-800">{{ item.quantity }}</td>
                                <td class="py-1 pr-4 text-ink-800">
                                  {{ amount(item.unitPrice, purchase.currency) }}
                                </td>
                                <td class="py-1 pr-4 text-ink-800">
                                  {{ amount(item.lineTotal, purchase.currency) }}
                                </td>
                              </tr>
                            }
                          </tbody>
                        </table>
                      </td>
                    </tr>
                  }
                }
              </tbody>
            </table>
          </div>

          <div class="mt-4 flex items-center gap-3 text-sm">
            <button
              type="button"
              class="rounded-md border border-surface-200 px-3 py-2 text-ink-800 disabled:opacity-40"
              [disabled]="page() <= 1"
              (click)="goToPage(page() - 1)"
            >
              Previous
            </button>
            <span class="text-ink-600">Page {{ page() }} of {{ pageCount() }}</span>
            <button
              type="button"
              class="rounded-md border border-surface-200 px-3 py-2 text-ink-800 disabled:opacity-40"
              [disabled]="page() >= pageCount()"
              (click)="goToPage(page() + 1)"
            >
              Next
            </button>
          </div>
        }
      }
    </section>
  `,
})
export class PurchasesPage {
  private readonly http = inject(HttpClient);
  private readonly auth = inject(AuthService);

  protected readonly summary = signal<PagedPurchases | null>(null);
  protected readonly loading = signal(true);
  protected readonly error = signal<string | null>(null);
  protected readonly importing = signal(false);
  protected readonly importMessage = signal<string | null>(null);
  protected readonly expandedId = signal<string | null>(null);

  protected readonly from = signal('');
  protected readonly to = signal('');
  protected readonly search = signal('');
  protected readonly page = signal(1);
  protected readonly pageSize = 20;

  protected readonly pageCount = computed(() => {
    const data = this.summary();
    return data ? Math.max(1, Math.ceil(data.totalCount / data.pageSize)) : 1;
  });

  private searchTimer: ReturnType<typeof setTimeout> | null = null;

  constructor() {
    void this.load();
  }

  protected amount(value: number, currency: string): string {
    return money(value, currency);
  }

  protected total(value: number): string {
    const currency = this.summary()?.purchases[0]?.currency ?? 'GBP';
    return money(value, currency);
  }

  protected stamp(isoDate: string): string {
    return dateTimeLabel(isoDate);
  }

  protected setFrom(event: Event): void {
    this.from.set((event.target as HTMLInputElement).value);
    this.page.set(1);
    void this.load();
  }

  protected setTo(event: Event): void {
    this.to.set((event.target as HTMLInputElement).value);
    this.page.set(1);
    void this.load();
  }

  protected onSearch(event: Event): void {
    this.search.set((event.target as HTMLInputElement).value);

    if (this.searchTimer) {
      clearTimeout(this.searchTimer);
    }

    this.searchTimer = setTimeout(() => {
      this.page.set(1);
      void this.load();
    }, 250);
  }

  protected toggle(id: string): void {
    this.expandedId.set(this.expandedId() === id ? null : id);
  }

  protected goToPage(page: number): void {
    this.page.set(page);
    void this.load();
  }

  protected async importDemo(): Promise<void> {
    this.importing.set(true);
    this.importMessage.set(null);
    this.error.set(null);

    try {
      await this.auth.ensureCsrfToken();
      const result = await firstValueFrom(
        this.http.post<ImportResult>('/api/v1/demo/purchases/import', {
          // The key carries the demo history version. Version 2 adds one product
          // bought once, so a customer who imported version 1 receives only the new row.
          idempotencyKey: 'demo-history-v2',
        }),
      );

      if (result.duplicate) {
        this.importMessage.set(
          'This history was already imported. No new purchases were added.',
        );
      } else {
        this.importMessage.set(
          `Imported ${result.purchasesImported} purchases, skipped ${result.purchasesSkipped} duplicates and rejected ${result.rowsRejected} rows.`,
        );
      }

      this.expandedId.set(null);
      await this.load();
    } catch (error) {
      this.error.set(this.describe(error));
    } finally {
      this.importing.set(false);
    }
  }

  private async load(): Promise<void> {
    this.loading.set(true);
    this.error.set(null);

    try {
      let params = new HttpParams()
        .set('page', this.page())
        .set('pageSize', this.pageSize);

      if (this.from()) {
        params = params.set('from', `${this.from()}T00:00:00Z`);
      }
      if (this.to()) {
        params = params.set('to', `${this.to()}T23:59:59Z`);
      }
      if (this.search().trim()) {
        params = params.set('search', this.search().trim());
      }

      this.summary.set(
        await firstValueFrom(this.http.get<PagedPurchases>('/api/v1/purchases', { params })),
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
        return 'The server refused this history for your account.';
      }
      const detail = (error.error as { detail?: string } | null)?.detail;
      if (detail) {
        return detail;
      }
    }

    return 'The purchase history could not be loaded. Check that the API is running.';
  }
}
