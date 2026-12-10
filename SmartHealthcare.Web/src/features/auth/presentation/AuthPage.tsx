import { useState, type FormEvent } from 'react';
import { useNavigate, Link } from '@tanstack/react-router';
import { Field } from '../../../shared/components/Field';
import { isAccountLocked, useLogin, useRegister } from '../application/useAuth';
export function AuthPage({ mode }: { mode: 'login' | 'register' }) {
  const [error, setError] = useState(''); const login = useLogin(); const register = useRegister(); const navigate = useNavigate();
  const mutationError = mode === 'login' ? login.error : register.error; const pending = login.isPending || register.isPending;
  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault(); setError(''); const form = new FormData(event.currentTarget); const value = (name: string) => String(form.get(name) ?? '');
    if (mode === 'register' && value('password') !== value('confirmPassword')) { setError('Passwords do not match.'); return; }
    try {
      if (mode === 'login') await login.mutateAsync({ email: value('email'), password: value('password'), rememberMe: form.has('rememberMe') });
      else await register.mutateAsync({ firstName: value('firstName'), lastName: value('lastName'), email: value('email'), password: value('password'), phoneNumber: value('phoneNumber'), nationalCode: value('nationalCode'), dateOfBirth: value('dateOfBirth'), gender: value('gender') });
      const returnUrl = new URLSearchParams(window.location.search).get('returnUrl');
      if (mode === 'login' && returnUrl?.startsWith('/') && !returnUrl.startsWith('//') && !returnUrl.includes('\\')) window.location.assign(returnUrl);
      else await navigate({ to: '/' });
    } catch (failure) { if (isAccountLocked(failure)) await navigate({ to: '/locked' }); }
  }
  return <div className="form-card"><h1>{mode === 'login' ? 'Welcome back' : 'Create an account'}</h1><p>Access your SmartHealthcare account.</p><form onSubmit={submit}>{mode === 'register' && <><Field label="First name" name="firstName" required maxLength={50} /><Field label="Last name" name="lastName" required maxLength={50} /></>}<Field label="Email" name="email" type="email" autoComplete="email" required /><Field label="Password" name="password" type="password" autoComplete={mode === 'login' ? 'current-password' : 'new-password'} required minLength={mode === 'register' ? 8 : undefined} />{mode === 'login' ? <label className="checkbox-label"><input name="rememberMe" type="checkbox" />Remember me</label> : <><Field label="Confirm password" name="confirmPassword" type="password" autoComplete="new-password" required minLength={8} /><Field label="Phone number" name="phoneNumber" type="tel" minLength={7} maxLength={20} required /><Field label="National code" name="nationalCode" pattern="[0-9]{10}" required /><Field label="Birth date" name="dateOfBirth" type="date" required /><label>Gender<select name="gender" required><option value="">Select gender</option><option value="1">Male</option><option value="2">Female</option><option value="3">Other</option></select></label></>}{(error || mutationError) && <div className="error" role="alert">{error || mutationError?.message}</div>}<button className="button button-primary" disabled={pending}>{pending ? 'Please wait…' : mode === 'login' ? 'Log in' : 'Register'}</button></form><p>{mode === 'login' ? <>New here? <Link to="/register">Create an account</Link></> : <>Already registered? <Link to="/login">Log in</Link></>}</p></div>;
}
