# SmartHealthcare Web

React/TypeScript frontend with `app`, `features`, `shared`, and `assets` folders, following the GeoEstate frontend structure.

Run `npm install`, then `npm run dev` and open the address printed by Vite. Mock endpoints are enabled by default and require no backend. Demo data, including demo passwords, is stored unencrypted in the browser's local storage; do not enter real patient information or passwords. Clear the `smarthealthcare.mock.v1` key to reset it. The accounts `admin@demo.local`, `receptionist@demo.local`, `doctor@demo.local`, and `patient@demo.local` all use `Demo123!`. These accounts and data are for local demonstration only.

The theme initially follows the operating system. Use the header theme button to choose light or dark; the choice is stored in the browser under `smarthealthcare.theme`.

To use a future backend, set `VITE_USE_MOCK=false` and optionally `VITE_API_BASE_URL` in `.env.local` (default: `/api`). API calls include credentials; cross-origin deployments require appropriate server CORS and cookie settings. Endpoints in `src/shared/api/endpoints.ts` and camelCase JSON types are proposed contracts and must be reconciled with that backend. Run `npm run test:e2e` to execute the browser regression suite; it requires Google Chrome and starts a local development server. See `tests/REGRESSION.md` for its coverage and limitations.

Dashboard, list views, login, registration, booking, doctor and staff management, appointment actions and the MVC information pages have React implementations. The UI hides routes and actions based on the proposed session role, but the future backend must enforce authorization and resource ownership independently. Booking searches active doctors by name or license and displays up to 100 matches at a time. Schedules and booking slots use UTC.

## Proposed API contract

All paths below are relative to `VITE_API_BASE_URL`. Responses use camelCase JSON. The mock implements these contracts locally; the real backend remains to be implemented.

| Method | Path | Request or response |
| --- | --- | --- |
| GET | `/auth/me` | Session `{ userId, fullName, email, role }`; 401 when anonymous |
| POST | `/auth/login` | `{ email, password, rememberMe }`; returns session and sets cookie; 423 when locked |
| POST | `/auth/register` | `{ firstName, lastName, email, password, phoneNumber, nationalCode, dateOfBirth, gender }`; returns session and sets cookie |
| POST | `/auth/logout` | Signs out; 204 response |
| GET | `/dashboard` | `{ totalDoctors, totalAppointments, totalPatients, recentDoctors, upcomingAppointments }` |
| GET | `/doctors` | `searchTerm`, `specialty`, `page`, `pageSize`, optional `isActive` query parameters; paged doctors |
| GET, PUT, DELETE | `/doctors/{id}` | Doctor details, update or delete |
| GET, PUT | `/profile` | Current user's profile and updates |
| GET, PUT | `/doctors/{id}/schedule` | List or update a weekly schedule day |
| DELETE | `/doctors/{id}/schedule/{day}` | Remove a weekly schedule day |
| GET | `/doctors/{id}/slots?date=YYYY-MM-DD` | Available appointment slots |
| POST | `/doctors` | Create doctor from the registration form |
| GET | `/appointments` | `page`, optional `status`, `fromDateUtc`, `toDateUtc` query parameters; paged appointments |
| GET | `/appointments/{id}` | Appointment details |
| POST | `/appointments` | `{ patientId?, doctorId, startTimeUtc, endTimeUtc, reasonForVisit }`; patient identity is resolved from session for patients |
| POST | `/appointments/{id}/cancel` | `{ reason }` |
| POST | `/appointments/{id}/complete`, `/appointments/{id}/no-show` | No body |
| GET | `/patients/reports` | `searchTerm` query parameter; paged patient reports |
| POST | `/patients` | Register a patient from the staff form |
| GET, POST | `/staff` | Paged staff, or create `{ email, phoneNumber, password, role }` |
| GET, PUT, DELETE | `/staff/{id}` | Staff details, update or delete |
| POST | `/staff/{id}/status` | Toggle active status |
| POST | `/staff/{id}/reset-password` | `{ newPassword }` |

Paged responses have `{ items, totalCount, page, pageSize }`. Roles are strings: `SuperAdmin`, `Admin`, `Doctor`, `Patient`, and `Receptionist`. Errors may use `{ detail }`, `{ message }`, or `{ title }`. The server must define cookie, CSRF, CORS, role and ownership enforcement before integration; the current client sends credentials but does not yet implement an antiforgery-token exchange.
