const { mockAuthProvider } = vi.hoisted(() => ({
  mockAuthProvider: {
    login: vi.fn(),
    logout: vi.fn(),
    check: vi.fn(),
    getIdentity: vi.fn(),
    getPermissions: vi.fn(),
    onError: vi.fn(),
  },
}));

vi.mock('@/providers/authProvider', () => ({
  authProvider: mockAuthProvider,
}));

import { renderWithProviders, screen, fireEvent, waitFor } from '@/__tests__/utils/renderWithProviders';
import { LoginPage } from '@/pages/auth/LoginPage';

describe('LoginPage', () => {
  beforeEach(() => {
    vi.clearAllMocks();
  });

  it('renders_login_form_fields', () => {
    renderWithProviders(<LoginPage />);
    expect(screen.getByTestId('login-username-input')).toBeInTheDocument();
    expect(screen.getByTestId('login-password-input')).toBeInTheDocument();
    expect(screen.getByTestId('login-submit-btn')).toBeInTheDocument();
  });

  it('renders_logo', () => {
    const { container } = renderWithProviders(<LoginPage />);
    expect(container.querySelector('svg')).toBeInTheDocument();
  });

  it('renders_language_switcher', () => {
    renderWithProviders(<LoginPage />);
    expect(screen.getByTestId('header-lang-toggle')).toBeInTheDocument();
  });

  it('renders_test_accounts_info', () => {
    renderWithProviders(<LoginPage />);
    expect(screen.getByText(/admin \/ admin123/)).toBeInTheDocument();
  });

  it('shows_error_when_fields_empty', async () => {
    renderWithProviders(<LoginPage />);
    fireEvent.click(screen.getByTestId('login-submit-btn'));
    await waitFor(() => {
      expect(screen.getByTestId('login-error')).toBeInTheDocument();
    });
  });

  it('calls_authProvider_login_on_submit', async () => {
    mockAuthProvider.login.mockResolvedValue({ success: true, redirectTo: '/' });
    renderWithProviders(<LoginPage />);

    fireEvent.change(screen.getByTestId('login-username-field'), { target: { value: 'admin' } });
    fireEvent.change(screen.getByTestId('login-password-field'), { target: { value: 'admin123' } });
    fireEvent.click(screen.getByTestId('login-submit-btn'));

    await waitFor(() => {
      expect(mockAuthProvider.login).toHaveBeenCalledWith({
        login: 'admin',
        password: 'admin123',
      });
    });
  });

  it('shows_error_on_failed_login', async () => {
    mockAuthProvider.login.mockResolvedValue({
      success: false,
      error: { message: 'Неверный логин или пароль' },
    });
    renderWithProviders(<LoginPage />);

    fireEvent.change(screen.getByTestId('login-username-field'), { target: { value: 'wrong' } });
    fireEvent.change(screen.getByTestId('login-password-field'), { target: { value: 'wrong' } });
    fireEvent.click(screen.getByTestId('login-submit-btn'));

    await waitFor(() => {
      expect(screen.getByTestId('login-error')).toBeInTheDocument();
    });
  });
});
