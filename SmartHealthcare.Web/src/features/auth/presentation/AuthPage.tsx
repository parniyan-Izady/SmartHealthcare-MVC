import { useState, type FormEvent } from 'react';
import { useNavigate, Link } from '@tanstack/react-router';
import { Field } from '../../../shared/components/Field';
import { isAccountLocked, useLogin, useRegister } from '../application/useAuth';

export function AuthPage({ mode }: { mode: 'login' | 'register' }) {
  const [error, setError] = useState('');
  const login = useLogin();
  const register = useRegister();
  const navigate = useNavigate();
  const mutationError = mode === 'login' ? login.error : register.error;
  const pending = login.isPending || register.isPending;

  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setError('');
    const form = new FormData(event.currentTarget);
    const value = (name: string) => String(form.get(name) ?? '');
    if (mode === 'register' && value('password') !== value('confirmPassword')) {
      setError('Passwords do not match.');
      return;
    }
    try {
      if (mode === 'login') {
        await login.mutateAsync({ email: value('email'), password: value('password'), rememberMe: form.has('rememberMe') });
      } else {
        await register.mutateAsync({
          firstName: value('firstName'),
          lastName: value('lastName'),
          email: value('email'),
          password: value('password'),
          phoneNumber: value('phoneNumber'),
          nationalCode: value('nationalCode'),
          dateOfBirth: value('dateOfBirth'),
          gender: value('gender'),
        });
      }
      const returnUrl = new URLSearchParams(window.location.search).get('returnUrl');
      if (mode === 'login' && returnUrl?.startsWith('/') && !returnUrl.startsWith('//') && !returnUrl.includes('\\')) {
        const parsed = new URL(returnUrl, window.location.origin);
        await navigate({ to: parsed.pathname, search: Object.fromEntries(parsed.searchParams) } as never);
      } else {
        await navigate({ to: '/' });
      }
    } catch (failure) {
      if (isAccountLocked(failure)) await navigate({ to: '/locked' });
    }
  }

  return (
    <div className="form-card">
      <h1>{mode === 'login' ? 'Welcome back' : 'Create an account'}</h1>
      <p>{mode === 'login' ? 'Access your SmartHealthcare account.' : 'Register as a new patient to book and manage appointments.'}</p>
      <form onSubmit={submit}>
        {mode === 'register' && (
          <>
            <Field label="First name" name="firstName" placeholder="e.g. Sara" required maxLength={50} />
            <Field label="Last name" name="lastName" placeholder="e.g. Ahmadi" required maxLength={50} />
          </>
        )}
        <Field label="Email" name="email" type="email" autoComplete="email" placeholder="you@example.com" required />
        <Field
          label="Password"
          name="password"
          type="password"
          autoComplete={mode === 'login' ? 'current-password' : 'new-password'}
          placeholder={mode === 'login' ? 'Enter your password' : 'At least 8 characters'}
          hint={mode === 'register' ? 'Minimum 8 characters.' : undefined}
          required
          minLength={mode === 'register' ? 8 : undefined}
        />
        {mode === 'login' ? (
          <label className="checkbox-label">
            <input name="rememberMe" type="checkbox" />
            Remember me
          </label>
        ) : (
          <>
            <Field
              label="Confirm password"
              name="confirmPassword"
              type="password"
              autoComplete="new-password"
              placeholder="Re-enter your password"
              required
              minLength={8}
            />
            <Field
              label="Phone number"
              name="phoneNumber"
              type="tel"
              placeholder="e.g. 09123456789"
              hint="7 to 20 characters."
              minLength={7}
              maxLength={20}
              required
            />
            <Field
              label="National code"
              name="nationalCode"
              placeholder="10-digit code"
              hint="Exactly 10 digits (numbers only)."
              pattern="[0-9]{10}"
              required
            />
            <Field label="Birth date" name="dateOfBirth" type="date" required />
            <label>
              <span>Gender<span aria-hidden="true"> *</span></span>
              <select name="gender" required>
                <option value="">Select gender</option>
                <option value="1">Male</option>
                <option value="2">Female</option>
                <option value="3">Other</option>
              </select>
            </label>
          </>
        )}
        {(error || mutationError) && <div className="error" role="alert">{error || mutationError?.message}</div>}
        <button className="button button-primary" disabled={pending}>
          {pending ? 'Please wait…' : mode === 'login' ? 'Log in' : 'Register'}
        </button>
      </form>
      <p>
        {mode === 'login'
          ? <>New here? <Link to="/register">Create an account</Link></>
          : <>Already registered? <Link to="/login">Log in</Link></>}
      </p>
    </div>
  );
}
