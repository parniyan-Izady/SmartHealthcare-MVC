export interface Session { userId: string; fullName: string; email: string; role: string }
export class AccountLockedError extends Error { constructor() { super('Account temporarily locked.'); } }
export interface Login { email: string; password: string; rememberMe: boolean }
export interface Registration { firstName: string; lastName: string; email: string; password: string; phoneNumber: string; nationalCode: string; dateOfBirth: string; gender: string }
export interface AuthRepository { session(): Promise<Session | null>; login(input: Login): Promise<Session>; register(input: Registration): Promise<Session>; logout(): Promise<void> }
