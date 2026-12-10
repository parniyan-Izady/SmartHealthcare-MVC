import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { AccountLockedError, type Login, type Registration } from '../domain/session';
import { authRepository } from '../infrastructure/authRepository';
export function isAccountLocked(error: unknown) { return error instanceof AccountLockedError; }
export function useLogin() { const client = useQueryClient(); return useMutation({ mutationFn: (input: Login) => authRepository.login(input), onSuccess: session => { client.removeQueries({ predicate: query => query.queryKey[0] !== 'session' }); client.setQueryData(['session'], session); } }); }
export function useRegister() { const client = useQueryClient(); return useMutation({ mutationFn: (input: Registration) => authRepository.register(input), onSuccess: session => { client.removeQueries({ predicate: query => query.queryKey[0] !== 'session' }); client.setQueryData(['session'], session); } }); }
export function useSession() { return useQuery({ queryKey: ['session'], queryFn: authRepository.session, retry: false }); }
export function useLogout() { const client = useQueryClient(); return useMutation({ mutationFn: authRepository.logout, onSuccess: () => { client.removeQueries({ predicate: query => query.queryKey[0] !== 'session' }); client.setQueryData(['session'], null); } }); }
