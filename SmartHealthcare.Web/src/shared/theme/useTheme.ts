import { useEffect, useState } from 'react';

type Theme = 'light' | 'dark';
const storageKey = 'smarthealthcare.theme';

function savedTheme(): Theme | null {
  try {
    const saved = localStorage.getItem(storageKey);
    return saved === 'light' || saved === 'dark' ? saved : null;
  } catch {
    return null;
  }
}

export function useTheme() {
  const [theme, setTheme] = useState<Theme>(() => document.documentElement.dataset.theme === 'dark' ? 'dark' : 'light');

  useEffect(() => {
    document.documentElement.dataset.theme = theme;
  }, [theme]);

  useEffect(() => {
    const preference = window.matchMedia('(prefers-color-scheme: dark)');
    const onPreference = () => { if (!savedTheme()) setTheme(preference.matches ? 'dark' : 'light'); };
    const onStorage = (event: StorageEvent) => { if (event.key === storageKey || event.key === null) setTheme(savedTheme() ?? (preference.matches ? 'dark' : 'light')); };
    preference.addEventListener('change', onPreference);
    window.addEventListener('storage', onStorage);
    return () => { preference.removeEventListener('change', onPreference); window.removeEventListener('storage', onStorage); };
  }, []);

  function toggleTheme() {
    const next = theme === 'dark' ? 'light' : 'dark';
    try { localStorage.setItem(storageKey, next); } catch { return setTheme(next); }
    setTheme(next);
  }

  return { theme, toggleTheme };
}
