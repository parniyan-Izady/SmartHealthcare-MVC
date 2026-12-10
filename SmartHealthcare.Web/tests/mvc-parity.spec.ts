import { expect, test, type Page, type TestInfo } from '@playwright/test';
import { resolve } from 'node:path';

const reference = process.env.MVC_PARITY_URL;
test.skip(!reference, 'Set MVC_PARITY_URL to an isolated, seeded MVC instance.');
test.setTimeout(120_000);

async function prepareReference(page: Page) {
  const assets = process.env.MVC_PARITY_ASSETS;
  if (!assets) return;
  await page.route('https://cdn.tailwindcss.com/**', route => route.fulfill({ path: resolve(assets, 'tailwind.js'), contentType: 'text/javascript' }));
  await page.route('https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css', route => route.fulfill({ path: resolve(assets, 'fontawesome.css'), contentType: 'text/css' }));
  await page.route('https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/webfonts/*.woff2', route => route.fulfill({ path: resolve(assets, new URL(route.request().url()).pathname.split('/').pop()!), contentType: 'font/woff2' }));
}

async function capturePair(mvc: Page, react: Page, testInfo: TestInfo, name: string) {
  await expect(mvc.locator('main')).toBeVisible();
  await expect(react.locator('main')).toBeVisible();
  const mvcPath = testInfo.outputPath(`${name}-mvc.png`);
  const reactPath = testInfo.outputPath(`${name}-react.png`);
  await mvc.screenshot({ path: mvcPath, fullPage: true });
  await react.screenshot({ path: reactPath, fullPage: true });
  await testInfo.attach(`${name}-mvc`, { path: mvcPath, contentType: 'image/png' });
  await testInfo.attach(`${name}-react`, { path: reactPath, contentType: 'image/png' });
}

test('public reference pages and React equivalents render', async ({ page, browser }, testInfo) => {
  const context = await browser.newContext();
  const mvc = await context.newPage();
  await prepareReference(mvc);
  for (const [name, mvcPath, reactPath] of [
    ['home', '/', '/'],
    ['doctors', '/Doctor', '/doctors'],
    ['login', '/Account/Login', '/login'],
    ['register', '/Account/Register', '/register'],
    ['privacy', '/Home/Privacy', '/privacy'],
  ]) {
    const response = await mvc.goto(`${reference}${mvcPath}`);
    expect.soft(response?.status(), mvcPath).toBe(200);
    if (response?.status() !== 200) {
      const body = await response!.text();
      console.log(`${mvcPath}: ${body.match(/<h2[^>]*>([\s\S]*?)<\/h2>/i)?.[1]?.replace(/<[^>]*>/g, '') ?? 'HTTP error'}`);
      await testInfo.attach(`${name}-mvc-error`, { body, contentType: 'text/html' });
      continue;
    }
    await page.goto(reactPath);
    if (process.env.MVC_PARITY_ASSETS) await expect(mvc.locator('body')).toHaveCSS('display', 'flex');
    if (name === 'home') {
      for (const current of [mvc, page]) {
        await expect(current.getByRole('heading', { name: 'Compassionate Care, Advanced Medicine.' })).toBeVisible();
        await expect(current.getByRole('heading', { name: 'Our Medical Specialists' })).toBeVisible();
        await expect(current.getByRole('link', { name: 'Find a Specialist' })).toBeVisible();
      }
    }
    await capturePair(mvc, page, testInfo, name);
  }
  await context.close();
});

test('administrator reference pages and React equivalents render', async ({ page, browser }, testInfo) => {
  const context = await browser.newContext();
  const mvc = await context.newPage();
  await prepareReference(mvc);
  await mvc.goto(`${reference}/Account/Login`);
  await mvc.getByLabel('Email').fill('superadmin@smarthealthcare.com');
  await mvc.getByLabel('Password', { exact: true }).fill('SuperAdmin123!');
  await mvc.getByRole('button', { name: 'Sign In' }).click();
  await expect(mvc).not.toHaveURL(/Account\/Login/i);
  await page.goto('/login');
  await page.getByLabel('Email').fill('admin@demo.local');
  await page.getByLabel('Password', { exact: true }).fill('Demo123!');
  await page.getByRole('button', { name: 'Log in' }).click();
  await expect(page.getByRole('button', { name: 'Log out' })).toBeVisible();
  for (const [name, mvcPath, reactPath] of [
    ['profile', '/Account/Profile', '/profile'],
    ['doctor-create', '/Doctor/Create', '/doctors/new'],
    ['appointments', '/Appointment', '/appointments'],
    ['booking', '/Appointment/Book', '/appointments/book'],
    ['staff-dashboard', '/Staff/Dashboard', '/staff/dashboard'],
    ['patients', '/Staff/Patient', '/patients'],
    ['patient-create', '/Staff/Patient/Create', '/patients/new'],
    ['staff', '/Staff/Users', '/staff'],
    ['staff-create', '/Staff/Users/Create', '/staff/new'],
  ]) {
    const response = await mvc.goto(`${reference}${mvcPath}`);
    expect.soft(response?.status(), mvcPath).toBe(200);
    if (response?.status() !== 200) {
      const body = await response!.text();
      console.log(`${mvcPath}: ${body.match(/<h2[^>]*>([\s\S]*?)<\/h2>/i)?.[1]?.replace(/<[^>]*>/g, '') ?? 'HTTP error'}`);
      await testInfo.attach(`${name}-mvc-error`, { body, contentType: 'text/html' });
      continue;
    }
    await page.goto(reactPath);
    if (process.env.MVC_PARITY_ASSETS) await expect(mvc.locator('body')).toHaveCSS('display', 'flex');
    await capturePair(mvc, page, testInfo, name);
  }
  await context.close();
});

test('patient registration and logout work in both implementations', async ({ page, browser }) => {
  const context = await browser.newContext();
  const mvc = await context.newPage();
  await prepareReference(mvc);
  const email = `parity-${Date.now()}@example.com`;
  const nationalCode = String(Date.now()).slice(-10);
  await mvc.goto(`${reference}/Account/Register`);
  await mvc.locator('#FirstName').fill('Parity');
  await mvc.locator('#LastName').fill('Patient');
  await mvc.locator('#Email').fill(email);
  await mvc.locator('#Password').fill('Demo123!');
  await mvc.locator('#ConfirmPassword').fill('Demo123!');
  await mvc.locator('#PhoneNumber').fill('5551234567');
  await mvc.locator('#NationalCode').fill(nationalCode);
  await mvc.locator('#DateOfBirth').fill('1990-01-01');
  await mvc.locator('#Gender').selectOption('1');
  await mvc.getByRole('button', { name: 'Create Account' }).click();
  await expect(mvc).not.toHaveURL(/Account\/Register/i);
  await expect(mvc.locator('form[action*="Logout"] button')).toBeVisible();
  await page.goto('/register');
  await page.getByLabel('First name').fill('Parity');
  await page.getByLabel('Last name').fill('Patient');
  await page.getByLabel('Email').fill(email);
  await page.getByLabel('Password', { exact: true }).fill('Demo123!');
  await page.getByLabel('Confirm password').fill('Demo123!');
  await page.getByLabel('Phone number').fill('5551234567');
  await page.getByLabel('National code').fill(nationalCode);
  await page.getByLabel('Birth date').fill('1990-01-01');
  await page.getByLabel('Gender').selectOption('1');
  await page.getByRole('button', { name: 'Register', exact: true }).click();
  await expect(page.getByRole('link', { name: 'Parity Patient' })).toBeVisible();
  await mvc.goto(`${reference}/Patient/Dashboard`);
  await page.goto('/patient');
  await expect(mvc.getByRole('heading', { name: 'My Reserved Appointments' })).toBeVisible();
  await expect(page.getByRole('heading', { name: 'My Reserved Appointments' })).toBeVisible();
  await mvc.locator('form[action*="Logout"] button').click();
  await expect(mvc.getByRole('link', { name: 'Log in' }).first()).toBeVisible();
  await page.getByRole('button', { name: 'Log out' }).click();
  await expect(page.getByRole('link', { name: 'Log in' })).toBeVisible();
  await context.close();
});

test('registration cannot sign in as an existing MVC user', async ({ browser }) => {
  const context = await browser.newContext();
  const mvc = await context.newPage();
  await prepareReference(mvc);
  await mvc.goto(`${reference}/Account/Register`);
  await mvc.locator('#FirstName').fill('Existing');
  await mvc.locator('#LastName').fill('User');
  await mvc.locator('#Email').fill('superadmin@smarthealthcare.com');
  await mvc.locator('#Password').fill('Demo123!');
  await mvc.locator('#ConfirmPassword').fill('Demo123!');
  await mvc.locator('#PhoneNumber').fill('5551234567');
  await mvc.locator('#NationalCode').fill('9988776655');
  await mvc.locator('#DateOfBirth').fill('1990-01-01');
  await mvc.locator('#Gender').selectOption('1');
  await mvc.getByRole('button', { name: 'Create Account' }).click();
  await expect(mvc).toHaveURL(/Account\/Register/i);
  await expect(mvc.locator('form[action*="Logout"]')).toHaveCount(0);
  await expect(mvc.locator('[data-valmsg-for="Email"]')).not.toBeEmpty();
  await context.close();
});

test('doctor directory filters and patient authorization agree', async ({ page, browser }) => {
  const context = await browser.newContext();
  const mvc = await context.newPage();
  await prepareReference(mvc);
  await mvc.goto(`${reference}/Doctor`);
  await mvc.locator('input[name="searchTerm"]').fill('MED-10000');
  await mvc.getByRole('button', { name: 'Filter' }).click();
  await expect(mvc.getByText('MED-10000')).toBeVisible();
  await page.goto('/doctors');
  await page.getByLabel('Search doctors').fill('MED-1001');
  await expect(page.getByText(/MED-1001/)).toBeVisible();
  await mvc.locator('input[name="searchTerm"]').fill('NO-SUCH-LICENSE');
  await mvc.getByRole('button', { name: 'Filter' }).click();
  await expect(mvc.getByText('No doctors found', { exact: true })).toBeVisible();
  await page.getByLabel('Search doctors').fill('NO-SUCH-LICENSE');
  await expect(page.getByText('No doctors found.')).toBeVisible();
  await mvc.goto(`${reference}/Account/Login`);
  await mvc.getByLabel('Email').fill('patient.kian.radmanesh1@gmail.com');
  await mvc.getByLabel('Password', { exact: true }).fill('Patient123!');
  await mvc.getByRole('button', { name: 'Sign In' }).click();
  await expect(mvc).not.toHaveURL(/Account\/Login/i);
  await page.goto('/login');
  await page.getByLabel('Email').fill('patient@demo.local');
  await page.getByLabel('Password', { exact: true }).fill('Demo123!');
  await page.getByRole('button', { name: 'Log in' }).click();
  await mvc.goto(`${reference}/Staff/Users`);
  await expect(mvc).toHaveURL(/AccessDenied/i);
  await page.goto('/staff');
  await expect(page.getByRole('alert')).toContainText('do not have access');
  await context.close();
});
