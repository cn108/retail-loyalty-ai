export type MatchState = 'Matched' | 'NeedsReview';
export type MatchMethod = 'GtinNew' | 'GtinExact';
export type CatalogueSort = 'name' | 'price' | 'confidence';
export type MatchStateFilter = 'all' | MatchState;

/** A listing as stored for the signed-in retailer. */
export interface CatalogueListing {
  gtin: string;
  name: string;
  brand: string;
  category: string;
  unit: string;
  price: number;
  currency: string;
  matchMethod: MatchMethod;
  matchConfidence: number;
  matchState: MatchState;
  canonicalProductId: string;
  canonicalName: string;
  sourceLabel: string;
  sourceTimestamp: string;
}

/** Counts for the whole catalogue, not for the current filter. */
export interface CatalogueSummary {
  listings: number;
  canonicalProducts: number;
  needsReview: number;
}

export interface Catalogue {
  listings: CatalogueListing[];
  summary: CatalogueSummary;
}

export interface ProductListing {
  retailerId: string;
  retailerName: string;
  isOwnRetailer: boolean;
  name: string;
  unit: string;
  price: number;
  currency: string;
  matchMethod: MatchMethod;
  matchConfidence: number;
  matchState: MatchState;
  sourceLabel: string;
  sourceTimestamp: string;
  unitComparable: boolean;
}

export interface ProductDetail {
  canonicalProductId: string;
  gtin: string;
  name: string;
  brand: string;
  category: string;
  unit: string;
  listings: ProductListing[];
  comparableListings: number;
  lowestComparablePrice: number | null;
  priceDifference: number | null;
  cheapestRetailerName: string | null;
}

export type ConnectorState =
  | 'Available'
  | 'Connected'
  | 'RefreshRequired'
  | 'Error'
  | 'Disconnected';

export interface ConnectorStatus {
  key: string;
  displayName: string;
  capabilities: string;
  state: ConnectorState;
  simulated: boolean;
  lastRefreshAt: string | null;
  lastError: string | null;
}

export interface ConnectorRun {
  startedAt: string;
  finishedAt: string;
  outcome: string;
  itemCount: number;
  failureReason: string | null;
  safeToRetry: boolean;
}

export const matchStateLabels: Record<MatchState, string> = {
  Matched: 'Matched',
  NeedsReview: 'Needs review',
};

export const matchMethodLabels: Record<MatchMethod, string> = {
  GtinNew: 'New GTIN',
  GtinExact: 'GTIN match',
};

export const connectorStateLabels: Record<ConnectorState, string> = {
  Available: 'Available',
  Connected: 'Connected',
  RefreshRequired: 'Refresh required',
  Error: 'Error',
  Disconnected: 'Disconnected',
};

/** Money label from a decimal and an ISO 4217 code. */
export function money(amount: number, currency: string): string {
  return new Intl.NumberFormat('en-GB', { style: 'currency', currency }).format(amount);
}

export function dateTimeLabel(isoDate: string): string {
  return new Date(isoDate).toLocaleString('en-GB', {
    day: 'numeric',
    month: 'short',
    year: 'numeric',
    hour: '2-digit',
    minute: '2-digit',
  });
}

/** The API sends a flags value such as "Catalogue, Inventory". */
export function capabilityLabels(capabilities: string): string[] {
  if (!capabilities || capabilities === 'None') {
    return [];
  }

  return capabilities
    .split(',')
    .map((label) => label.trim())
    .filter((label) => label.length > 0);
}
