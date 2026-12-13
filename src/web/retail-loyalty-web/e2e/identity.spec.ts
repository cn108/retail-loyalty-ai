import { expect, Page, test } from '@playwright/test';

const password = 'Demo!Passw0rd';

async function signIn(page: Page, email: string): Promise<void> {
  await page.goto('/sign-in');
  await page.getByLabel('Email').fill(email);
  await page.getByLabel('Password', { exact: true }).fill(password);
  await page.getByRole('button', { name: 'Sign in', exact: true }).click();
}

test('signed-out visitor is sent to sign-in and keeps the return URL', async ({ page }) => {
  await page.goto('/app');

  await expect(page).toHaveURL(/\/sign-in\?returnUrl=%2Fapp$/);
  await expect(page.getByRole('heading', { name: 'Sign in to the demo' })).toBeVisible();
});

test('customer signs in and lands on the overview', async ({ page }) => {
  await signIn(page, 'customer.a@demo.local');

  await expect(page).toHaveURL(/\/app$/);
  await expect(page.getByText('Hello, Alex Morgan')).toBeVisible();
});

test('retailer admin reaches the workspace and is refused the platform page', async ({ page }) => {
  await signIn(page, 'admin.northgate@demo.local');

  await expect(page).toHaveURL(/\/admin$/);
  await expect(page.getByText('Northgate Market').first()).toBeVisible();

  // Cross-role refusal: the platform page belongs to the platform admin.
  await page.goto('/platform');

  await expect(page).toHaveURL(/\/forbidden$/);
  await expect(
    page.getByRole('heading', { name: 'This area is not available to your role' }),
  ).toBeVisible();
});

test('retailer admin session is refused another retailer workspace URL', async ({ page }) => {
  await signIn(page, 'admin.northgate@demo.local');
  await expect(page).toHaveURL(/\/admin$/);
  await expect(page.getByText('Northgate Market').first()).toBeVisible();

  // The UI has no page URL that names a retailer: /admin asks for the tenant in the
  // signed-in account. So the swap is made on the same browser session's API call.
  const own = await page.request.get(
    '/api/v1/admin/retailer/11111111-1111-4111-8111-111111111111/workspace',
  );
  expect(own.status()).toBe(200);
  expect(await own.text()).toContain('Northgate Market');

  const other = await page.request.get(
    '/api/v1/admin/retailer/22222222-2222-4222-8222-222222222222/workspace',
  );
  expect(other.status()).toBe(403);
  expect(await other.text()).not.toContain('Larkspur');
});

test('signed-in customer is redirected away from sign-in', async ({ page }) => {
  await signIn(page, 'customer.b@demo.local');
  await expect(page).toHaveURL(/\/app$/);

  await page.goto('/sign-in');

  await expect(page).toHaveURL(/\/app$/);
  await expect(page.getByText('Hello, Blair Okafor')).toBeVisible();
});

test('visitor can create a demo account from the registration page', async ({ page }) => {
  const unique = Date.now();
  const email = `customer.e2e.${unique}@demo.local`;

  await page.goto('/sign-in');
  await page.getByRole('link', { name: 'Create a demo account' }).click();

  await expect(page).toHaveURL(/\/register$/);
  await page.getByLabel('Display name').fill('E2E Shopper');
  await page.getByLabel('Email').fill(email);
  await page.getByLabel('Password', { exact: true }).fill(password);
  await page.getByLabel('Confirm password').fill(password);
  await page.getByRole('button', { name: 'Create account' }).click();

  await expect(page).toHaveURL(/\/app$/);
  await expect(page.getByText('Hello, E2E Shopper')).toBeVisible();
});
