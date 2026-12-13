import { expect, Page, test } from '@playwright/test';
import path from 'node:path';

/**
 * Browser checks for W5: the repeat-purchase page shows evidence and a predicted
 * window, and the customer can hide and restore one suggestion.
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

test('customer reads repeat purchases and hides one suggestion', async ({ page }) => {
  await signIn(page, 'customer.a@demo.local');

  // The insights page reads stored purchases, so make sure the demo history exists.
  await page.goto('/app/purchases');
  await page.getByRole('button', { name: 'Import demo purchases' }).click();
  await expect(
    page.getByRole('status').filter({ hasText: /Imported \d+ purchases|already imported/ }),
  ).toBeVisible();

  await page.goto('/app/insights');
  await expect(page.getByRole('heading', { name: 'What you buy again' })).toBeVisible();
  await expect(page.getByRole('heading', { name: 'Next needs' })).toBeVisible();

  const milk = page
    .locator('li')
    .filter({ hasText: 'Northgate Semi-Skimmed Milk' })
    .first();
  await expect(milk).toContainText('High confidence');
  await expect(milk).toContainText('Usually every');
  await expect(milk).toContainText('days (varies by');

  // One demo product is bought once, so the sparse-data rule is visible on screen.
  await expect(page.getByRole('heading', { name: 'Not enough history' })).toBeVisible();
  const appleJuice = page
    .locator('li')
    .filter({ hasText: 'Orchard Gold Apple Juice' })
    .first();
  await expect(appleJuice).toContainText('1 purchase(s)');
  await expect(appleJuice).toContainText('Fewer than three purchases');

  await page.screenshot({
    path: path.join(screenshotFolder, 'w5-insights-desktop-1366.png'),
    fullPage: true,
  });

  await page
    .getByRole('button', { name: 'Hide suggestion for Northgate Semi-Skimmed Milk' })
    .click();
  await expect(
    page.getByRole('status').filter({ hasText: 'no longer see a suggestion' }),
  ).toBeVisible();
  await expect(page.getByRole('heading', { name: 'Hidden suggestions' })).toBeVisible();

  await page
    .getByRole('button', { name: 'Show suggestion for Northgate Semi-Skimmed Milk' })
    .click();
  await expect(
    page.getByRole('status').filter({ hasText: 'is back in your suggestions' }),
  ).toBeVisible();
});
