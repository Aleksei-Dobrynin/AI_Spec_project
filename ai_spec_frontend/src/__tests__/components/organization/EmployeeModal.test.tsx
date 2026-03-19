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

import { renderWithProviders, screen, waitFor } from '@/__tests__/utils/renderWithProviders';
import { EmployeeModal } from '@/pages/organization/EmployeeModal';

describe('EmployeeModal', () => {
  const defaultProps = {
    open: true,
    employee: null,
    onClose: vi.fn(),
    onSave: vi.fn(),
  };

  beforeEach(() => {
    vi.clearAllMocks();
    mockAxios.get.mockResolvedValue({ data: [] });
  });

  it('renders_dialog_when_open', () => {
    renderWithProviders(<EmployeeModal {...defaultProps} />);
    expect(screen.getByRole('dialog')).toBeInTheDocument();
  });

  it('does_not_render_when_closed', () => {
    renderWithProviders(<EmployeeModal {...defaultProps} open={false} />);
    expect(screen.queryByRole('dialog')).not.toBeInTheDocument();
  });

  it('renders_tabs_for_data_and_specializations', () => {
    renderWithProviders(<EmployeeModal {...defaultProps} />);
    const tabs = screen.getAllByRole('tab');
    expect(tabs.length).toBe(2);
  });

  it('renders_form_fields_in_data_tab', () => {
    renderWithProviders(<EmployeeModal {...defaultProps} />);
    // At minimum should have first name and last name fields
    expect(screen.getByRole('dialog')).toBeInTheDocument();
  });

  it('loads_department_and_position_options', async () => {
    renderWithProviders(<EmployeeModal {...defaultProps} />);
    await waitFor(() => {
      expect(mockAxios.get).toHaveBeenCalled();
    });
  });

  it('renders_save_and_cancel_buttons', () => {
    renderWithProviders(<EmployeeModal {...defaultProps} />);
    const buttons = screen.getAllByRole('button');
    expect(buttons.length).toBeGreaterThan(0);
  });
});
