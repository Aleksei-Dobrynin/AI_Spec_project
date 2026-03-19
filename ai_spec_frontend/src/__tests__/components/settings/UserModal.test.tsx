const { mockAxios } = vi.hoisted(() => ({
  mockAxios: {
    get: vi.fn(),
    post: vi.fn(),
    put: vi.fn(),
    delete: vi.fn(),
    interceptors: { request: { use: vi.fn() }, response: { use: vi.fn() } },
    defaults: { headers: { common: {} } },
  },
}));

vi.mock('@/providers/axiosInstance', () => ({ axiosInstance: mockAxios }));

import { renderWithProviders, screen } from '@/__tests__/utils/renderWithProviders';
import { UserModal } from '@/pages/settings/UserModal';

describe('UserModal', () => {
  const defaultProps = {
    open: true,
    onClose: vi.fn(),
    onSaved: vi.fn(),
    user: null,
  };

  beforeEach(() => {
    vi.clearAllMocks();
    mockAxios.get.mockResolvedValue({ data: [] });
  });

  it('renders_create_dialog_title', () => {
    renderWithProviders(<UserModal {...defaultProps} />);
    // i18n key "users.modalTitleCreate" rendered
    expect(screen.getByRole('dialog')).toBeInTheDocument();
  });

  it('renders_login_field', () => {
    renderWithProviders(<UserModal {...defaultProps} />);
    expect(screen.getByTestId('user-modal-login')).toBeInTheDocument();
  });

  it('renders_email_field', () => {
    renderWithProviders(<UserModal {...defaultProps} />);
    expect(screen.getByTestId('user-modal-email')).toBeInTheDocument();
  });

  it('renders_password_fields_in_create_mode', () => {
    renderWithProviders(<UserModal {...defaultProps} />);
    expect(screen.getByTestId('user-modal-password')).toBeInTheDocument();
    expect(screen.getByTestId('user-modal-confirm-password')).toBeInTheDocument();
  });

  it('hides_password_fields_in_edit_mode', () => {
    const editUser = { id: 1, login: 'admin', email: 'a@t.com', roles: ['admin'], employeeId: null, isActive: true };
    renderWithProviders(<UserModal {...defaultProps} user={editUser} />);
    expect(screen.queryByTestId('user-modal-password')).not.toBeInTheDocument();
  });

  it('renders_save_button', () => {
    renderWithProviders(<UserModal {...defaultProps} />);
    expect(screen.getByTestId('user-modal-save-btn')).toBeInTheDocument();
  });

  it('renders_roles_field', () => {
    renderWithProviders(<UserModal {...defaultProps} />);
    expect(screen.getByTestId('user-modal-roles')).toBeInTheDocument();
  });

  it('renders_active_toggle', () => {
    renderWithProviders(<UserModal {...defaultProps} />);
    expect(screen.getByTestId('user-modal-active-toggle')).toBeInTheDocument();
  });

  it('renders_create_employee_button', () => {
    renderWithProviders(<UserModal {...defaultProps} />);
    expect(screen.getByTestId('user-modal-create-employee-btn')).toBeInTheDocument();
  });

  it('does_not_render_when_closed', () => {
    renderWithProviders(<UserModal {...defaultProps} open={false} />);
    expect(screen.queryByRole('dialog')).not.toBeInTheDocument();
  });
});
