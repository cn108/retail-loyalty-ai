import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { AuthService } from '../../core/auth/auth.service';

type Confidence = 'Insufficient' | 'Low' | 'Medium' | 'High';
type Status = 'InsufficientHistory' | 'Upcoming' | 'Due' | 'Overdue';

interface InsightReason {
  code: string;
  text: string;
}

interface Replenishment {
  canonicalProductId: string;
  productName: string;
  brand: string;
  unit: string;
  currency: string;
  purchaseCount: number;
  intervalCount: number;
  medianIntervalDays: number | null;
  variabilityDays: number | null;
  typicalQuantity: number | null;
  lastPurchasedAt: string | null;
  windowStart: string | null;
  windowEnd: string | null;
  status: Status;
  confidence: Confidence;
  hasSufficientHistory: boolean;
  dismissed: boolean;
  reasons: InsightReason[];
  calculationVersion: string;
  calculatedAt: string;
}

interface InsightsSummary {
  productsWithHistory: number;
  repeatPurchases: number;
  dueNow: number;
  overdue: number;
  insufficientHistory: number;
  dismissed: number;
  nextUp: Replenishment[];
  calculationVersion: string;
  calculatedAt: string;
}

const confidenceLabels: Record<Confidence, string> = {
  Insufficient: 'Not enough history',
  Low: 'Low confidence',
  Medium: 'Medium confidence',
  High: 'High confidence',
};

@Component({
  selector: 'app-insights-page',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [RouterLink],
  template: `
    <section class="mx-auto max-w-5xl px-4 py-10 sm:px-6">
      <p class="text-sm font-medium uppercase tracking-wide text-brand-700">Purchase insights</p>
      <h1 class="mt-2 text-3xl font-semibold tracking-tight text-ink-950">
        What you buy again
      </h1>
      <p class="mt-2 max-w-3xl text-sm text-ink-600">
        Every figure here is calculated from your synthetic demo purchases. The app measures the
        gaps between your purchases and predicts a window only when there is enough history. No AI
        model writes these dates, and no prediction is a guarantee that you have run out.
      </p>

      @if (loading()) {
        <p class="mt-6 text-ink-600" role="status">Calculating your repeat purchases…</p>
      } @else if (error()) {
        <div
          class="mt-6 rounded-md border border-status-down/30 bg-status-down/5 px-4 py-3 text-sm text-status-down"
          role="alert"
        >
          {{ error() }}
        </div>
      } @else if (summary(); as data) {
        @if (notice()) {
          <div
            class="mt-4 rounded-md border border-brand-600/30 bg-brand-50 px-4 py-3 text-sm text-ink-800"
            role="status"
          >
            {{ notice() }}
          </div>
        }

        <dl class="mt-6 grid gap-3 sm:grid-cols-4">
          <div class="card">
            <dt class="text-sm text-ink-600">Products with history</dt>
            <dd class="mt-1 text-2xl font-semibold text-ink-950">{{ data.productsWithHistory }}</dd>
          </div>
          <div class="card">
            <dt class="text-sm text-ink-600">Repeat purchases found</dt>
            <dd class="mt-1 text-2xl font-semibold text-ink-950">{{ data.repeatPurchases }}</dd>
          </div>
          <div class="card">
            <dt class="text-sm text-ink-600">Due or overdue</dt>
            <dd class="mt-1 text-2xl font-semibold text-ink-950">{{ data.dueNow + data.overdue }}</dd>
          </div>
          <div class="card">
            <dt class="text-sm text-ink-600">Not enough history</dt>
            <dd class="mt-1 text-2xl font-semibold text-ink-950">{{ data.insufficientHistory }}</dd>
          </div>
        </dl>

        @if (data.productsWithHistory === 0) {
          <p class="mt-6 text-ink-600" role="status">
            There is no purchase history yet.
            <a routerLink="/app/purchases" class="text-brand-700 underline">Import demo purchases</a>
            to see repeat purchases and replenishment windows.
          </p>
        }

        @if (visible().length > 0) {
          <h2 class="mt-10 text-xl font-semibold text-ink-950">Next needs</h2>
          <p class="mt-1 text-sm text-ink-600">
            Sorted by the predicted window. Each card shows the evidence and lets you hide it.
          </p>

          <ul class="mt-4 space-y-4">
            @for (item of visible(); track item.canonicalProductId) {
              <li class="card">
                <div class="flex flex-wrap items-start justify-between gap-3">
                  <div>
                    <h3 class="text-lg font-semibold text-ink-950">{{ item.productName }}</h3>
                    <p class="text-sm text-ink-600">{{ item.brand }} · {{ item.unit }}</p>
                  </div>
                  <span
                    class="rounded-full px-3 py-1 text-xs font-medium"
                    [class]="badgeClass(item)"
                  >
                    {{ confidenceLabel(item.confidence) }}
                  </span>
                </div>

                <dl class="mt-4 grid gap-3 text-sm sm:grid-cols-2">
                  <div>
                    <dt class="text-ink-600">Last bought</dt>
                    <dd class="text-ink-950">{{ day(item.lastPurchasedAt) }}</dd>
                  </div>
                  <div>
                    <dt class="text-ink-600">Usually every</dt>
                    <dd class="text-ink-950">
                      {{ item.medianIntervalDays }} days (varies by {{ item.variabilityDays }})
                    </dd>
                  </div>
                  <div>
                    <dt class="text-ink-600">Typical quantity</dt>
                    <dd class="text-ink-950">{{ item.typicalQuantity }}</dd>
                  </div>
                  <div>
                    <dt class="text-ink-600">{{ statusLabel(item) }}</dt>
                    <dd class="text-ink-950">{{ windowLabel(item) }}</dd>
                  </div>
                </dl>

                <p class="mt-4 text-xs text-ink-600">
                  {{ item.purchaseCount }} purchases and {{ item.intervalCount }} gaps inside the
                  analysis window · calculated {{ stamp(item.calculatedAt) }} ·
                  {{ item.calculationVersion }}
                </p>

                <ul class="mt-3 space-y-1 text-sm text-ink-800">
                  @for (reason of item.reasons; track reason.code) {
                    <li>• {{ reason.text }}</li>
                  }
                </ul>

                <button
                  type="button"
                  class="mt-4 rounded-md border border-surface-200 px-3 py-2 text-sm text-ink-800"
                  [attr.aria-label]="'Hide suggestion for ' + item.productName"
                  (click)="dismiss(item)"
                >
                  Hide suggestion
                </button>
              </li>
            }
          </ul>
        }

        @if (insufficient().length > 0) {
          <h2 class="mt-10 text-xl font-semibold text-ink-950">Not enough history</h2>
          <p class="mt-1 text-sm text-ink-600">
            Fewer than three purchases, so the app does not guess a date.
          </p>
          <ul class="mt-4 space-y-2">
            @for (item of insufficient(); track item.canonicalProductId) {
              <li class="card text-sm">
                <span class="font-medium text-ink-950">{{ item.productName }}</span>
                <span class="text-ink-600"> · {{ item.purchaseCount }} purchase(s)</span>
                <ul class="mt-2 space-y-1 text-ink-800">
                  @for (reason of item.reasons; track reason.code) {
                    <li>• {{ reason.text }}</li>
                  }
                </ul>
              </li>
            }
          </ul>
        }

        @if (hidden().length > 0) {
          <h2 class="mt-10 text-xl font-semibold text-ink-950">Hidden suggestions</h2>
          <p class="mt-1 text-sm text-ink-600">
            You hid {{ hidden().length }} suggestion(s). Your purchase history is unchanged.
          </p>
          <ul class="mt-4 space-y-2">
            @for (item of hidden(); track item.canonicalProductId) {
              <li class="flex flex-wrap items-center justify-between gap-3 text-sm">
                <span class="text-ink-800">{{ item.productName }}</span>
                <button
                  type="button"
                  class="rounded-md border border-surface-200 px-3 py-1 text-sm text-ink-800"
                  [attr.aria-label]="'Show suggestion for ' + item.productName"
                  (click)="restore(item)"
                >
                  Show again
                </button>
              </li>
            }
          </ul>
        }
      }
    </section>
  `,
})
export class InsightsPage {
  private readonly http = inject(HttpClient);
  private readonly auth = inject(AuthService);

  protected readonly summary = signal<InsightsSummary | null>(null);
  protected readonly items = signal<Replenishment[]>([]);
  protected readonly loading = signal(true);
  protected readonly error = signal<string | null>(null);
  protected readonly notice = signal<string | null>(null);

  protected readonly visible = computed(() =>
    this.items().filter((item) => item.hasSufficientHistory && !item.dismissed),
  );

  protected readonly insufficient = computed(() =>
    this.items().filter((item) => !item.hasSufficientHistory),
  );

  protected readonly hidden = computed(() => this.items().filter((item) => item.dismissed));

  constructor() {
    void this.load();
  }

  protected confidenceLabel(confidence: Confidence): string {
    return confidenceLabels[confidence];
  }

  protected badgeClass(item: Replenishment): string {
    switch (item.confidence) {
      case 'High':
        return 'bg-brand-50 text-brand-700';
      case 'Medium':
        return 'bg-surface-100 text-ink-800';
      default:
        return 'bg-status-wait/10 text-status-wait';
    }
  }

  protected statusLabel(item: Replenishment): string {
    return item.status === 'Overdue' ? 'Predicted window ended' : 'Predicted window';
  }

  protected windowLabel(item: Replenishment): string {
    if (!item.windowStart || !item.windowEnd) {
      return 'No date predicted';
    }

    return `${this.day(item.windowStart)} to ${this.day(item.windowEnd)}`;
  }

  protected day(isoDate: string | null): string {
    if (!isoDate) {
      return '—';
    }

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

  protected async dismiss(item: Replenishment): Promise<void> {
    await this.write('POST', item, `You will no longer see a suggestion for ${item.productName}.`);
  }

  protected async restore(item: Replenishment): Promise<void> {
    await this.write('DELETE', item, `${item.productName} is back in your suggestions.`);
  }

  private async write(method: 'POST' | 'DELETE', item: Replenishment, message: string): Promise<void> {
    this.error.set(null);
    this.notice.set(null);

    try {
      await this.auth.ensureCsrfToken();
      await firstValueFrom(
        this.http.request(method, `/api/v1/insights/${item.canonicalProductId}/dismiss`, {
          body: {},
        }),
      );
      this.notice.set(message);
      await this.load(false);
    } catch (error) {
      this.error.set(this.describe(error));
    }
  }

  private async load(showSpinner = true): Promise<void> {
    if (showSpinner) {
      this.loading.set(true);
    }
    this.error.set(null);

    try {
      const [summary, items] = await Promise.all([
        firstValueFrom(this.http.get<InsightsSummary>('/api/v1/insights/summary')),
        firstValueFrom(this.http.get<Replenishment[]>('/api/v1/insights/replenishment')),
      ]);

      this.summary.set(summary);
      this.items.set(items);
    } catch (error) {
      this.error.set(this.describe(error));
    } finally {
      this.loading.set(false);
    }
  }

  private describe(error: unknown): string {
    if (error instanceof HttpErrorResponse) {
      if (error.status === 403) {
        return 'The server refused insights for your account.';
      }
      const detail = (error.error as { detail?: string } | null)?.detail;
      if (detail) {
        return detail;
      }
    }

    return 'Insights could not be loaded. Check that the API is running.';
  }
}
