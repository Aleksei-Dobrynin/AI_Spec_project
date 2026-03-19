const { mockUseOne, mockAxios } = vi.hoisted(() => ({
  mockUseOne: vi.fn(),
  mockAxios: {
    get: vi.fn(),
    post: vi.fn(),
    put: vi.fn(),
    delete: vi.fn(),
    interceptors: { request: { use: vi.fn() }, response: { use: vi.fn() } },
    defaults: { headers: { common: {} } },
  },
}));

vi.mock('@refinedev/core', () => ({
  useOne: mockUseOne,
}));

vi.mock('@/providers/axiosInstance', () => ({ axiosInstance: mockAxios }));

// Mock useParams to return "new" template
vi.mock('react-router-dom', async () => {
  const actual = await vi.importActual('react-router-dom');
  return {
    ...actual,
    useParams: () => ({ id: undefined }),
  };
});

import { renderWithProviders, screen, waitFor } from '@/__tests__/utils/renderWithProviders';
import { TemplateEdit } from '@/pages/templates/TemplateEdit';

describe('TemplateEdit', () => {
  beforeEach(() => {
    vi.clearAllMocks();
    mockUseOne.mockReturnValue({
      result: { data: null },
      query: { isLoading: false, refetch: vi.fn() },
    });
    mockAxios.get.mockResolvedValue({ data: [] });
  });

  it('renders_in_create_mode', () => {
    renderWithProviders(<TemplateEdit />);
    // Should have the form visible for new template
    expect(screen.getByRole('tablist')).toBeInTheDocument();
  });

  it('renders_tabs_for_stages_and_payments', () => {
    renderWithProviders(<TemplateEdit />);
    const tabs = screen.getAllByRole('tab');
    expect(tabs.length).toBeGreaterThanOrEqual(2);
  });

  it('loads_reference_data_on_mount', async () => {
    renderWithProviders(<TemplateEdit />);
    await waitFor(() => {
      expect(mockAxios.get).toHaveBeenCalled();
    });
  });

  it('renders_back_navigation', () => {
    renderWithProviders(<TemplateEdit />);
    // Breadcrumbs should be present
    expect(screen.getByRole('navigation')).toBeInTheDocument();
  });
});
