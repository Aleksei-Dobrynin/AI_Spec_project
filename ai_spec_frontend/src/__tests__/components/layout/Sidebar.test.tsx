import { renderWithProviders, screen, fireEvent } from '@/__tests__/utils/renderWithProviders';
import { Sidebar } from '@/components/layout/Sidebar';
import { RootStore } from '@/stores';

function makeStore(overrides?: (store: RootStore) => void) {
  const store = new RootStore();
  store.authStore.setAuth({
    accessToken: 'test',
    refreshToken: 'test',
    user: { id: 1, login: 'admin', email: 'a@t.com', roles: ['admin'], employeeId: 1 },
    employee: { id: 1, firstName: 'Пётр', lastName: 'Иванов', position: 'Архитектор' },
  });
  overrides?.(store);
  return store;
}

describe('Sidebar', () => {
  it('renders_toggle_button', () => {
    renderWithProviders(<Sidebar />, { store: makeStore() });
    expect(screen.getByTestId('sidebar-toggle-btn')).toBeInTheDocument();
  });

  it('renders_logo_when_expanded', () => {
    renderWithProviders(<Sidebar />, { store: makeStore((s) => s.uiStore.setSidebarCollapsed(false)) });
    expect(screen.getByText('ArchiCRM')).toBeInTheDocument();
  });

  it('hides_logo_when_collapsed', () => {
    renderWithProviders(<Sidebar />, { store: makeStore((s) => s.uiStore.setSidebarCollapsed(true)) });
    expect(screen.queryByText('ArchiCRM')).not.toBeInTheDocument();
  });

  it('renders_navigation_element', () => {
    renderWithProviders(<Sidebar />, { store: makeStore() });
    expect(screen.getByRole('navigation')).toBeInTheDocument();
  });

  it('toggles_sidebar_on_button_click', () => {
    const store = makeStore((s) => s.uiStore.setSidebarCollapsed(false));
    renderWithProviders(<Sidebar />, { store });
    fireEvent.click(screen.getByTestId('sidebar-toggle-btn'));
    expect(store.uiStore.sidebarCollapsed).toBe(true);
  });

  it('shows_user_short_name_when_expanded', () => {
    renderWithProviders(<Sidebar />, { store: makeStore((s) => s.uiStore.setSidebarCollapsed(false)) });
    // shortName format: "Иванов П."
    expect(screen.getByText('Иванов П.')).toBeInTheDocument();
  });
});
