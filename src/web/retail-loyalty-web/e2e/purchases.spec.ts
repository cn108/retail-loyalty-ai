import { expect, Page, test } from '@playwright/test';
import path from 'node:path';

/**
 * Browser checks for W4: the demo import, the purchase list with source and
 * imported date, the receipt lines and the paging.
 */

const password = 'Demo!Passw0rd';
const screenshotFolder = path.join(process.cwd(), '..', '..', '..', 'docs', 'qa', 'screenshots');

async function signIn(page: Page, email: string): Promise<void> {
  await page.goto('/sign-in');
  await page.getByLabel('Email').fill(email);
  await page.getByLabel('Password', { exact: true }).fill(password);
  await page.getByRole('button', { name: 'Sign in', exact: true }).click();
  await page.waitForURL((url) => !url.pathname.startsWith('/sign-in'));
}

test('customer imports the demo history and browses it', async ({ page }) => {
  await signIn(page, 'customer.a@demo.local');

  await page.goto('/app/purchases');
  await expect(page.getByRole('heading', { name: 'Your purchases' })).toBeVisible();

  await page.getByRole('button', { name: 'Import demo purchases' }).click();
  await expect(page.getByRole('status').filter({ hasText: /Imported \d+ purchases|already imported/ }))
    .toBeVisible();

  await expect(page.getByRole('table').first()).toBeVisible();
  await expect(page.getByText('Simulated purchase history (demo)').first()).toBeVisible();
  await expect(page.getByText('Imported ', { exact: false }).first()).toBeVisible();

  await page.getByRole('button', { name: 'Show lines' }).first().click();
  await expect(page.getByRole('cell', { name: 'Receipt line' })).toBeVisible();
  await page.screenshot({
    path: path.join(screenshotFolder, 'w4-purchases-desktop-1366.png'),
    fullPage: true,
  });

  // A repeated import reports the stored batch and adds nothing.
  await page.getByRole('button', { name: 'Import demo purchases' }).click();
  await expect(page.getByText('This history was already imported')).toBeVisible();

  await page.getByLabel('Search item').fill('porridge');
  await expect(page.getByRole('status').filter({ hasText: /\d+ purchases ·/ })).toBeVisible();
  await page.getByRole('button', { name: 'Show lines' }).first().click();
  await expect(page.getByRole('cell', { name: /Porridge/ }).first()).toBeVisible();

  await page.getByLabel('Search item').fill('');
  await expect(page.getByRole('button', { name: 'Next' })).toBeEnabled();
});

test('purchase history is refused to a retailer administrator', async ({ page }) => {
  await signIn(page, 'admin.northgate@demo.local');
  await expect(page).toHaveURL(/\/admin$/);

  const response = await page.request.get('/api/v1/purchases');

  expect(response.status()).toBe(403);
});
