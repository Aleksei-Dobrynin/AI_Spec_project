import { renderWithProviders, screen } from '@/__tests__/utils/renderWithProviders';
import { MobileDrawer } from '@/components/layout/MobileDrawer';
import { RootStore } from '@/stores';

function makeStore(mobileOpen: boolean) {
  const store = new RootStore();
  store.uiStore.setMobileMenuOpen(mobileOpen);
  store.authStore.setAuth({
    accessToken: 'test',
    refreshToken: 'test',
    user: { id: 1, login: 'admin', email: 'a@t.com', roles: ['admin'], employeeId: 1 },
    employee: { id: 1, firstName: 'Пётр', lastName: 'Иванов', position: 'Архитектор' },
  });
  return store;
}

describe('MobileDrawer', () => {
  it('renders_sidebar_content_when_open', () => {
    renderWithProviders(<MobileDrawer />, { store: makeStore(true) });
    expect(screen.getByTestId('sidebar-toggle-btn')).toBeInTheDocument();
  });

  it('does_not_show_sidebar_content_when_closed', () => {
    renderWithProviders(<MobileDrawer />, { store: makeStore(false) });
    // MUI temporary Drawer doesn't render children when closed
    expect(screen.queryByTestId('sidebar-toggle-btn')).not.toBeInTheDocument();
  });
});
