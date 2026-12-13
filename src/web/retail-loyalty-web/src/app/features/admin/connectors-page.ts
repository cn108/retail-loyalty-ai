import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { AuthService } from '../../core/auth/auth.service';
import {
  ConnectorRun,
  ConnectorState,
  ConnectorStatus,
  capabilityLabels,
  connectorStateLabels,
  dateTimeLabel,
} from '../../core/catalogue/catalogue.models';

@Component({
  selector: 'app-connectors-page',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <section class="mx-auto max-w-5xl px-4 py-10 sm:px-6">
      <p class="text-sm font-medium uppercase tracking-wide text-brand-700">Retailer connectors</p>
      <h1 class="mt-2 text-3xl font-semibold tracking-tight text-ink-950">Simulated connectors</h1>
      <p class="mt-2 max-w-3xl text-sm text-ink-600">
        Each connector reads a fixed synthetic catalogue. No credential is needed, no real retailer
        system is called, and a forced failure changes nothing outside this demo database.
      </p>

      @if (loading()) {
        <p class="mt-6 text-ink-600" role="status">Loading connectors…</p>
      } @else if (error() && connectors().length === 0) {
        <div
          class="mt-6 rounded-md border border-status-down/30 bg-status-down/5 px-4 py-3 text-sm text-status-down"
          role="alert"
        >
          {{ error() }}
        </div>
      } @else {
        @if (error()) {
          <div
            class="mt-6 rounded-md border border-status-down/30 bg-status-down/5 px-4 py-3 text-sm text-status-down"
            role="alert"
          >
            {{ error() }}
          </div>
        }

        <div class="mt-6 space-y-4">
          @for (connector of connectors(); track connector.key) {
            <article class="card">
              <div class="flex flex-wrap items-start justify-between gap-3">
                <div>
                  <h2 class="text-lg font-semibold text-ink-950">{{ connector.displayName }}</h2>
                  <p class="mt-1 text-xs text-ink-600">
                    Key <span class="font-mono">{{ connector.key }}</span> · Simulated source
                  </p>
                </div>
                <span
                  class="status-pill"
                  [class.border-status-up/40]="connector.state === 'Connected'"
                  [class.bg-status-up/10]="connector.state === 'Connected'"
                  [class.text-status-up]="connector.state === 'Connected'"
                  [class.border-status-wait/40]="connector.state === 'RefreshRequired' || connector.state === 'Disconnected'"
                  [class.bg-status-wait/10]="connector.state === 'RefreshRequired' || connector.state === 'Disconnected'"
                  [class.text-status-wait]="connector.state === 'RefreshRequired' || connector.state === 'Disconnected'"
                  [class.border-status-down/40]="connector.state === 'Error'"
                  [class.bg-status-down/10]="connector.state === 'Error'"
                  [class.text-status-down]="connector.state === 'Error'"
                  [class.border-surface-200]="connector.state === 'Available'"
                  [class.text-ink-600]="connector.state === 'Available'"
                >
                  {{ stateLabel(connector.state) }}
                </span>
              </div>

              <dl class="mt-4 grid gap-3 text-sm sm:grid-cols-3">
                <div>
                  <dt class="text-ink-600">Capabilities</dt>
                  <dd class="mt-1 text-ink-950">
                    @if (capabilities(connector.capabilities).length === 0) {
                      <span class="text-ink-600">None declared</span>
                    } @else {
                      {{ capabilities(connector.capabilities).join(', ') }}
                    }
                  </dd>
                </div>
                <div>
                  <dt class="text-ink-600">Last refresh</dt>
                  <dd class="mt-1 text-ink-950">
                    {{ connector.lastRefreshAt ? stamp(connector.lastRefreshAt) : 'Never' }}
                  </dd>
                </div>
                <div>
                  <dt class="text-ink-600">Last error</dt>
                  <dd class="mt-1 text-ink-950">{{ connector.lastError ?? 'None' }}</dd>
                </div>
              </dl>

              <div class="mt-4 flex flex-wrap items-center gap-2">
                <button
                  type="button"
                  class="rounded-md bg-brand-600 px-3 py-2 text-sm font-medium text-white disabled:opacity-40"
                  [disabled]="busyKey() === connector.key || !canConnect(connector.state)"
                  (click)="connect(connector)"
                >
                  Connect
                </button>
                <button
                  type="button"
                  class="rounded-md border border-surface-200 px-3 py-2 text-sm text-ink-800 disabled:opacity-40"
                  [disabled]="busyKey() === connector.key || !canDisconnect(connector.state)"
                  (click)="disconnect(connector)"
                >
                  Disconnect
                </button>
                <button
                  type="button"
                  class="rounded-md border border-brand-600 px-3 py-2 text-sm font-medium text-brand-700 disabled:opacity-40"
                  [disabled]="busyKey() === connector.key || !canRefresh(connector.state)"
                  (click)="refresh(connector)"
                >
                  Refresh catalogue
                </button>

                <label class="ml-2 inline-flex items-center gap-2 text-sm text-ink-600">
                  <input type="checkbox" [checked]="simulateFailure()" (change)="toggleSimulateFailure($event)" />
                  Simulate a failure on the next refresh
                </label>

                <button
                  type="button"
                  class="ml-auto text-sm text-brand-700 underline"
                  [attr.aria-expanded]="expandedKey() === connector.key"
                  (click)="toggleRuns(connector)"
                >
                  {{ expandedKey() === connector.key ? 'Hide run history' : 'Show run history' }}
                </button>
              </div>

              @if (busyKey() === connector.key) {
                <p class="mt-3 text-sm text-ink-600" role="status">Working…</p>
              }

              @if (expandedKey() === connector.key) {
                <div class="mt-4">
                  @if (runsLoading()) {
                    <p class="text-sm text-ink-600" role="status">Loading runs…</p>
                  } @else if (runs().length === 0) {
                    <p class="text-sm text-ink-600">No refresh attempt has been recorded yet.</p>
                  } @else {
                    <div class="overflow-x-auto rounded-lg border border-surface-200">
                      <table class="min-w-full text-left text-sm">
                        <caption class="sr-only">Recent refresh attempts, newest first</caption>
                        <thead class="bg-surface-50 text-ink-600">
                          <tr>
                            <th scope="col" class="px-3 py-2 font-medium">Started</th>
                            <th scope="col" class="px-3 py-2 font-medium">Outcome</th>
                            <th scope="col" class="px-3 py-2 font-medium">Items</th>
                            <th scope="col" class="px-3 py-2 font-medium">Reason</th>
                            <th scope="col" class="px-3 py-2 font-medium">Safe to retry</th>
                          </tr>
                        </thead>
                        <tbody class="divide-y divide-surface-200">
                          @for (run of runs(); track run.startedAt) {
                            <tr>
                              <td class="px-3 py-2 text-ink-800">{{ stamp(run.startedAt) }}</td>
                              <td class="px-3 py-2">
                                <span
                                  [class.text-status-up]="run.outcome === 'Succeeded'"
                                  [class.text-status-down]="run.outcome === 'Failed'"
                                >
                                  {{ run.outcome }}
                                </span>
                              </td>
                              <td class="px-3 py-2 text-ink-800">{{ run.itemCount }}</td>
                              <td class="px-3 py-2 text-ink-600">{{ run.failureReason ?? '—' }}</td>
                              <td class="px-3 py-2 text-ink-800">{{ run.safeToRetry ? 'Yes' : 'No' }}</td>
                            </tr>
                          }
                        </tbody>
                      </table>
                    </div>
                  }
                </div>
              }
            </article>
          }
        </div>
      }
    </section>
  `,
})
export class ConnectorsPage {
  private readonly http = inject(HttpClient);
  private readonly auth = inject(AuthService);

  protected readonly connectors = signal<ConnectorStatus[]>([]);
  protected readonly loading = signal(true);
  protected readonly error = signal<string | null>(null);
  protected readonly busyKey = signal<string | null>(null);
  protected readonly simulateFailure = signal(false);

  protected readonly expandedKey = signal<string | null>(null);
  protected readonly runs = signal<ConnectorRun[]>([]);
  protected readonly runsLoading = signal(false);

  constructor() {
    void this.load();
  }

  protected stateLabel(state: ConnectorState): string {
    return connectorStateLabels[state];
  }

  protected capabilities(value: string): string[] {
    return capabilityLabels(value);
  }

  protected stamp(isoDate: string): string {
    return dateTimeLabel(isoDate);
  }

  protected canConnect(state: ConnectorState): boolean {
    return state === 'Available' || state === 'Disconnected';
  }

  protected canDisconnect(state: ConnectorState): boolean {
    return state === 'Connected' || state === 'RefreshRequired' || state === 'Error';
  }

  protected canRefresh(state: ConnectorState): boolean {
    return state === 'Connected' || state === 'RefreshRequired' || state === 'Error';
  }

  protected toggleSimulateFailure(event: Event): void {
    this.simulateFailure.set((event.target as HTMLInputElement).checked);
  }

  protected connect(connector: ConnectorStatus): void {
    void this.act(connector, 'connect', {});
  }

  protected disconnect(connector: ConnectorStatus): void {
    void this.act(connector, 'disconnect', {});
  }

  protected refresh(connector: ConnectorStatus): void {
    void this.act(connector, 'refresh', { simulateFailure: this.simulateFailure() });
  }

  protected async toggleRuns(connector: ConnectorStatus): Promise<void> {
    if (this.expandedKey() === connector.key) {
      this.expandedKey.set(null);
      return;
    }

    this.expandedKey.set(connector.key);
    this.runs.set([]);
    this.runsLoading.set(true);

    try {
      this.runs.set(await this.fetchRuns(connector.key));
    } catch {
      this.error.set('The run history could not be loaded.');
    } finally {
      this.runsLoading.set(false);
    }
  }

  private async act(
    connector: ConnectorStatus,
    action: 'connect' | 'disconnect' | 'refresh',
    body: object,
  ): Promise<void> {
    const retailerId = this.auth.user()?.retailerId;
    if (!retailerId) {
      this.error.set('This account has no retailer tenant.');
      return;
    }

    this.busyKey.set(connector.key);
    this.error.set(null);

    try {
      await this.auth.ensureCsrfToken();
      await firstValueFrom(
        this.http.post(
          `/api/v1/admin/retailer/${retailerId}/connectors/${connector.key}/${action}`,
          body,
        ),
      );

      await this.load();

      if (this.expandedKey() === connector.key) {
        this.runs.set(await this.fetchRuns(connector.key));
      }
    } catch (error) {
      this.error.set(this.describe(error));
    } finally {
      this.busyKey.set(null);
    }
  }

  private async load(): Promise<void> {
    const retailerId = this.auth.user()?.retailerId;
    if (!retailerId) {
      this.loading.set(false);
      this.error.set('This account has no retailer tenant.');
      return;
    }

    try {
      this.connectors.set(
        await firstValueFrom(
          this.http.get<ConnectorStatus[]>(`/api/v1/admin/retailer/${retailerId}/connectors`),
        ),
      );
    } catch (error) {
      this.error.set(this.describe(error));
    } finally {
      this.loading.set(false);
    }
  }

  private fetchRuns(connectorKey: string): Promise<ConnectorRun[]> {
    const retailerId = this.auth.user()?.retailerId;
    return firstValueFrom(
      this.http.get<ConnectorRun[]>(
        `/api/v1/admin/retailer/${retailerId}/connectors/${connectorKey}/runs`,
      ),
    );
  }

  /** Reads the problem detail the API sends, so the demo shows the real reason. */
  private describe(error: unknown): string {
    if (error instanceof HttpErrorResponse) {
      if (error.status === 409) {
        return 'The connector state does not allow that action.';
      }
      if (error.status === 403) {
        return 'The server refused this connector for your account.';
      }
      const detail = (error.error as { detail?: string } | null)?.detail;
      if (detail) {
        return detail;
      }
    }

    return 'The connector action failed. Check that the API is running.';
  }
}
