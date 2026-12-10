# Regression coverage

The main Playwright suite runs against the standalone mock and a fresh browser context per test. `npm run test:e2e` starts Vite and requires Google Chrome. The optional MVC comparison described below additionally requires a running reference server. Neither suite exercises a future API.

| MVC view or workflow | React route | Automated coverage |
| --- | --- | --- |
| Home dashboard and privacy | `/`, `/privacy` | Public navigation, dashboard data and privacy page |
| Login, register, access denied and lockout | `/login`, `/register`, `/access-denied`, `/locked` | Registration, duplicate email, incorrect password, lockout, logout and protected-route return |
| Account profile | `/profile` | Patient and doctor edits, saved values after reload |
| Doctor list, details, create and edit | `/doctors`, `/doctors/:id`, `/doctors/new`, `/doctors/:id/edit` | Search, creation, duplicate license, editing, deletion and ownership restrictions |
| Doctor schedule | `/doctors/:id/schedule` | Role access, save, invalid hours, remove and unavailable days |
| Appointment list, details and booking | `/appointments`, `/appointments/:id`, `/appointments/book` | Role access, search for doctors beyond the first page, UTC slots, reservation, stale-slot conflict, cancellation, completion, no-show, filtering and pagination |
| Patient dashboard | `/patient` | Role access, booking list and details link |
| Staff dashboard | `/staff/dashboard` | Role access and navigation |
| Patient report and creation | `/patients`, `/patients/new` | Role access, registration, search, pagination and preselected patient booking |
| Staff users, create, edit and reset | `/staff`, `/staff/new`, `/staff/:id/edit`, `/staff/:id/password` | Create, edit, deactivate, reactivate, reset password, authenticate and delete |
| Error page | Router error and not-found components | Not-found route; runtime exception handling is not forced by these tests |

The suite covers representative success, validation, authorization, persistence and conflict paths. It cannot prove equivalence for every possible input or server-side rule. The mock contract is provisional and must be tested against the future real API separately.

## Optional MVC comparison

`mvc-parity.spec.ts` checks 14 corresponding public and administrator pages, compares home-page content, exercises patient registration, portal access, logout, doctor search and patient authorization in both applications, and checks that registering with an existing MVC email cannot authenticate as that user. Screenshots are retained under `test-results`. Other workflows are exercised against the mock, not compared operation-by-operation against MVC; screenshots are not automatically compared pixel by pixel. The comparison uses the reference seed's superadmin and patient accounts and creates a patient: use an isolated, disposable database, never production data. It is skipped when `MVC_PARITY_URL` is unset.

Start the fixed MVC project separately against a disposable seeded database, then set `MVC_PARITY_URL` to its address. If the test browser cannot load the reference CDN styles, run `powershell -File tests/prepare-mvc-assets.ps1` once and set `MVC_PARITY_ASSETS=.mvc-parity/assets` before running `npx playwright test tests/mvc-parity.spec.ts --workers=1`. The test intercepts those CDN requests using the downloaded copies and asserts that Tailwind styles loaded. The downloaded assets and generated screenshots are local test artifacts. Passing checks do not establish complete visual or behavioral equivalence.
