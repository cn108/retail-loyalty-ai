import { expect, Page, test } from '@playwright/test';
import path from 'node:path';

/**
 * Browser checks for W3: the connector screen, the catalogue search and filter, and
 * the product detail with the simulated retailer comparison. The tests drive the
 * real UI and API against the development database with demo seeding.
 */

const password = 'Demo!Passw0rd';
const northgateRetailerId = '11111111-1111-4111-8111-111111111111';
const screenshotFolder = path.join(process.cwd(), '..', '..', '..', 'docs', 'qa', 'screenshots');

async function signIn(page: Page, email: string): Promise<void> {
  await page.goto('/sign-in');
  await page.getByLabel('Email').fill(email);
  await page.getByLabel('Password', { exact: true }).fill(password);
  await page.getByRole('button', { name: 'Sign in', exact: true }).click();
  // Wait for the session to be established before the next full page load, or the
  // reload can cancel the login response and drop its cookie.
  await page.waitForURL((url) => !url.pathname.startsWith('/sign-in'));
}

/** Connects the simulated connector if needed and refreshes the catalogue. */
async function ensureCatalogueImported(page: Page): Promise<void> {
  await page.goto('/admin/connectors');
  await expect(page.getByRole('heading', { name: 'Simulated connectors' })).toBeVisible();

  const connect = page.getByRole('button', { name: 'Connect', exact: true });
  if (await connect.isEnabled()) {
    await connect.click();
    await expect(page.getByRole('button', { name: 'Refresh catalogue' })).toBeEnabled();
  }

  await page.getByRole('button', { name: 'Refresh catalogue' }).click();
  await expect(page.getByText('Connected', { exact: true })).toBeVisible();
}

test('connector screen connects, refreshes and shows a run history', async ({ page }) => {
  await signIn(page, 'admin.northgate@demo.local');
  await expect(page).toHaveURL(/\/admin$/);

  await ensureCatalogueImported(page);

  await page.getByRole('button', { name: 'Show run history' }).click();
  await expect(page.getByRole('table')).toBeVisible();
  await expect(page.getByText('Succeeded').first()).toBeVisible();

  await expect(page.getByText('No credential is needed')).toBeVisible();
  await page.screenshot({ path: path.join(screenshotFolder, 'w3-connectors-desktop-1366.png'), fullPage: true });
});

test('catalogue search, filter and product comparison work in the browser', async ({ page }) => {
  await signIn(page, 'admin.northgate@demo.local');
  await ensureCatalogueImported(page);

  await page.goto('/admin/catalogue');
  await expect(page.getByRole('heading', { name: 'Catalogue', exact: true })).toBeVisible();
  await expect(page.getByText('Showing')).toBeVisible();

  const search = page.getByLabel('Search');
  await search.fill('porridge');
  await expect(page.getByRole('cell', { name: /Harbour Mill Porridge Oats/ })).toBeVisible();

  await search.fill('no such product zzz');
  await expect(page.getByText('No listing matches this search')).toBeVisible();

  await search.fill('porridge');
  await page.getByRole('button', { name: 'Needs review', exact: true }).click();
  await expect(page.getByText('No listing matches this search')).toBeVisible();

  await page.getByRole('button', { name: 'All', exact: true }).click();
  await expect(page.getByRole('cell', { name: /Harbour Mill Porridge Oats/ })).toBeVisible();
  await page.screenshot({ path: path.join(screenshotFolder, 'w3-catalogue-desktop-1366.png'), fullPage: true });

  await page.getByRole('link', { name: 'Open', exact: true }).first().click();
  await expect(page.getByRole('heading', { name: 'Retailer comparison' })).toBeVisible();
  await expect(page.getByText('Your listing')).toBeVisible();
  await expect(page.getByText('Simulated retailer prices for this product')).toBeAttached();
  await page.screenshot({ path: path.join(screenshotFolder, 'w3-product-detail-desktop-1366.png'), fullPage: true });
});

test('catalogue and product pages are refused to a customer account', async ({ page }) => {
  await signIn(page, 'customer.a@demo.local');
  await expect(page).toHaveURL(/\/app$/);

  await page.goto('/admin/catalogue');

  await expect(page).toHaveURL(/\/forbidden$/);
});
