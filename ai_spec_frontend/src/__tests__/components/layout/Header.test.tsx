import { renderWithProviders, screen, fireEvent } from '@/__tests__/utils/renderWithProviders';
import { Header } from '@/components/layout/Header';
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

describe('Header', () => {
  it('renders_search_input', () => {
    renderWithProviders(<Header />, { store: makeStore() });
    expect(screen.getByTestId('header-search-input')).toBeInTheDocument();
  });

  it('renders_theme_toggle', () => {
    renderWithProviders(<Header />, { store: makeStore() });
    expect(screen.getByTestId('header-theme-toggle')).toBeInTheDocument();
  });

  it('renders_bell_button', () => {
    renderWithProviders(<Header />, { store: makeStore() });
    expect(screen.getByTestId('header-bell-btn')).toBeInTheDocument();
  });

  it('renders_avatar_button', () => {
    renderWithProviders(<Header />, { store: makeStore() });
    expect(screen.getByTestId('header-avatar-btn')).toBeInTheDocument();
  });

  it('renders_language_switcher', () => {
    renderWithProviders(<Header />, { store: makeStore() });
    expect(screen.getByTestId('header-lang-toggle')).toBeInTheDocument();
  });

  it('toggles_theme_on_click', () => {
    const store = makeStore();
    const initialDark = store.uiStore.darkMode;
    renderWithProviders(<Header />, { store });
    fireEvent.click(screen.getByTestId('header-theme-toggle'));
    expect(store.uiStore.darkMode).toBe(!initialDark);
  });

  it('renders_hamburger_menu_button', () => {
    renderWithProviders(<Header />, { store: makeStore() });
    expect(screen.getByTestId('header-hamburger-btn')).toBeInTheDocument();
  });
});
