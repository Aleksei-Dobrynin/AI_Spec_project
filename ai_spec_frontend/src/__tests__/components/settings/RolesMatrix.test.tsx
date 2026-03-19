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
import { RolesMatrix } from '@/pages/settings/RolesMatrix';

const matrixData = {
  roles: [
    { id: 1, name: 'Администратор', code: 'admin' },
    { id: 2, name: 'Менеджер', code: 'manager' },
  ],
  permissions: [
    { id: 1, name: 'Просмотр', code: 'objects.view', group: 'objects' },
  ],
  assignments: {
    'admin:objects.view': true,
    'manager:objects.view': false,
    'admin:system.settings': true,
    'admin:system.audit': true,
  },
};

describe('RolesMatrix', () => {
  beforeEach(() => {
    vi.clearAllMocks();
    mockAxios.get.mockResolvedValue({ data: matrixData });
  });

  it('renders_save_button_with_data_cy', async () => {
    renderWithProviders(<RolesMatrix />);
    await waitFor(() => {
      expect(screen.getByTestId('roles-matrix-save-btn')).toBeInTheDocument();
    });
  });

  it('renders_matrix_table_with_checkboxes', async () => {
    renderWithProviders(<RolesMatrix />);
    await waitFor(() => {
      const checkboxes = screen.getAllByRole('checkbox');
      expect(checkboxes.length).toBeGreaterThan(0);
    });
  });

  it('save_button_disabled_when_no_changes', async () => {
    renderWithProviders(<RolesMatrix />);
    await waitFor(() => {
      const saveBtn = screen.getByTestId('roles-matrix-save-btn');
      expect(saveBtn).toBeDisabled();
    });
  });

  it('loads_matrix_data_on_mount', async () => {
    renderWithProviders(<RolesMatrix />);
    await waitFor(() => {
      expect(mockAxios.get).toHaveBeenCalledWith('/roles/matrix');
    });
  });

  it('shows_loading_spinner_initially', () => {
    // Don't resolve the promise yet
    mockAxios.get.mockReturnValue(new Promise(() => {}));
    renderWithProviders(<RolesMatrix />);
    expect(screen.getByRole('progressbar')).toBeInTheDocument();
  });
});
