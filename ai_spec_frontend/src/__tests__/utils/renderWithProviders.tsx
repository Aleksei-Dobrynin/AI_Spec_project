import React, { type ReactElement } from 'react';
import { render, type RenderOptions } from '@testing-library/react';
import { ThemeProvider } from '@mui/material/styles';
import { MemoryRouter, type MemoryRouterProps } from 'react-router-dom';
import { I18nextProvider } from 'react-i18next';
import { StoreContext, RootStore } from '@/stores';
import { getTheme } from '@/styles/theme';
import i18n from '@/i18n';

// ---------------------------------------------------------------------------
// Options accepted by renderWithProviders
// ---------------------------------------------------------------------------
export interface ProvidersOptions {
  /** Supply a pre-configured RootStore; otherwise a fresh instance is created */
  store?: RootStore;
  /** Initial route entries for MemoryRouter (default: ['/']) */
  routerEntries?: MemoryRouterProps['initialEntries'];
  /** MUI theme mode (default: 'light') */
  themeMode?: 'light' | 'dark';
}

// ---------------------------------------------------------------------------
// Wrapper component that composes all required providers
// ---------------------------------------------------------------------------
function AllProviders({
  children,
  store,
  routerEntries = ['/'],
  themeMode = 'light',
}: ProvidersOptions & { children: React.ReactNode }) {
  const rootStore = store ?? new RootStore();
  const theme = getTheme(themeMode);

  return (
    <I18nextProvider i18n={i18n}>
      <StoreContext.Provider value={rootStore}>
        <ThemeProvider theme={theme}>
          <MemoryRouter initialEntries={routerEntries}>{children}</MemoryRouter>
        </ThemeProvider>
      </StoreContext.Provider>
    </I18nextProvider>
  );
}

// ---------------------------------------------------------------------------
// renderWithProviders — drop-in replacement for RTL's render()
// ---------------------------------------------------------------------------
export function renderWithProviders(
  ui: ReactElement,
  options?: ProvidersOptions & Omit<RenderOptions, 'wrapper'>,
) {
  const { store, routerEntries, themeMode, ...renderOptions } = options ?? {};

  return render(ui, {
    wrapper: ({ children }) => (
      <AllProviders
        store={store}
        routerEntries={routerEntries}
        themeMode={themeMode}
      >
        {children}
      </AllProviders>
    ),
    ...renderOptions,
  });
}

// Re-export everything from @testing-library/react for convenience
export * from '@testing-library/react';

// Override the default render with our wrapped version
export { renderWithProviders as render };
