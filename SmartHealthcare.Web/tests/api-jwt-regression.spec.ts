import { expect, test, type APIRequestContext, type Page } from '@playwright/test';

const apiEnabled = process.env.API_REGRESSION === 'true';

async function apiLogin(request: APIRequestContext, email: string, password: string) {
  const response = await request.post('/api/auth/login', {
    data: { email, password, rememberMe: false },
  });
  expect(response.ok(), `Login failed for ${email}: ${response.status()}`).toBeTruthy();
  const body = await response.json();
  expect(body.token).toBeTruthy();
  return body as { userId: string; fullName: string; email: string; role: string; token: string };
}

async function uiLogin(page: Page, email: string, password: string) {
  await page.goto('/login');
  await page.getByLabel('Email').fill(email);
  await page.getByLabel('Password', { exact: true }).fill(password);
  await page.getByRole('button', { name: 'Log in' }).click();
  await expect(page.getByRole('button', { name: 'Log out' })).toBeVisible();
}

function futureDateIso(daysAhead: number): string {
  const d = new Date();
  d.setUTCDate(d.getUTCDate() + daysAhead);
  return d.toISOString().slice(0, 10);
}

test.describe('Real API + JWT comprehensive regression', () => {
  test.skip(!apiEnabled, 'Set API_REGRESSION=true with backend running on 127.0.0.1:5000');

  test('1. public pages, search/filter/pagination, and anonymous 401 checks', async ({ page, request }) => {
    await page.goto('/');
    await expect(page.getByRole('heading', { name: 'Compassionate Care, Advanced Medicine.' })).toBeVisible();
    await expect(page.getByText('Certified Medical Specialists')).toBeVisible();

    await page.goto('/doctors');
    await expect(page.getByRole('heading', { name: /doctors/i })).toBeVisible();
    await expect(page.getByText(/Page 1 of/)).toBeVisible();

    await page.getByLabel('Specialty').fill('Cardiology');
    await expect(page.getByText('Cardiology').first()).toBeVisible();
    await page.getByLabel('Specialty').fill('');

    await page.goto('/privacy');
    await expect(page.getByRole('heading', { name: /privacy/i })).toBeVisible();

    for (const path of ['/api/auth/me', '/api/profile', '/api/appointments', '/api/staff', '/api/patients/reports']) {
      const response = await request.get(path);
      expect(response.status(), `Expected 401 for ${path}`).toBe(401);
    }

    await page.goto('/appointments');
    await expect(page.locator('main').getByRole('link', { name: /log in/i })).toBeVisible();

    await page.goto('/does-not-exist');
    await expect(page.getByRole('heading', { name: 'Page not found' })).toBeVisible();
  });

  test('2. superadmin auth, JWT persistence, invalid password, and logout cleanup', async ({ page }) => {
    await page.goto('/login');
    await page.getByLabel('Email').fill('superadmin@smarthealthcare.com');
    await page.getByLabel('Password', { exact: true }).fill('WrongPass123!');
    await page.getByRole('button', { name: 'Log in' }).click();
    await expect(page.getByRole('alert')).toContainText(/invalid email or password/i);

    await page.getByLabel('Password', { exact: true }).fill('SuperAdmin123!');
    await page.getByRole('button', { name: 'Log in' }).click();
    await expect(page.getByRole('button', { name: 'Log out' })).toBeVisible();

    const token = await page.evaluate(() => localStorage.getItem('smarthealthcare.jwt'));
    expect(token).toBeTruthy();
    expect(token!.split('.')).toHaveLength(3);

    await page.reload();
    await expect(page.getByRole('button', { name: 'Log out' })).toBeVisible();

    await page.goto('/staff/dashboard');
    await expect(page.getByRole('heading', { name: /clinical operations overview/i })).toBeVisible();

    await page.getByRole('button', { name: 'Log out' }).click();
    await expect(page.getByRole('link', { name: 'Log in' })).toBeVisible();
    expect(await page.evaluate(() => localStorage.getItem('smarthealthcare.jwt'))).toBeNull();
  });

  test('3. doctor CRUD, duplicate license conflict, schedule save/validation/remove, and delete', async ({ page, request }) => {
    const suffix = Date.now().toString().slice(-6);
    const doctorEmail = `doc.${suffix}@example.com`;
    const license = `LIC-${suffix}`;

    const admin = await apiLogin(request, 'superadmin@smarthealthcare.com', 'SuperAdmin123!');
    const adminHeaders = { Authorization: `Bearer ${admin.token}` };

    await uiLogin(page, 'superadmin@smarthealthcare.com', 'SuperAdmin123!');

    // Create doctor via UI
    await page.goto('/doctors/new');
    await page.getByLabel('First name').fill('E2E');
    await page.getByLabel('Last name').fill(`Doctor${suffix}`);
    await page.getByLabel('Email').fill(doctorEmail);
    await page.getByLabel('Password', { exact: true }).fill('Doctor123!');
    await page.getByLabel('Phone number').fill('5552003001');
    await page.getByLabel('Medical license number').fill(license);
    await page.getByLabel('Specialty').fill('Neurology');
    await page.getByLabel('Consultation fee').fill('250');
    await page.getByLabel('Office address').fill('Clinic Wing B, Room 12');
    await page.getByRole('button', { name: 'Save' }).click();

    await expect(page).toHaveURL(/\/doctors$/);
    await page.getByLabel('Search doctors').fill(license);
    await expect(page.getByText(`Doctor${suffix}`)).toBeVisible();

    // Duplicate license conflict via API
    const dupResponse = await request.post('/api/doctors', {
      headers: adminHeaders,
      data: {
        firstName: 'Dup',
        lastName: 'Doctor',
        email: `dup.${suffix}@example.com`,
        password: 'Doctor123!',
        phoneNumber: '5552003002',
        medicalLicenseNumber: license,
        medicalSpecialty: 'Neurology',
        consultationFee: 200,
        officeAddress: 'Room 99',
      },
    });
    expect([400, 409]).toContain(dupResponse.status());

    // Open doctor details & edit
    await page.getByRole('link', { name: /View profile/ }).first().click();
    const doctorId = page.url().split('/').pop()!;
    await page.getByRole('link', { name: 'Edit' }).click();
    await page.getByLabel('Specialty').fill('Internal Medicine');
    await page.getByRole('button', { name: 'Save' }).click();
    await expect(page).toHaveURL(/\/doctors$/);
    await page.goto(`/doctors/${doctorId}`);
    await expect(page.getByText('Internal Medicine')).toBeVisible();

    // Schedule invalid hours check via API
    const badSchedule = await request.put(`/api/doctors/${doctorId}/schedule`, {
      headers: adminHeaders,
      data: { dayOfWeek: 1, startTime: '17:00', endTime: '09:00', slotDurationMinutes: 30 },
    });
    expect(badSchedule.status()).toBe(400);

    // Schedule save & remove via UI
    await page.goto(`/doctors/${doctorId}`);
    await page.getByRole('link', { name: 'Manage schedule' }).click();
    await expect(page.getByRole('heading', { name: 'Weekly Schedule' })).toBeVisible();
    await page.getByLabel('Day of week').selectOption('1');
    await page.getByLabel('Start time').fill('09:00');
    await page.getByLabel('End time').fill('12:00');
    await page.getByLabel('Slot duration (min)').fill('30');
    await page.getByRole('button', { name: 'Save day' }).click();
    await expect(page.getByText('09:00 – 12:00 · 30 min')).toBeVisible();

    // Verify slots endpoint works for a future Monday
    let mondayOffset = 1;
    while (new Date(Date.now() + mondayOffset * 86400000).getUTCDay() !== 1) mondayOffset++;
    const mondayDate = futureDateIso(mondayOffset);
    const slotsResponse = await request.get(`/api/doctors/${doctorId}/slots?date=${mondayDate}`);
    expect(slotsResponse.ok()).toBeTruthy();
    const slots = await slotsResponse.json();
    expect(Array.isArray(slots)).toBeTruthy();
    expect(slots.length).toBeGreaterThan(0);

    // Remove schedule day via UI
    await page.locator('.list-item').filter({ hasText: 'Monday' }).getByRole('button', { name: 'Remove' }).click();
    await page.getByRole('alertdialog').getByRole('button', { name: 'Confirm remove' }).click();
    await expect(page.locator('.list-item').filter({ hasText: 'Monday' })).toHaveCount(0);

    // Delete doctor via UI
    await page.goto(`/doctors/${doctorId}`);
    await page.getByRole('button', { name: 'Delete' }).click();
    await page.getByRole('alertdialog').getByRole('button', { name: 'Confirm delete' }).click();
    await expect(page).toHaveURL(/\/doctors$/);
    await page.getByLabel('Search doctors').fill(license);
    await expect(page.getByText('No doctors found.')).toBeVisible();
  });

  test('4. staff full lifecycle: create, deactivate, activate, edit, reset password, login, and delete', async ({ page, request }) => {
    const suffix = Date.now().toString().slice(-6);
    const staffEmail = `staff.${suffix}@example.com`;
    const newPassword = 'ResetPassword123!';

    await uiLogin(page, 'superadmin@smarthealthcare.com', 'SuperAdmin123!');

    await page.goto('/staff/new');
    await page.getByLabel('Email').fill(staffEmail);
    await page.getByLabel('Phone number').fill('5553004001');
    await page.getByLabel('Temporary password', { exact: true }).fill('StaffPass123!');
    await page.getByLabel('Confirm password', { exact: true }).fill('StaffPass123!');
    await page.getByRole('button', { name: 'Save' }).click();

    const row = page.getByRole('row').filter({ hasText: staffEmail });
    await expect(row).toBeVisible();

    await row.getByRole('button', { name: 'Deactivate' }).click();
    await expect(row.getByText('Inactive')).toBeVisible();

    await row.getByRole('button', { name: 'Activate' }).click();
    await expect(row.getByText('Active', { exact: true })).toBeVisible();

    await row.getByRole('link', { name: 'Edit' }).click();
    await page.getByLabel('Phone number').fill('5553004999');
    await page.getByRole('button', { name: 'Save' }).click();
    await expect(row.getByText('5553004999')).toBeVisible();

    await row.getByRole('link', { name: 'Reset password' }).click();
    await page.getByLabel('New password', { exact: true }).fill(newPassword);
    await page.getByLabel('Confirm password', { exact: true }).fill(newPassword);
    await page.getByRole('button', { name: 'Reset password' }).click();
    await expect(row).toBeVisible();

    // Verify new password works via real JWT login endpoint
    const staffSession = await apiLogin(request, staffEmail, newPassword);
    expect(staffSession.role).toBe('Receptionist');

    // Delete staff member
    await row.getByRole('button', { name: 'Delete' }).click();
    await page.getByRole('alertdialog').getByRole('button', { name: 'Confirm delete' }).click();
    await expect(row).toHaveCount(0);
  });

  test('5. patient registration, duplicate email check, profile persistence, and RBAC 403 checks', async ({ page, request }) => {
    const suffix = Date.now().toString().slice(-6);
    const email = `patient.${suffix}@example.com`;
    const nationalCode = `44${suffix}12`.slice(0, 10);

    await page.goto('/register');
    await page.getByLabel('First name').fill('Sara');
    await page.getByLabel('Last name').fill('Tester');
    await page.getByLabel('Email').fill(email);
    await page.getByLabel('Password', { exact: true }).fill('Patient123!');
    await page.getByLabel('Confirm password', { exact: true }).fill('Patient123!');
    await page.getByLabel('Phone number').fill('5554005001');
    await page.getByLabel('National code').fill(nationalCode);
    await page.getByLabel('Birth date').fill('1994-03-15');
    await page.getByLabel('Gender').selectOption('2');
    await page.getByRole('button', { name: 'Register', exact: true }).click();

    await expect(page.getByRole('link', { name: 'Sara Tester' })).toBeVisible();
    const token = await page.evaluate(() => localStorage.getItem('smarthealthcare.jwt'));
    expect(token).toBeTruthy();

    // Duplicate email rejected by backend
    const dupReg = await request.post('/api/auth/register', {
      data: {
        firstName: 'Dup',
        lastName: 'User',
        email,
        password: 'Patient123!',
        phoneNumber: '5554005002',
        nationalCode: `55${suffix}13`.slice(0, 10),
        dateOfBirth: '1994-03-15',
        gender: '2',
      },
    });
    expect([400, 409]).toContain(dupReg.status());

    // RBAC: Patient cannot access /api/staff or create a doctor
    const patientHeaders = { Authorization: `Bearer ${token}` };
    expect((await request.get('/api/staff', { headers: patientHeaders })).status()).toBe(403);
    expect((await request.get('/api/patients/reports', { headers: patientHeaders })).status()).toBe(403);
    expect((await request.post('/api/doctors', { headers: patientHeaders, data: {} })).status()).toBe(403);

    // Edit profile and persist across reload
    await page.goto('/profile');
    await page.getByLabel('Phone number').fill('5554005999');
    await page.getByRole('button', { name: 'Save profile' }).click();
    await expect(page.getByText('Profile saved.')).toBeVisible();
    await page.reload();
    await expect(page.getByLabel('Phone number')).toHaveValue('5554005999');

    // UI route guard: Patient cannot view /staff
    await page.goto('/staff');
    await expect(page.getByText(/access/i).first()).toBeVisible();
  });

  test('6. end-to-end appointment booking, details, cancel, complete, and no-show across roles', async ({ page, request }) => {
    const suffix = Date.now().toString().slice(-6);
    const patientEmail = `appt.p.${suffix}@example.com`;
    const nationalCode = `66${suffix}14`.slice(0, 10);

    const admin = await apiLogin(request, 'superadmin@smarthealthcare.com', 'SuperAdmin123!');
    const adminHeaders = { Authorization: `Bearer ${admin.token}` };

    // Create a dedicated doctor with schedule on all days so booking always finds slots
    const docEmail = `appt.d.${suffix}@example.com`;
    const createDocResp = await request.post('/api/doctors', {
      headers: adminHeaders,
      data: {
        firstName: 'Appt',
        lastName: `Doc${suffix}`,
        email: docEmail,
        password: 'Doctor123!',
        phoneNumber: '5556007001',
        medicalLicenseNumber: `APL-${suffix}`,
        medicalSpecialty: 'Cardiology',
        consultationFee: 180,
        officeAddress: 'Booking Suite 1',
      },
    });
    expect(createDocResp.status()).toBe(201);
    const doctor = await createDocResp.json();

    for (let day = 0; day <= 6; day++) {
      const schedResp = await request.put(`/api/doctors/${doctor.id}/schedule`, {
        headers: adminHeaders,
        data: { dayOfWeek: day, startTime: '09:00', endTime: '17:00', slotDurationMinutes: 30 },
      });
      expect(schedResp.status()).toBe(204);
    }

    // Register patient via API
    const regResp = await request.post('/api/auth/register', {
      data: {
        firstName: 'Booking',
        lastName: `Patient${suffix}`,
        email: patientEmail,
        password: 'Patient123!',
        phoneNumber: '5556007002',
        nationalCode,
        dateOfBirth: '1991-07-20',
        gender: '1',
      },
    });
    expect(regResp.ok()).toBeTruthy();

    // Patient books an appointment via UI
    await uiLogin(page, patientEmail, 'Patient123!');
    await page.goto(`/doctors/${doctor.id}`);
    await page.getByRole('link', { name: 'Book appointment' }).click();
    await page.getByLabel('Date', { exact: true }).fill(futureDateIso(3));
    const slotSelect = page.getByLabel('Available time');
    await expect(slotSelect.locator('option')).not.toHaveCount(1);
    const slot1 = await slotSelect.locator('option').nth(1).getAttribute('value');
    const slot2 = await slotSelect.locator('option').nth(2).getAttribute('value');
    await slotSelect.selectOption(slot1!);
    await page.getByLabel('Reason for visit').fill('E2E checkup');
    await page.getByRole('button', { name: 'Book appointment' }).click();
    await expect(page).toHaveURL(/\/appointments$/);

    // Patient views appointment and cancels it
    await page.getByRole('row').filter({ hasText: `Doc${suffix}` }).first().getByRole('link', { name: 'View' }).click();
    await expect(page.getByText('E2E checkup')).toBeVisible();
    await page.getByLabel('Cancellation reason').fill('Schedule changed');
    await page.getByRole('button', { name: 'Cancel appointment' }).click();
    await expect(page.getByText('Cancelled', { exact: true })).toBeVisible();
    await page.reload();
    await expect(page.getByText('Schedule changed')).toBeVisible();

    // Book a second appointment and let Admin mark it completed
    const patientAuth = await apiLogin(request, patientEmail, 'Patient123!');
    const patientHeaders = { Authorization: `Bearer ${patientAuth.token}` };
    const [start2, end2] = slot2!.split('|');
    const book2Resp = await request.post('/api/appointments', {
      headers: patientHeaders,
      data: { doctorId: doctor.id, startTimeUtc: start2, endTimeUtc: end2, reasonForVisit: 'Follow up' },
    });
    expect(book2Resp.status()).toBe(201);
    const appt2 = await book2Resp.json();

    // Admin completes appt2 via UI
    await page.getByRole('button', { name: 'Log out' }).click();
    await uiLogin(page, 'superadmin@smarthealthcare.com', 'SuperAdmin123!');
    await page.goto(`/appointments/${appt2.id}`);
    await page.getByRole('button', { name: 'Mark completed' }).click();
    await expect(page.getByText('Completed', { exact: true })).toBeVisible();
    await page.reload();
    await expect(page.getByText('Completed', { exact: true })).toBeVisible();

    // Admin searches patient reports
    await page.goto('/patients');
    await page.getByLabel('Search patients').fill(nationalCode);
    await expect(page.getByText(`Patient${suffix}`)).toBeVisible();
  });

  test('7. admin creates patient via UI and duplicate national code is rejected', async ({ page, request }) => {
    const suffix = Date.now().toString().slice(-6);
    const nationalCode = `77${suffix}15`.slice(0, 10);
    const email = `staffpat.${suffix}@example.com`;

    await uiLogin(page, 'superadmin@smarthealthcare.com', 'SuperAdmin123!');
    await page.goto('/patients/new');
    await page.getByLabel('First name').fill('Clinic');
    await page.getByLabel('Last name').fill(`Patient${suffix}`);
    await page.getByLabel('Email').fill(email);
    await page.getByLabel('Password', { exact: true }).fill('Clinic123!');
    await page.getByLabel('Confirm password', { exact: true }).fill('Clinic123!');
    await page.getByLabel('National code').fill(nationalCode);
    await page.getByLabel('Birth date').fill('1988-11-05');
    await page.getByLabel('Gender').selectOption('1');
    await page.getByLabel('Phone number').fill('5557008001');
    await page.getByRole('button', { name: 'Register patient' }).click();

    await expect(page).toHaveURL(/\/patients$/);
    await page.getByLabel('Search patients').fill(nationalCode);
    await expect(page.getByText(`Clinic Patient${suffix}`)).toBeVisible();

    // Staff booking form uses searchable Patient dropdown (no raw Patient ID input)
    await page.goto('/appointments/book');
    await expect(page.getByLabel('Patient ID')).toHaveCount(0);
    await expect(page.getByLabel('Search patients')).toBeVisible();
    const patientSelect = page.getByRole('combobox', { name: /patient/i });
    await expect(patientSelect).toBeVisible();
    await page.getByLabel('Search patients').fill(nationalCode);
    await expect(patientSelect.locator('option').filter({ hasText: `Patient${suffix}` })).toHaveCount(1);

    const admin = await apiLogin(request, 'superadmin@smarthealthcare.com', 'SuperAdmin123!');
    const dupPat = await request.post('/api/patients', {
      headers: { Authorization: `Bearer ${admin.token}` },
      data: {
        firstName: 'Dup',
        lastName: 'Patient',
        email: `dup.pat.${suffix}@example.com`,
        password: 'Clinic123!',
        nationalCode,
        dateOfBirth: '1988-11-05',
        gender: '1',
        phoneNumber: '5557008002',
      },
    });
    expect([400, 409]).toContain(dupPat.status());
  });

  test('8. end-user UX: Home label, no horizontal overflow, filters clear, doctor login-to-book CTA, register hints', async ({ page }) => {
    await page.setViewportSize({ width: 1280, height: 800 });

    // Home nav label for guest
    await page.goto('/');
    await expect(page.getByRole('navigation', { name: 'Main navigation' }).getByRole('link', { name: 'Home' })).toBeVisible();

    // Doctors directory has no horizontal overflow at 1280x800
    await page.goto('/doctors');
    await expect(page.getByText(/Page 1 of/)).toBeVisible();
    const hasOverflow = await page.evaluate(() => document.documentElement.scrollWidth > document.documentElement.clientWidth);
    expect(hasOverflow, 'Doctors directory should not overflow horizontally at 1280px').toBe(false);

    // Search with zero results hides pagination and shows Clear filters
    await page.getByLabel('Search doctors').fill('ZZZ-NO-SUCH-DOCTOR-9999');
    await expect(page.getByText('No doctors found.')).toBeVisible();
    await expect(page.locator('.pagination')).toHaveCount(0);
    await page.getByRole('button', { name: 'Clear filters' }).click();
    await expect(page.getByLabel('Search doctors')).toHaveValue('');
    await expect(page.getByText(/Page 1 of/)).toBeVisible();

    // Doctor profile shows Back to Doctors and Log in to book appointment for guest
    await page.getByRole('link', { name: /View profile/ }).first().click();
    await expect(page.getByRole('link', { name: '← Back to Doctors' })).toBeVisible();
    await expect(page.getByRole('heading', { level: 1 })).toContainText(/^Dr\. /);
    const loginToBook = page.getByRole('link', { name: 'Log in to book appointment' });
    await expect(loginToBook).toBeVisible();
    const href = await loginToBook.getAttribute('href');
    expect(href).toContain('/login?returnUrl=');

    // Register page has distinct subtitle and helpful validation hints
    await page.goto('/register');
    await expect(page.getByText('Register as a new patient to book and manage appointments.')).toBeVisible();
    await expect(page.getByText('Minimum 8 characters.')).toBeVisible();
    await expect(page.getByText('Exactly 10 digits (numbers only).')).toBeVisible();
  });

  test('9. account lockout returns 423 after repeated failed logins and redirects to /locked', async ({ page, request }) => {
    const suffix = Date.now().toString().slice(-6);
    const email = `lockout.${suffix}@example.com`;
    const nationalCode = `88${suffix}16`.slice(0, 10);

    const reg = await request.post('/api/auth/register', {
      data: {
        firstName: 'Lock',
        lastName: 'User',
        email,
        password: 'ValidPassword123!',
        phoneNumber: '5558009001',
        nationalCode,
        dateOfBirth: '1990-01-01',
        gender: '1',
      },
    });
    expect(reg.ok()).toBeTruthy();

    let locked = false;
    for (let i = 0; i < 6; i++) {
      const resp = await request.post('/api/auth/login', {
        data: { email, password: 'WrongPassword123!' },
      });
      if (resp.status() === 423) {
        locked = true;
        break;
      }
      expect(resp.status()).toBe(401);
    }
    expect(locked, 'Expected account to be locked (423) after repeated failed logins').toBe(true);

    await page.goto('/login');
    await page.getByLabel('Email').fill(email);
    await page.getByLabel('Password', { exact: true }).fill('ValidPassword123!');
    await page.getByRole('button', { name: 'Log in' }).click();
    await expect(page).toHaveURL(/\/locked$/);
  });

  test('10. security hardening: response headers, tampered JWT rejected, SuperAdmin escalation blocked, open redirect blocked', async ({ page, request }) => {
    // Health check endpoint
    const healthResp = await request.get('http://127.0.0.1:5000/health');
    expect(healthResp.ok()).toBeTruthy();

    // Security headers on API responses
    const dashResp = await request.get('/api/dashboard');
    expect(dashResp.headers()['x-content-type-options']).toBe('nosniff');
    expect(dashResp.headers()['x-frame-options']).toBe('DENY');
    expect(dashResp.headers()['referrer-policy']).toBe('strict-origin-when-cross-origin');
    expect(dashResp.headers()['permissions-policy']).toContain('geolocation=()');

    // Tampered JWT must return 401
    const admin = await apiLogin(request, 'superadmin@smarthealthcare.com', 'SuperAdmin123!');
    const parts = admin.token.split('.');
    const tampered = `${parts[0]}.${parts[1]}.invalid_signature_tampered`;
    const tamperedResp = await request.get('/api/auth/me', {
      headers: { Authorization: `Bearer ${tampered}` },
    });
    expect(tamperedResp.status()).toBe(401);

    // Privilege escalation: creating SuperAdmin or non-staff role via /api/staff is rejected
    const adminHeaders = { Authorization: `Bearer ${admin.token}` };
    for (const forbiddenRole of ['SuperAdmin', 'Patient', 'Doctor', '0']) {
      const resp = await request.post('/api/staff', {
        headers: adminHeaders,
        data: {
          email: `escalate.${Date.now()}@example.com`,
          phoneNumber: '5550009999',
          password: 'StrongPassword123!',
          role: forbiddenRole,
        },
      });
      expect([400, 403], `Expected /api/staff to reject role=${forbiddenRole}`).toContain(resp.status());
    }

    // Open redirect protection on /login?returnUrl=...
    await page.goto('/login?returnUrl=https://evil.example/phish');
    await page.getByLabel('Email').fill('superadmin@smarthealthcare.com');
    await page.getByLabel('Password', { exact: true }).fill('SuperAdmin123!');
    await page.getByRole('button', { name: 'Log in' }).click();
    await expect(page.getByRole('button', { name: 'Log out' })).toBeVisible();
    expect(page.url()).toContain('http://127.0.0.1:5173/');
  });
});
