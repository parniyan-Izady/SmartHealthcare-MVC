import { expect, test, type Page } from '@playwright/test';

async function login(page: Page, role: string) {
  await page.goto('/login');
  await page.getByLabel('Email').fill(`${role}@demo.local`);
  await page.getByLabel('Password', { exact: true }).fill('Demo123!');
  await page.getByRole('button', { name: 'Log in' }).click();
  await expect(page.getByRole('button', { name: 'Log out' })).toBeVisible();
}

test('public pages, authentication and registration', async ({ page }) => {
  await page.goto('/'); await expect(page.getByRole('heading', { name: 'Compassionate Care, Advanced Medicine.' })).toBeVisible();
  await page.goto('/doctors'); await expect(page.getByText('Sara Morgan')).toBeVisible();
  await page.goto('/privacy'); await expect(page.getByRole('heading', { name: /privacy/i })).toBeVisible();
  await page.goto('/register'); await page.getByLabel('First name').fill('New'); await page.getByLabel('Last name').fill('Patient'); await page.getByLabel('Email').fill('new@demo.local'); await page.getByLabel('Password', { exact: true }).fill('Demo123!'); await page.getByLabel('Confirm password').fill('Demo123!'); await page.getByLabel('Phone number').fill('5551234567'); await page.getByLabel('National code').fill('1234567891'); await page.getByLabel('Birth date').fill('1990-01-01'); await page.getByLabel('Gender').selectOption('1'); await page.getByRole('button', { name: 'Register', exact: true }).click();
  await expect(page.getByRole('link', { name: 'New Patient' })).toBeVisible();
  await page.getByRole('button', { name: 'Log out' }).click(); await expect(page.getByRole('link', { name: 'Log in' })).toBeVisible();
});

test('patient profile, booking and cancellation persist after reload', async ({ page }) => {
  await login(page, 'patient'); await page.goto('/profile'); await page.getByLabel('Phone number').fill('5551234567'); await page.getByRole('button', { name: 'Save profile' }).click(); await expect(page.getByText('Profile saved.')).toBeVisible(); await page.reload(); await expect(page.getByLabel('Phone number')).toHaveValue('5551234567');
  await page.goto('/doctors/doctor-1'); await page.getByRole('link', { name: 'Book appointment' }).click(); await expect(page.getByRole('combobox').first()).toHaveValue('doctor-1');
  const tomorrow = new Date(); tomorrow.setDate(tomorrow.getDate() + 3); const date = `${tomorrow.getFullYear()}-${String(tomorrow.getMonth() + 1).padStart(2, '0')}-${String(tomorrow.getDate()).padStart(2, '0')}`;
  await page.getByLabel('Date', { exact: true }).fill(date); await expect(page.locator('select').last().locator('option')).not.toHaveCount(1); const value = await page.locator('select').last().locator('option').nth(1).getAttribute('value'); await page.getByLabel('Available time').selectOption(value!); await page.getByLabel('Reason for visit').fill('Regression visit'); await page.getByRole('button', { name: 'Book appointment' }).click(); await expect(page).toHaveURL(/\/appointments$/);
  await page.getByRole('row').filter({ hasText: 'Scheduled' }).last().getByRole('link', { name: 'View' }).click(); await expect(page.getByText('Regression visit')).toBeVisible(); await page.getByLabel('Cancellation reason').fill('Changed plans'); await page.getByRole('button', { name: 'Cancel appointment' }).click(); await expect(page.getByText('Cancelled', { exact: true })).toBeVisible(); await page.reload(); await expect(page.getByText('Changed plans')).toBeVisible();
});

test('admin manages doctor schedule and profile', async ({ page }) => {
  await login(page, 'admin'); await page.goto('/doctors/doctor-1'); await page.getByRole('link', { name: 'Manage schedule' }).click(); await expect(page.getByRole('heading', { name: 'Weekly Schedule' })).toBeVisible();
  await page.getByLabel('Day of week').selectOption('1'); await page.getByLabel('Start time').fill('08:00'); await page.getByLabel('End time').fill('12:00'); await page.getByLabel('Slot duration (min)').fill('20'); await page.getByRole('button', { name: 'Save day' }).click(); await expect(page.getByText('08:00 – 12:00 · 20 min')).toBeVisible();
  page.once('dialog', dialog => dialog.accept()); await page.locator('.list-item').filter({ hasText: 'Monday' }).getByRole('button', { name: 'Remove' }).click(); await expect(page.locator('.list-item').filter({ hasText: 'Monday' })).toHaveCount(0);
  await page.goto('/doctors/doctor-1/edit'); await page.getByLabel('Specialty').fill('Neurology'); await page.getByRole('button', { name: 'Save' }).click(); await expect(page.getByText('Neurology')).toBeVisible();
});

test('staff creation, status, password, edit and deletion', async ({ page }) => {
  await login(page, 'admin'); await page.goto('/staff/new'); await page.getByLabel('Email').fill('newstaff@demo.local'); await page.getByLabel('Phone number').fill('5551234567'); await page.getByLabel('Temporary password').fill('Demo123!'); await page.getByLabel('Confirm password').fill('Demo123!'); await page.getByRole('button', { name: 'Save' }).click();
  const row = page.getByRole('row').filter({ hasText: 'newstaff@demo.local' }); await expect(row).toBeVisible(); await row.getByRole('button', { name: 'Deactivate' }).click(); await expect(row.getByText('Inactive')).toBeVisible(); await row.getByRole('button', { name: 'Activate' }).click(); await row.getByRole('link', { name: 'Edit' }).click(); await page.getByLabel('Phone number').fill('5557654321'); await page.getByRole('button', { name: 'Save' }).click(); await expect(row.getByText('5557654321')).toBeVisible(); await row.getByRole('link', { name: 'Reset password' }).click(); await page.getByLabel('New password').fill('Changed123!'); await page.getByLabel('Confirm password').fill('Changed123!'); await page.getByRole('button', { name: 'Reset password' }).click(); await expect(row).toBeVisible(); page.once('dialog', dialog => dialog.accept()); await row.getByRole('button', { name: 'Delete' }).click(); await expect(row).toHaveCount(0);
});

test('receptionist registers a patient and completes an appointment', async ({ page }) => {
  await login(page, 'receptionist'); await page.goto('/patients/new'); await page.getByLabel('First name').fill('Jordan'); await page.getByLabel('Last name').fill('Example'); await page.getByLabel('Email').fill('jordan@demo.local'); await page.getByLabel('Password', { exact: true }).fill('Demo123!'); await page.getByLabel('Confirm password').fill('Demo123!'); await page.getByLabel('National code').fill('1234567891'); await page.getByLabel('Birth date').fill('1990-01-01'); await page.getByLabel('Gender').selectOption('1'); await page.getByRole('button', { name: 'Register patient' }).click(); await expect(page.getByText('Jordan Example')).toBeVisible();
  await page.goto('/appointments/appointment-1'); await page.getByRole('button', { name: 'Mark completed' }).click(); await expect(page.getByText('Completed', { exact: true })).toBeVisible();
});

test('role restrictions and doctor no-show action', async ({ page }) => {
  await login(page, 'doctor'); await page.goto('/staff'); await expect(page.getByText(/access/i).first()).toBeVisible(); await page.goto('/appointments/appointment-1'); await page.getByRole('button', { name: 'Mark no-show' }).click(); await expect(page.getByText('NoShow', { exact: true })).toBeVisible(); await page.goto('/doctors/doctor-1/schedule'); await expect(page.getByRole('heading', { name: 'Weekly Schedule' })).toBeVisible();
});

test('admin creates, searches and deletes a doctor', async ({ page }) => {
  await login(page, 'admin'); await page.goto('/doctors/new'); await page.getByLabel('First name').fill('Morgan'); await page.getByLabel('Last name').fill('Example'); await page.getByLabel('Email').fill('newdoctor@demo.local'); await page.getByLabel('Password').fill('Demo123!'); await page.getByLabel('Phone number').fill('5551234567'); await page.getByLabel('Medical license number').fill('MED-2002'); await page.getByLabel('Specialty').fill('Dermatology'); await page.getByLabel('Consultation fee').fill('150'); await page.getByLabel('Office address').fill('Room 202'); await page.getByRole('button', { name: 'Save' }).click(); await page.getByLabel('Search doctors').fill('MED-2002'); await expect(page.getByText('Morgan Example')).toBeVisible(); await page.getByRole('link', { name: /View profile/ }).click(); page.once('dialog', dialog => dialog.accept()); await page.getByRole('button', { name: 'Delete' }).click(); await expect(page).toHaveURL(/\/doctors$/); await page.getByLabel('Search doctors').fill('MED-2002'); await expect(page.getByText('No doctors found.')).toBeVisible();
});

test('portals, patient quick booking, and authentication errors', async ({ page }) => {
  await page.goto('/login'); await page.getByLabel('Email').fill('patient@demo.local'); await page.getByLabel('Password', { exact: true }).fill('wrong'); await page.getByRole('button', { name: 'Log in' }).click(); await expect(page.getByRole('alert')).toContainText('Invalid email or password');
  await page.getByLabel('Password', { exact: true }).fill('Demo123!'); await page.getByRole('button', { name: 'Log in' }).click(); await page.getByRole('link', { name: 'Patient portal' }).click(); await expect(page.getByRole('heading', { name: 'My Reserved Appointments' })).toBeVisible(); await expect(page.getByRole('link', { name: 'View Details' })).toBeVisible(); await page.getByRole('button', { name: 'Log out' }).click();
  await login(page, 'receptionist'); await page.getByRole('link', { name: 'Clinical dashboard' }).click(); await expect(page.getByRole('heading', { name: 'Clinical Operations Overview' })).toBeVisible(); await page.goto('/patients'); await page.getByRole('row').filter({ hasText: 'Taylor Patient' }).getByRole('link', { name: 'Book visit' }).click(); await expect(page.getByLabel('Patient ID')).toHaveValue('patient');
});

test('protected routes return to the requested page after login', async ({ page }) => {
  await page.goto('/appointments'); await page.locator('main').getByRole('link', { name: 'log in' }).click(); await page.getByLabel('Email').fill('patient@demo.local'); await page.getByLabel('Password', { exact: true }).fill('Demo123!'); await page.getByRole('button', { name: 'Log in' }).click(); await expect(page).toHaveURL(/\/appointments$/); await expect(page.getByRole('heading', { name: 'Appointments' })).toBeVisible();
  await page.goto('/does-not-exist'); await expect(page.getByRole('heading', { name: 'Page not found' })).toBeVisible();
});
