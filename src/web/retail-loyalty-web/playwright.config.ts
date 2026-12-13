import { defineConfig, devices } from '@playwright/test';

/**
 * Browser checks for G2 (T2.9): sign-in, route guards and cross-role refusal.
 * The config starts the real API and the Angular dev server when they are not
 * already running. The API uses the development database and demo seeding.
 */
export default defineConfig({
  testDir: './e2e',
  fullyParallel: false,
  workers: 1,
  retries: 0,
  timeout: 30_000,
  expect: { timeout: 10_000 },
  reporter: [['list'], ['html', { open: 'never' }]],
  use: {
    baseURL: 'http://127.0.0.1:4200',
    trace: 'retain-on-failure',
    screenshot: 'only-on-failure',
  },
  projects: [{ name: 'chromium', use: { ...devices['Desktop Chrome'] } }],
  webServer: [
    {
      command: 'dotnet run --project ../../server/RetailLoyalty.Api -- --urls http://127.0.0.1:5099',
      url: 'http://127.0.0.1:5099/health/live',
      reuseExistingServer: true,
      timeout: 180_000,
      env: { ASPNETCORE_ENVIRONMENT: 'Development' },
    },
    {
      command: 'npm start',
      url: 'http://127.0.0.1:4200',
      reuseExistingServer: true,
      timeout: 180_000,
      env: { PORT: '4200' },
    },
  ],
});
