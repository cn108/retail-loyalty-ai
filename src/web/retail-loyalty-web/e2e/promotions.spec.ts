import { expect, Page, test } from '@playwright/test';
import path from 'node:path';

/**
 * Browser checks for W6: a retailer creates and activates a simulated promotion,
 * and the customer sees the offer with its terms, expiry and potential saving next
 * to three separate savings measures.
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

test('retailer publishes an offer and the customer sees it with separate savings', async ({
  page,
}) => {
  const title = `Porridge offer ${Date.now()}`;

  await signIn(page, 'admin.northgate@demo.local');
  await page.goto('/admin/promotions');
  await expect(page.getByRole('heading', { name: 'Simulated offers' })).toBeVisible();

  await page.getByLabel('Title').fill(title);
  await page.getByLabel('Discount value').fill('0.10');
  await page
    .getByRole('checkbox', { name: /Harbour Mill Porridge Oats/ })
    .first()
    .check();
  await page.getByRole('button', { name: 'Create draft promotion' }).click();
  await expect(page.getByRole('status').filter({ hasText: 'Draft promotion created' })).toBeVisible();

  const card = page.locator('li').filter({ hasText: title }).first();
  await expect(card).toContainText('Draft');
  await card.getByRole('button', { name: 'Activate' }).click();
  await expect(page.getByRole('status').filter({ hasText: 'Activate applied' })).toBeVisible();
  await expect(card).toContainText('Active');

  await page.screenshot({
    path: path.join(screenshotFolder, 'w6-promotions-desktop-1366.png'),
    fullPage: true,
  });

  await page.getByRole('button', { name: 'Sign out' }).click();
  await signIn(page, 'customer.a@demo.local');
  await page.goto('/app/offers');

  await expect(page.getByRole('heading', { name: 'Offers you can use now' })).toBeVisible();
  await expect(page.getByText(title).first()).toBeVisible();
  await expect(page.getByText('Save £0.10').first()).toBeVisible();
  await expect(page.getByRole('heading', { name: 'Your savings, three ways' })).toBeVisible();
  await expect(page.getByText('Potential savings').first()).toBeVisible();
  await expect(page.getByText('Observed differences').first()).toBeVisible();
  await expect(page.getByText('Realised demo savings').first()).toBeVisible();
  await expect(
    page.getByText('Potential, observed and realised demo savings are separate', {
      exact: false,
    }),
  ).toBeVisible();

  await page.screenshot({
    path: path.join(screenshotFolder, 'w6-offers-desktop-1366.png'),
    fullPage: true,
  });
});

test('offers are refused to a retailer administrator', async ({ page }) => {
  await signIn(page, 'admin.northgate@demo.local');

  const response = await page.request.get('/api/v1/offers');

  expect(response.status()).toBe(403);
});
