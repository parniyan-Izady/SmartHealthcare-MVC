import { useQuery } from '@tanstack/react-query';
import { patientRepository } from '../infrastructure/patientRepository';
export function usePatients(search: string, page: number) { return useQuery({ queryKey: ['patients', search, page], queryFn: () => patientRepository.reports(search, page) }); }
