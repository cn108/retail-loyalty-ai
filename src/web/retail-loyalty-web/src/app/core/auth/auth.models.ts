export type Role = 'Customer' | 'RetailerAdmin' | 'PlatformAdmin' | 'SupportReadOnly';

export type SessionState = 'unknown' | 'signed-in' | 'signed-out';

/** The signed-in user as returned by GET /api/v1/me. */
export interface CurrentUser {
  userId: string;
  email: string;
  displayName: string;
  roles: Role[];
  retailerId: string | null;
  retailerName: string | null;
  simulated: boolean;
}

export const roleLabels: Record<Role, string> = {
  Customer: 'Customer',
  RetailerAdmin: 'Retailer administrator',
  PlatformAdmin: 'Platform administrator',
  SupportReadOnly: 'Support (read only)',
};

/** Demo accounts seeded by the API in Development. Synthetic data only. */
export const demoAccounts: ReadonlyArray<{ label: string; email: string; role: Role }> = [
  { label: 'Customer A — regular shopper', email: 'customer.a@demo.local', role: 'Customer' },
  { label: 'Customer B — irregular shopper', email: 'customer.b@demo.local', role: 'Customer' },
  { label: 'Retailer admin — Northgate Market', email: 'admin.northgate@demo.local', role: 'RetailerAdmin' },
  { label: 'Platform admin', email: 'platform.admin@demo.local', role: 'PlatformAdmin' },
];

export const demoPassword = 'Demo!Passw0rd';
