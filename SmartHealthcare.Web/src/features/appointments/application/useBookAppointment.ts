import { useMutation, useQueryClient } from '@tanstack/react-query';
import { appointmentRepository } from '../infrastructure/appointmentRepository';
export function useBookAppointment() { const client = useQueryClient(); return useMutation({ mutationFn: appointmentRepository.book, onSuccess: () => { void client.invalidateQueries({ queryKey: ['appointments'] }); void client.invalidateQueries({ queryKey: ['dashboard'] }); } }); }
