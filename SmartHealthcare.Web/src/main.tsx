import { StrictMode } from 'react';
import { createRoot } from 'react-dom/client';
import { AppProviders } from './app/providers';
import './assets/styles.css';
import './assets/forms.css';
import './assets/auth.css';
import './assets/theme.css';

createRoot(document.getElementById('root')!).render(<StrictMode><AppProviders /></StrictMode>);
