import { requestVoid } from '../../../shared/api/client';
import { endpoints } from '../../../shared/api/endpoints';
export type PatientCreate = Record<string, string>;
export const createPatient = (input: PatientCreate) => requestVoid(endpoints.patientCreate, { method: 'POST', body: JSON.stringify(input) });
