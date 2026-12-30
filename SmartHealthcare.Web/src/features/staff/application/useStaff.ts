import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import type { StaffCreate, StaffUpdate } from '../domain/staff';
import { staffRepository } from '../infrastructure/staffRepository';
export function useStaff(page: number) { return useQuery({ queryKey: ['staff', 'list', page], queryFn: ({ signal }) => staffRepository.list(page, signal) }); }
export function useStaffMember(id: string) { return useQuery({ queryKey: ['staff', id], queryFn: ({ signal }) => staffRepository.get(id, signal), enabled: Boolean(id) }); }
type SaveStaff = { kind: 'create'; input: StaffCreate } | { kind: 'update'; id: string; input: StaffUpdate };
export function useSaveStaff() { const client = useQueryClient(); return useMutation({ mutationFn: (operation: SaveStaff) => operation.kind === 'update' ? staffRepository.update(operation.id, operation.input) : staffRepository.create(operation.input), onSuccess: () => { void client.invalidateQueries({ queryKey: ['staff'] }); } }); }
export function useStaffAction() { const client = useQueryClient(); return useMutation({ mutationFn: ({ id, action }: { id: string; action: 'delete' | 'status' }) => action === 'delete' ? staffRepository.delete(id) : staffRepository.toggleStatus(id), onSuccess: () => { void client.invalidateQueries({ queryKey: ['staff'] }); } }); }
export function useResetStaffPassword(id: string) { return useMutation({ mutationFn: (password: string) => staffRepository.resetPassword(id, password) }); }
