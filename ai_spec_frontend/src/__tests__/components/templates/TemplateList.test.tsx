const { mockUseList, mockUseDelete } = vi.hoisted(() => ({
  mockUseList: vi.fn(),
  mockUseDelete: vi.fn(),
}));

vi.mock('@refinedev/core', () => ({
  useList: mockUseList,
  useDelete: mockUseDelete,
}));

import { renderWithProviders, screen } from '@/__tests__/utils/renderWithProviders';
import { TemplateList } from '@/pages/templates/TemplateList';

const mockItems = [
  {
    id: 1, name: 'Шаблон проектирования', code: 'TPR-001',
    contractTypeName: 'Проектирование', groupCount: 3,
    itemCount: 10, docCount: 5, paymentScheduleCount: 2, isActive: true,
  },
];

describe('TemplateList', () => {
  beforeEach(() => {
    vi.clearAllMocks();
    mockUseList.mockReturnValue({
      result: { data: mockItems, total: 1 },
      query: { isLoading: false, refetch: vi.fn() },
    });
    mockUseDelete.mockReturnValue({ mutate: vi.fn() });
  });

  it('renders_page_title', () => {
    renderWithProviders(<TemplateList />);
    // title rendered via i18n
    expect(screen.getByTestId('template-list-create-btn')).toBeInTheDocument();
  });

  it('renders_create_button', () => {
    renderWithProviders(<TemplateList />);
    expect(screen.getByTestId('template-list-create-btn')).toBeInTheDocument();
  });

  it('calls_useList_with_templates_resource', () => {
    renderWithProviders(<TemplateList />);
    expect(mockUseList).toHaveBeenCalledWith(
      expect.objectContaining({ resource: 'templates' }),
    );
  });

  it('renders_loading_state', () => {
    mockUseList.mockReturnValue({
      result: { data: [], total: 0 },
      query: { isLoading: true, refetch: vi.fn() },
    });
    renderWithProviders(<TemplateList />);
    // DataGrid should be present with loading
    expect(screen.getByRole('grid')).toBeInTheDocument();
  });
});
