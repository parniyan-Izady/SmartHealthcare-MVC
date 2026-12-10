import { expect, test } from '@playwright/test';

test('theme follows system preference until the user changes it', async ({ page }) => {
  await page.emulateMedia({ colorScheme: 'dark' });
  await page.goto('/');
  await expect(page.locator('html')).toHaveAttribute('data-theme', 'dark');
  await expect(page.getByRole('button', { name: 'Switch to light mode' })).toHaveAttribute('aria-pressed', 'true');
  await page.emulateMedia({ colorScheme: 'light' });
  await expect(page.locator('html')).toHaveAttribute('data-theme', 'light');
  await page.getByRole('button', { name: 'Switch to dark mode' }).click();
  await expect(page.locator('html')).toHaveAttribute('data-theme', 'dark');
  await page.reload();
  await expect(page.locator('html')).toHaveAttribute('data-theme', 'dark');
  await page.goto('/login');
  await expect(page.getByLabel('Email')).toHaveCSS('background-color', 'rgb(17, 24, 28)');
  await page.getByRole('button', { name: 'Switch to light mode' }).click();
  await page.reload();
  await expect(page.locator('html')).toHaveAttribute('data-theme', 'light');
  await expect(page.getByLabel('Email')).toHaveCSS('background-color', 'rgb(246, 245, 240)');
});

test('saved theme changes are reflected in another tab', async ({ context, page }) => {
  await page.emulateMedia({ colorScheme: 'light' });
  await page.goto('/');
  const other = await context.newPage();
  await other.goto('/');
  await page.getByRole('button', { name: 'Switch to dark mode' }).click();
  await expect(other.locator('html')).toHaveAttribute('data-theme', 'dark');
});

test('dark surfaces remain readable on authenticated pages', async ({ page }) => {
  await page.emulateMedia({ colorScheme: 'dark' });
  await page.goto('/login');
  await page.getByLabel('Email').fill('admin@demo.local');
  await page.getByLabel('Password', { exact: true }).fill('Demo123!');
  await page.getByRole('button', { name: 'Log in' }).click();
  await page.goto('/staff');
  await expect(page.locator('.table-wrap')).toHaveCSS('background-color', 'rgb(24, 34, 39)');
  await expect(page.getByRole('row').filter({ hasText: 'receptionist@demo.local' })).toBeVisible();
  await page.goto('/staff/dashboard');
  await expect(page.locator('.stats .card').first()).toHaveCSS('background-color', 'rgb(24, 34, 39)');
  await expect(page.getByRole('heading', { name: 'Clinical Operations Overview' })).toBeVisible();
});
