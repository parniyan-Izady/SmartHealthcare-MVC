import { request } from '../../../shared/api/client';
import { endpoints } from '../../../shared/api/endpoints';
import type { Dashboard, DashboardRepository } from '../domain/dashboard';
export const dashboardRepository: DashboardRepository = { get: () => request<Dashboard>(endpoints.dashboard) };
