import { useQuery } from '@tanstack/react-query';
import { dashboardRepository } from '../infrastructure/dashboardRepository';
export function useDashboard() { return useQuery({ queryKey: ['dashboard'], queryFn: dashboardRepository.get }); }
