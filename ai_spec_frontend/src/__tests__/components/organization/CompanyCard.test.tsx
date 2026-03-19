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

import { renderWithProviders, screen, waitFor, fireEvent } from '@/__tests__/utils/renderWithProviders';
import { CompanyCard } from '@/pages/organization/CompanyCard';

const mockCompany = {
  id: 1,
  name: 'ОсОО Архитектурная студия',
  shortName: 'АС',
  legalFormName: 'ОсОО',
  inn: '12345678901234',
  okpo: '12345',
  address: 'г. Бишкек, ул. Тестовая 1',
  headOfOrgId: null,
  headOfOrgName: '',
  phone: '+996555123456',
  email: 'info@test.com',
  bankAccounts: [
    { id: 1, bankName: 'РСК Банк', bankAccount: '1234567890', bik: '123456', currencyId: 1, currencyCode: 'KGS', isPrimary: true, isActive: true },
  ],
};

describe('CompanyCard', () => {
  beforeEach(() => {
    vi.clearAllMocks();
    mockAxios.get.mockImplementation((url: string) => {
      if (url === '/company') return Promise.resolve({ data: mockCompany });
      if (url === '/employees/lookup') return Promise.resolve({ data: [] });
      if (url.includes('/refs/')) return Promise.resolve({ data: [{ id: 1, code: 'KGS', name: 'Сом' }] });
      return Promise.resolve({ data: [] });
    });
  });

  it('shows_loading_spinner_initially', () => {
    mockAxios.get.mockReturnValue(new Promise(() => {}));
    renderWithProviders(<CompanyCard />);
    expect(screen.getByRole('progressbar')).toBeInTheDocument();
  });

  it('renders_company_name_after_load', async () => {
    renderWithProviders(<CompanyCard />);
    await waitFor(() => {
      expect(screen.getByText('ОсОО Архитектурная студия')).toBeInTheDocument();
    });
  });

  it('renders_edit_button', async () => {
    renderWithProviders(<CompanyCard />);
    await waitFor(() => {
      expect(screen.getByTestId('company-edit-btn')).toBeInTheDocument();
    });
  });

  it('switches_to_edit_mode_on_click', async () => {
    renderWithProviders(<CompanyCard />);
    await waitFor(() => {
      expect(screen.getByTestId('company-edit-btn')).toBeInTheDocument();
    });
    fireEvent.click(screen.getByTestId('company-edit-btn'));
    expect(screen.getByTestId('company-save-btn')).toBeInTheDocument();
    expect(screen.getByTestId('company-cancel-btn')).toBeInTheDocument();
  });

  it('shows_error_on_load_failure', async () => {
    mockAxios.get.mockRejectedValue(new Error('Network error'));
    renderWithProviders(<CompanyCard />);
    await waitFor(() => {
      expect(screen.getByRole('alert')).toBeInTheDocument();
    });
  });

  it('renders_bank_account_table', async () => {
    renderWithProviders(<CompanyCard />);
    await waitFor(() => {
      expect(screen.getByText('РСК Банк')).toBeInTheDocument();
    });
  });
});
