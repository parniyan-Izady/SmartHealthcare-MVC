import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import type { AppointmentAction, AppointmentFilters } from '../domain/appointment';
import { appointmentRepository } from '../infrastructure/appointmentRepository';
export function useAppointments(filters: AppointmentFilters) { return useQuery({ queryKey: ['appointments', filters], queryFn: ({ signal }) => appointmentRepository.list(filters, signal) }); }
export function useAppointment(id: string) { return useQuery({ queryKey: ['appointment', id], queryFn: ({ signal }) => appointmentRepository.get(id, signal), enabled: Boolean(id) }); }
export function useAppointmentAction(id: string) { const client = useQueryClient(); return useMutation({ mutationFn: ({ action, reason }: { action: AppointmentAction; reason?: string }) => appointmentRepository.act(id, action, reason), onSuccess: () => { void client.invalidateQueries({ queryKey: ['appointment', id] }); void client.invalidateQueries({ queryKey: ['appointments'] }); void client.invalidateQueries({ queryKey: ['dashboard'] }); } }); }
