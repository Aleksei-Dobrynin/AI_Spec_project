import { renderWithProviders, screen } from '@/__tests__/utils/renderWithProviders';
import { ReferenceList } from '@/pages/settings/ReferenceList';

describe('ReferenceList', () => {
  beforeEach(() => {
    // ReferenceList uses DEV_MODE with localStorage
    localStorage.removeItem('archcrm_refs');
  });

  it('renders_page_title', () => {
    renderWithProviders(<ReferenceList />);
    // The group nav should be visible
    expect(screen.getByTestId('ref-group-nav')).toBeInTheDocument();
  });

  it('renders_layout_with_left_panel_and_table', () => {
    renderWithProviders(<ReferenceList />);
    expect(screen.getByTestId('ref-layout')).toBeInTheDocument();
  });

  it('renders_add_button', () => {
    renderWithProviders(<ReferenceList />);
    expect(screen.getByTestId('ref-add-btn')).toBeInTheDocument();
  });

  it('renders_search_field', () => {
    renderWithProviders(<ReferenceList />);
    expect(screen.getByTestId('ref-search')).toBeInTheDocument();
  });

  it('renders_seed_data_from_localStorage', () => {
    renderWithProviders(<ReferenceList />);
    // Default selected table is obj_ref_object_type which has seed data
    // Check that at least one row is rendered
    const rows = screen.getAllByTestId(/^ref-row-/);
    expect(rows.length).toBeGreaterThan(0);
  });
});
