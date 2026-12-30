import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import type { DoctorCreate, DoctorFilters, DoctorUpdate } from '../domain/doctor';
import { doctorRepository } from '../infrastructure/doctorRepository';
export function useDoctors(filters: DoctorFilters) { return useQuery({ queryKey: ['doctors', filters], queryFn: ({ signal }) => doctorRepository.list(filters, signal) }); }
export function useDoctor(id: string) { return useQuery({ queryKey: ['doctor', id], queryFn: ({ signal }) => doctorRepository.get(id, signal), enabled: Boolean(id) }); }
type SaveDoctor = { kind: 'create'; input: DoctorCreate } | { kind: 'update'; id: string; input: DoctorUpdate };
export function useSaveDoctor() { const client = useQueryClient(); return useMutation({ mutationFn: (operation: SaveDoctor) => operation.kind === 'update' ? doctorRepository.update(operation.id, operation.input) : doctorRepository.create(operation.input), onSuccess: (_, operation) => { void client.invalidateQueries({ queryKey: ['doctors'] }); if (operation.kind === 'update') void client.invalidateQueries({ queryKey: ['doctor', operation.id] }); void client.invalidateQueries({ queryKey: ['dashboard'] }); } }); }
export function useDeleteDoctor() { const client = useQueryClient(); return useMutation({ mutationFn: doctorRepository.delete, onSuccess: () => { void client.invalidateQueries({ queryKey: ['doctors'] }); void client.invalidateQueries({ queryKey: ['dashboard'] }); } }); }
