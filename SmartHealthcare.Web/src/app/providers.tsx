import { useEffect } from 'react';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { RouterProvider } from '@tanstack/react-router';
import { ApiError, setUnauthorizedHandler } from '../shared/api/client';
import { authTokenKey } from '../shared/api/tokenStorage';
import { router } from './router';

const queryClient = new QueryClient({
  defaultOptions: {
    queries: {
      staleTime: 30000,
      retry: (failureCount, error) => {
        if (error instanceof ApiError && error.status >= 400 && error.status < 500) {
          return false;
        }
        return failureCount < 1;
      },
    },
  },
});

setUnauthorizedHandler(() => {
  queryClient.setQueryData(['session'], null);
  queryClient.removeQueries({ predicate: query => query.queryKey[0] !== 'session' });
});

export function AppProviders() {
  useEffect(() => {
    const onStorage = (event: StorageEvent) => {
      if (event.key !== authTokenKey && event.key !== null) return;
      if (!event.newValue) {
        queryClient.setQueryData(['session'], null);
        queryClient.removeQueries({ predicate: query => query.queryKey[0] !== 'session' });
      } else {
        void queryClient.invalidateQueries({ queryKey: ['session'] });
      }
    };

    window.addEventListener('storage', onStorage);
    return () => window.removeEventListener('storage', onStorage);
  }, []);

  return (
    <QueryClientProvider client={queryClient}>
      <RouterProvider router={router} />
    </QueryClientProvider>
  );
}
