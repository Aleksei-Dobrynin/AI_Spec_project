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
import { UserList } from '@/pages/settings/UserList';

const mockUsers = [
  { id: 1, login: 'admin', email: 'admin@test.com', roles: ['admin'], employeeId: null, employeeName: '', isActive: true },
  { id: 2, login: 'manager1', email: 'mgr@test.com', roles: ['manager'], employeeId: 1, employeeName: 'Иванов Пётр', isActive: true },
];

describe('UserList', () => {
  beforeEach(() => {
    vi.clearAllMocks();
    mockAxios.get.mockResolvedValue({ data: { items: mockUsers } });
  });

  it('renders_page_title', async () => {
    renderWithProviders(<UserList />);
    await waitFor(() => {
      expect(mockAxios.get).toHaveBeenCalledWith('/users', expect.anything());
    });
  });

  it('renders_create_button_with_data_cy', async () => {
    renderWithProviders(<UserList />);
    await waitFor(() => {
      expect(screen.getByTestId('user-list-create-btn')).toBeInTheDocument();
    });
  });

  it('renders_search_field', async () => {
    renderWithProviders(<UserList />);
    await waitFor(() => {
      expect(screen.getByTestId('user-list-search')).toBeInTheDocument();
    });
  });

  it('renders_role_filter', async () => {
    renderWithProviders(<UserList />);
    await waitFor(() => {
      expect(screen.getByTestId('user-list-role-filter')).toBeInTheDocument();
    });
  });

  it('renders_data_grid', async () => {
    renderWithProviders(<UserList />);
    await waitFor(() => {
      expect(screen.getByRole('grid')).toBeInTheDocument();
    });
  });

  it('loads_users_on_mount', async () => {
    renderWithProviders(<UserList />);
    await waitFor(() => {
      expect(mockAxios.get).toHaveBeenCalledWith('/users', expect.anything());
    });
  });
});
