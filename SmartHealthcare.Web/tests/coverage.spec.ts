import { expect, test, type Page } from '@playwright/test';

async function login(page: Page, role: string) {
  await page.goto('/login');
  await page.getByLabel('Email').fill(`${role}@demo.local`);
  await page.getByLabel('Password', { exact: true }).fill('Demo123!');
  await page.getByRole('button', { name: 'Log in' }).click();
  await expect(page.getByRole('button', { name: 'Log out' })).toBeVisible();
}

const routes = [
  { path: '/profile', heading: 'My profile', roles: ['patient', 'doctor', 'receptionist', 'admin'] },
  { path: '/patient', heading: /Welcome,/, roles: ['patient'] },
  { path: '/staff/dashboard', heading: 'Clinical Operations Overview', roles: ['receptionist', 'admin'] },
  { path: '/patients', heading: 'Patient Reports', roles: ['doctor', 'receptionist', 'admin'] },
  { path: '/patients/new', heading: 'Register patient', roles: ['receptionist', 'admin'] },
  { path: '/staff', heading: 'Staff', roles: ['admin'] },
  { path: '/staff/new', heading: 'Add staff member', roles: ['admin'] },
  { path: '/doctors/new', heading: 'Register doctor', roles: ['admin'] },
  { path: '/doctors/doctor-1/edit', heading: 'Edit doctor', roles: ['doctor', 'admin'] },
  { path: '/doctors/doctor-1/schedule', heading: 'Weekly Schedule', roles: ['doctor', 'admin'] },
  { path: '/appointments', heading: 'Appointments', roles: ['patient', 'doctor', 'receptionist', 'admin'] },
  { path: '/appointments/book', heading: 'Book an appointment', roles: ['patient', 'receptionist', 'admin'] },
  { path: '/appointments/appointment-1', heading: 'Appointment details', roles: ['patient', 'doctor', 'receptionist', 'admin'] },
];

for (const role of ['patient', 'doctor', 'receptionist', 'admin']) {
  test(`${role} route authorization matrix`, async ({ page }) => {
    await login(page, role);
    for (const route of routes) {
      await page.goto(route.path);
      if (route.roles.includes(role)) await expect(page.getByRole('heading', { name: route.heading })).toBeVisible();
      else await expect(page.getByRole('alert')).toContainText('do not have access');
    }
  });
}

test('anonymous protected pages request login; information pages render', async ({ page }) => {
  for (const route of routes) { await page.goto(route.path); await expect(page.locator('main').getByText('Please', { exact: false })).toBeVisible(); await expect(page.locator('main').getByRole('link', { name: 'log in' })).toBeVisible(); }
  for (const [path, heading] of [['/access-denied', 'Access denied'], ['/locked', 'Account temporarily locked'], ['/privacy', 'Privacy & Clinical Data Protection']]) { await page.goto(path); await expect(page.getByRole('heading', { name: heading })).toBeVisible(); }
});

test('form validation and duplicate registration preserve state', async ({ page }) => {
  await page.goto('/register'); await page.getByLabel('First name').fill('New'); await page.getByLabel('Last name').fill('Patient'); await page.getByLabel('Email').fill('patient@demo.local'); await page.getByLabel('Password', { exact: true }).fill('Demo123!'); await page.getByLabel('Confirm password').fill('Different1!'); await page.getByLabel('Phone number').fill('5551234567'); await page.getByLabel('National code').fill('1234567891'); await page.getByLabel('Birth date').fill('1990-01-01'); await page.getByLabel('Gender').selectOption('1'); await page.getByRole('button', { name: 'Register', exact: true }).click(); await expect(page.getByRole('alert')).toContainText('Passwords do not match');
  await page.getByLabel('Confirm password').fill('Demo123!'); await page.getByRole('button', { name: 'Register', exact: true }).click(); await expect(page.getByRole('alert')).toContainText('Email already exists'); await expect(page.getByLabel('First name')).toHaveValue('New');
  await login(page, 'admin'); await page.goto('/staff/new'); await page.getByLabel('Email').fill('new@demo.local'); await page.getByLabel('Phone number').fill('5551234567'); await page.getByLabel('Temporary password').fill('Demo123!'); await page.getByLabel('Confirm password').fill('Different1!'); await page.getByRole('button', { name: 'Save' }).click(); await expect(page.getByRole('alert')).toContainText('Passwords do not match');
});

test('doctor profile changes persist and update the public directory', async ({ page }) => {
  await login(page, 'doctor'); await page.goto('/profile'); await page.getByLabel('Specialty').fill('Endocrinology'); await page.getByLabel('Consultation fee').fill('225'); await page.getByLabel('Office address').fill('Office 300'); await page.getByRole('button', { name: 'Save profile' }).click(); await expect(page.getByRole('status')).toContainText('Profile saved'); await page.reload(); await expect(page.getByLabel('Specialty')).toHaveValue('Endocrinology'); await page.goto('/doctors/doctor-1'); await expect(page.getByText('Endocrinology')).toBeVisible(); await expect(page.getByText('Office 300')).toBeVisible();
});

test('invalid schedules are rejected and deleting a day removes its slots', async ({ page }) => {
  await login(page, 'admin'); await page.goto('/doctors/doctor-1/schedule'); await page.getByLabel('Start time').fill('17:00'); await page.getByLabel('End time').fill('09:00'); await page.getByRole('button', { name: 'Save day' }).click(); await expect(page.getByRole('alert')).toContainText('valid working hours');
  const date = new Date(); date.setUTCDate(date.getUTCDate() + 5); const weekday = date.getUTCDay(); const day = ['Sunday', 'Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday'][weekday]; page.once('dialog', dialog => dialog.accept()); await page.locator('.list-item').filter({ hasText: day }).getByRole('button', { name: 'Remove' }).click(); await expect(page.locator('.list-item').filter({ hasText: day })).toHaveCount(0); await page.goto('/appointments/book?doctorId=doctor-1&patientId=patient'); await page.getByLabel('Date', { exact: true }).fill(date.toISOString().slice(0, 10)); await expect(page.getByText('No available times for this date.')).toBeVisible();
});

test('booking conflict is rejected and cancellation releases the slot', async ({ browser }) => {
  const context = await browser.newContext({ timezoneId: 'America/New_York' }); const page = await context.newPage(); await login(page, 'patient');
  const date = new Date(); date.setUTCDate(date.getUTCDate() + 4); await page.goto('/appointments/book?doctorId=doctor-1'); await page.getByLabel('Date', { exact: true }).fill(date.toISOString().slice(0, 10)); await expect(page.getByLabel('Available time').locator('option')).not.toHaveCount(1);
  const selected = await page.getByLabel('Available time').locator('option').nth(1).getAttribute('value'); await expect(page.getByLabel('Available time').locator('option').nth(1)).toContainText('UTC'); await page.getByLabel('Available time').selectOption(selected!); await page.getByLabel('Reason for visit').fill('Conflict test'); await page.getByRole('button', { name: 'Book appointment' }).click(); await expect(page).toHaveURL(/\/appointments$/);
  await page.goto(`/appointments/book?doctorId=doctor-1`); await page.getByLabel('Date', { exact: true }).fill(date.toISOString().slice(0, 10)); await expect(page.getByLabel('Available time').locator('option')).not.toHaveCount(1); await expect(page.getByLabel('Available time').locator(`option[value="${selected}"]`)).toHaveCount(0);
  await page.goto('/appointments'); await page.getByRole('row').filter({ hasText: 'Scheduled' }).last().getByRole('link', { name: 'View' }).click(); await page.getByLabel('Cancellation reason').fill('Rescheduling'); await page.getByRole('button', { name: 'Cancel appointment' }).click(); await expect(page.getByText('Cancelled', { exact: true })).toBeVisible(); await page.goto('/appointments/book?doctorId=doctor-1'); await page.getByLabel('Date', { exact: true }).fill(date.toISOString().slice(0, 10)); await expect(page.getByLabel('Available time').locator(`option[value="${selected}"]`)).toHaveCount(1); await context.close();
});

test('search finds doctors beyond the first hundred and preserves selected doctor', async ({ page }) => {
  await login(page, 'patient'); await page.evaluate(() => { const key = 'smarthealthcare.mock.v1'; const state = JSON.parse(localStorage.getItem(key)!); for (let index = 0; index < 110; index++) state.doctors.push({ ...state.doctors[0], id: `extra-${index}`, fullName: `Extra Doctor ${index}`, medicalLicenseNumber: `EXTRA-${index}` }); localStorage.setItem(key, JSON.stringify(state)); });
  await page.goto('/appointments/book?doctorId=extra-109'); const doctorSelect = page.getByRole('combobox').first(); await expect(doctorSelect).toHaveValue('extra-109'); await expect(page.getByText(/Showing the first 100 matches/)).toBeVisible(); await page.getByLabel('Search doctors').fill('EXTRA-109'); await expect(doctorSelect.locator('option')).toHaveCount(2); await expect(doctorSelect).toHaveValue('extra-109'); await expect(doctorSelect.locator('option').last()).toContainText('Extra Doctor 109');
});

test('patient reports filter by phone and paginate', async ({ page }) => {
  await login(page, 'receptionist'); await page.evaluate(() => { const key = 'smarthealthcare.mock.v1'; const state = JSON.parse(localStorage.getItem(key)!); const original = state.users.find((user: { id: string }) => user.id === 'patient'); for (let index = 0; index < 12; index++) state.users.push({ ...original, id: `extra-patient-${index}`, firstName: `Patient${index}`, email: `patient${index}@demo.local`, phoneNumber: `999000${index}` }); localStorage.setItem(key, JSON.stringify(state)); });
  await page.goto('/patients'); await expect(page.getByText('Page 1 of 2 (13 total)')).toBeVisible(); await page.getByRole('button', { name: 'Next' }).click(); await expect(page.getByText('Page 2 of 2 (13 total)')).toBeVisible(); await page.getByLabel('Search patients').fill('99900011'); await expect(page.getByText('Patient11 Patient')).toBeVisible(); await expect(page.getByText('Page 1 of 1 (1 total)')).toBeVisible();
});

test('failed sign-in attempts reach the lockout page', async ({ page }) => {
  await page.goto('/login'); await page.getByLabel('Email').fill('patient@demo.local'); await page.getByLabel('Password', { exact: true }).fill('wrong');
  for (let attempt = 0; attempt < 4; attempt++) { await page.getByRole('button', { name: 'Log in' }).click(); await expect(page.getByRole('alert')).toContainText('Invalid email or password'); }
  await page.getByRole('button', { name: 'Log in' }).click(); await expect(page).toHaveURL(/\/locked$/); await expect(page.getByRole('heading', { name: 'Account temporarily locked' })).toBeVisible();
});

test('staff reset password changes login credentials and inactive accounts cannot sign in', async ({ page }) => {
  await login(page, 'admin'); await page.goto('/staff'); const row = page.getByRole('row').filter({ hasText: 'receptionist@demo.local' }); await row.getByRole('link', { name: 'Reset password' }).click(); await page.getByLabel('New password').fill('Changed123!'); await page.getByLabel('Confirm password').fill('Changed123!'); await page.getByRole('button', { name: 'Reset password' }).click(); await expect(row).toBeVisible(); await row.getByRole('button', { name: 'Deactivate' }).click(); await expect(row.getByText('Inactive')).toBeVisible(); await page.getByRole('button', { name: 'Log out' }).click();
  await page.goto('/login'); await page.getByLabel('Email').fill('receptionist@demo.local'); await page.getByLabel('Password', { exact: true }).fill('Changed123!'); await page.getByRole('button', { name: 'Log in' }).click(); await expect(page.getByRole('alert')).toContainText('Invalid email or password');
  await login(page, 'admin'); await page.goto('/staff'); await row.getByRole('button', { name: 'Activate' }).click(); await expect(row.getByText('Active', { exact: true })).toBeVisible(); await page.getByRole('button', { name: 'Log out' }).click(); await page.goto('/login'); await page.getByLabel('Email').fill('receptionist@demo.local'); await page.getByLabel('Password', { exact: true }).fill('Changed123!'); await page.getByRole('button', { name: 'Log in' }).click(); await expect(page.getByRole('button', { name: 'Log out' })).toBeVisible();
});

test('doctor cannot edit or manage another doctor', async ({ page }) => {
  await login(page, 'doctor'); await page.evaluate(() => { const key = 'smarthealthcare.mock.v1'; const state = JSON.parse(localStorage.getItem(key)!); state.doctors.push({ ...state.doctors[0], id: 'another-doctor', userId: 'another-user', fullName: 'Another Doctor' }); localStorage.setItem(key, JSON.stringify(state)); });
  await page.goto('/doctors/another-doctor/edit'); await expect(page.getByRole('alert')).toContainText('do not have access'); await page.goto('/doctors/another-doctor/schedule'); await expect(page.getByRole('alert')).toContainText('Access denied');
});

test('duplicate doctor license is rejected', async ({ page }) => {
  await login(page, 'admin'); await page.goto('/doctors/new'); await page.getByLabel('First name').fill('Morgan'); await page.getByLabel('Last name').fill('Example'); await page.getByLabel('Email').fill('different@demo.local'); await page.getByLabel('Password').fill('Demo123!'); await page.getByLabel('Phone number').fill('5551234567'); await page.getByLabel('Medical license number').fill('MED-1001'); await page.getByLabel('Specialty').fill('Dermatology'); await page.getByLabel('Consultation fee').fill('150'); await page.getByLabel('Office address').fill('Room 202'); await page.getByRole('button', { name: 'Save' }).click(); await expect(page.getByRole('alert')).toContainText('Medical license number already exists');
});

test('appointment filters and pagination show matching records', async ({ page }) => {
  await login(page, 'patient'); await page.evaluate(() => { const key = 'smarthealthcare.mock.v1'; const state = JSON.parse(localStorage.getItem(key)!); const original = state.appointments[0]; for (let index = 0; index < 11; index++) state.appointments.push({ ...original, id: `extra-${index}`, status: 'Completed', reasonForVisit: `Visit ${index}` }); localStorage.setItem(key, JSON.stringify(state)); });
  await page.goto('/appointments'); await expect(page.getByText('Page 1 of 2 (12 total)')).toBeVisible(); await page.getByRole('button', { name: 'Next' }).click(); await expect(page.getByText('Page 2 of 2 (12 total)')).toBeVisible(); await page.getByLabel('Status').selectOption('Scheduled'); await expect(page.getByText('Page 1 of 1 (1 total)')).toBeVisible(); await page.getByLabel('From date (UTC)').fill('2099-01-01'); await expect(page.getByText('No results found.')).toBeVisible();
});

test('stale slot selection cannot create a conflicting booking', async ({ context, page }) => {
  await login(page, 'patient'); const date = new Date(); date.setUTCDate(date.getUTCDate() + 6); const dateString = date.toISOString().slice(0, 10); const second = await context.newPage();
  for (const tab of [page, second]) { await tab.goto('/appointments/book?doctorId=doctor-1'); await tab.getByLabel('Date', { exact: true }).fill(dateString); await expect(tab.getByLabel('Available time').locator('option')).not.toHaveCount(1); }
  const slot = await page.getByLabel('Available time').locator('option').nth(1).getAttribute('value'); await page.getByLabel('Available time').selectOption(slot!); await second.getByLabel('Available time').selectOption(slot!); await page.getByRole('button', { name: 'Book appointment' }).click(); await expect(page).toHaveURL(/\/appointments$/); await second.getByRole('button', { name: 'Book appointment' }).click(); await expect(second.getByRole('alert')).toContainText('time slot is unavailable');
});

test('receptionist books a visit from the patient report', async ({ page }) => {
  await login(page, 'receptionist'); await page.goto('/patients'); await page.getByRole('row').filter({ hasText: 'Taylor Patient' }).getByRole('link', { name: 'Book visit' }).click(); await expect(page.getByLabel('Patient ID')).toHaveValue('patient'); await page.getByRole('combobox').first().selectOption('doctor-1'); const date = new Date(); date.setUTCDate(date.getUTCDate() + 7); await page.getByLabel('Date', { exact: true }).fill(date.toISOString().slice(0, 10)); await expect(page.getByLabel('Available time').locator('option')).not.toHaveCount(1); const slot = await page.getByLabel('Available time').locator('option').nth(1).getAttribute('value'); await page.getByLabel('Available time').selectOption(slot!); await page.getByLabel('Reason for visit').fill('Receptionist booking'); await page.getByRole('button', { name: 'Book appointment' }).click(); await expect(page).toHaveURL(/\/appointments$/); await page.getByRole('row').filter({ hasText: 'Scheduled' }).last().getByRole('link', { name: 'View' }).click(); await expect(page.getByText('Receptionist booking')).toBeVisible();
});

test('admin can manage receptionists but cannot grant admin role', async ({ page }) => {
  await login(page, 'admin'); await page.goto('/staff/new'); await page.getByLabel('Email').fill('admin2@demo.local'); await page.getByLabel('Phone number').fill('5551112222'); await page.getByLabel('Temporary password').fill('Demo123!'); await page.getByLabel('Confirm password').fill('Demo123!'); await page.getByLabel('Role').selectOption('Admin'); await page.getByRole('button', { name: 'Save' }).click(); await expect(page.getByRole('row').filter({ hasText: 'admin2@demo.local' })).toBeVisible(); await page.getByRole('button', { name: 'Log out' }).click(); await page.goto('/login'); await page.getByLabel('Email').fill('admin2@demo.local'); await page.getByLabel('Password', { exact: true }).fill('Demo123!'); await page.getByRole('button', { name: 'Log in' }).click(); await expect(page.getByRole('button', { name: 'Log out' })).toBeVisible(); await page.goto('/staff/new'); await expect(page.getByLabel('Role').locator('option[value="Admin"]')).toHaveCount(0); await expect(page.getByLabel('Role')).toHaveValue('Receptionist');
});
