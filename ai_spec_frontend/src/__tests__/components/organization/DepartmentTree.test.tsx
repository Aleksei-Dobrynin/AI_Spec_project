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
import { DepartmentTree } from '@/pages/organization/DepartmentTree';

const mockTree = [
  {
    id: 1,
    name: 'Главный офис',
    code: 'HO',
    parentId: null,
    headEmployeeName: 'Иванов П.А.',
    employeeCount: 5,
    children: [
      {
        id: 2,
        name: 'Отдел IT',
        code: 'IT',
        parentId: 1,
        headEmployeeName: null,
        employeeCount: 3,
        children: [],
      },
    ],
  },
];

describe('DepartmentTree', () => {
  beforeEach(() => {
    vi.clearAllMocks();
    mockAxios.get.mockResolvedValue({ data: mockTree });
  });

  it('shows_loading_spinner_initially', () => {
    mockAxios.get.mockReturnValue(new Promise(() => {}));
    renderWithProviders(<DepartmentTree />);
    expect(screen.getByRole('progressbar')).toBeInTheDocument();
  });

  it('renders_department_nodes', async () => {
    renderWithProviders(<DepartmentTree />);
    await waitFor(() => {
      expect(screen.getByTestId('dept-node-1')).toBeInTheDocument();
      expect(screen.getByTestId('dept-node-2')).toBeInTheDocument();
    });
  });

  it('renders_department_names', async () => {
    renderWithProviders(<DepartmentTree />);
    await waitFor(() => {
      expect(screen.getByText('Главный офис')).toBeInTheDocument();
      expect(screen.getByText('Отдел IT')).toBeInTheDocument();
    });
  });

  it('renders_expand_collapse_buttons', async () => {
    renderWithProviders(<DepartmentTree />);
    await waitFor(() => {
      expect(screen.getByTestId('dept-expand-all')).toBeInTheDocument();
      expect(screen.getByTestId('dept-collapse-all')).toBeInTheDocument();
    });
  });

  it('shows_error_on_load_failure', async () => {
    mockAxios.get.mockRejectedValue(new Error('Network error'));
    renderWithProviders(<DepartmentTree />);
    await waitFor(() => {
      expect(screen.getByRole('alert')).toBeInTheDocument();
    });
  });

  it('renders_employee_count_badge', async () => {
    renderWithProviders(<DepartmentTree />);
    await waitFor(() => {
      expect(screen.getByText('5')).toBeInTheDocument();
    });
  });
});
