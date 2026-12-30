import { request } from '../../../shared/api/client';
import { endpoints } from '../../../shared/api/endpoints';
import type { PatientReport, PatientRepository } from '../domain/patient';
import type { PagedResult } from '../../../shared/types/pagination';
export const patientRepository: PatientRepository = {
  reports: (search, page, pageSize = 10, signal) =>
    request<PagedResult<PatientReport>>(
      `${endpoints.patients}?${new URLSearchParams({ searchTerm: search, page: String(page), pageSize: String(pageSize) })}`,
      { signal },
    ),
};
