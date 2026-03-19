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
import { EmployeeList } from '@/pages/organization/EmployeeList';

const mockEmployees = [
  {
    id: 1, firstName: 'Пётр', lastName: 'Иванов', middleName: 'Александрович',
    position: 'Архитектор', departmentId: 1, departmentName: 'Главный офис',
    phone: '+996555111111', email: 'ivanov@test.com', isActive: true,
    hireDate: '2024-01-15', avatarUrl: null, specializations: [],
  },
  {
    id: 2, firstName: 'Мария', lastName: 'Петрова', middleName: null,
    position: 'Бухгалтер', departmentId: 1, departmentName: 'Главный офис',
    phone: null, email: 'petrova@test.com', isActive: false,
    hireDate: '2023-05-01', avatarUrl: null, specializations: [],
  },
];

const mockDepartments = [
  { id: 1, name: 'Главный офис' },
];

describe('EmployeeList', () => {
  beforeEach(() => {
    vi.clearAllMocks();
    mockAxios.get.mockImplementation((url: string) => {
      if (url === '/employees') return Promise.resolve({ data: { items: mockEmployees } });
      if (url === '/departments') return Promise.resolve({ data: mockDepartments });
      return Promise.resolve({ data: [] });
    });
  });

  it('shows_loading_spinner_initially', () => {
    mockAxios.get.mockReturnValue(new Promise(() => {}));
    renderWithProviders(<EmployeeList />);
    expect(screen.getByRole('progressbar')).toBeInTheDocument();
  });

  it('renders_create_button', async () => {
    renderWithProviders(<EmployeeList />);
    await waitFor(() => {
      expect(screen.getByTestId('employee-create-btn')).toBeInTheDocument();
    });
  });

  it('renders_search_input', async () => {
    renderWithProviders(<EmployeeList />);
    await waitFor(() => {
      expect(screen.getByTestId('employee-search-input')).toBeInTheDocument();
    });
  });

  it('renders_data_grid', async () => {
    renderWithProviders(<EmployeeList />);
    await waitFor(() => {
      expect(screen.getByRole('grid')).toBeInTheDocument();
    });
  });

  it('shows_error_on_load_failure', async () => {
    mockAxios.get.mockRejectedValue(new Error('Network error'));
    renderWithProviders(<EmployeeList />);
    await waitFor(() => {
      expect(screen.getByRole('alert')).toBeInTheDocument();
    });
  });
});
