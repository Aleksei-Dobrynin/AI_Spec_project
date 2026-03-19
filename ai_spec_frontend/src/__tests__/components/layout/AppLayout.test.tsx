import { render, screen } from '@testing-library/react';
import { MemoryRouter, Route, Routes } from 'react-router-dom';
import { ThemeProvider } from '@mui/material/styles';
import { I18nextProvider } from 'react-i18next';
import { AppLayout } from '@/components/layout/AppLayout';
import { StoreContext, RootStore } from '@/stores';
import { getTheme } from '@/styles/theme';
import i18n from '@/i18n';

function makeStore() {
  const store = new RootStore();
  store.authStore.setAuth({
    accessToken: 'test',
    refreshToken: 'test',
    user: { id: 1, login: 'admin', email: 'a@t.com', roles: ['admin'], employeeId: 1 },
    employee: { id: 1, firstName: 'Пётр', lastName: 'Иванов', position: 'Архитектор' },
  });
  return store;
}

function renderLayout() {
  const store = makeStore();
  return render(
    <I18nextProvider i18n={i18n}>
      <StoreContext.Provider value={store}>
        <ThemeProvider theme={getTheme('light')}>
          <MemoryRouter initialEntries={['/']}>
            <Routes>
              <Route element={<AppLayout />}>
                <Route index element={<div>Dashboard Content</div>} />
              </Route>
            </Routes>
          </MemoryRouter>
        </ThemeProvider>
      </StoreContext.Provider>
    </I18nextProvider>,
  );
}

describe('AppLayout', () => {
  it('renders_child_content_via_outlet', () => {
    renderLayout();
    expect(screen.getByText('Dashboard Content')).toBeInTheDocument();
  });

  it('renders_header_search', () => {
    renderLayout();
    expect(screen.getByTestId('header-search-input')).toBeInTheDocument();
  });

  it('renders_sidebar_toggle', () => {
    renderLayout();
    expect(screen.getByTestId('sidebar-toggle-btn')).toBeInTheDocument();
  });
});
