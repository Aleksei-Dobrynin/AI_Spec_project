import { renderWithProviders, screen, fireEvent } from '@/__tests__/utils/renderWithProviders';
import { ColorPicker } from '@/components/forms/ColorPicker';

describe('ColorPicker', () => {
  it('renders_color_button_with_data_cy', () => {
    renderWithProviders(<ColorPicker value="#ef4444" onChange={vi.fn()} />);
    expect(screen.getByTestId('ref-color-picker-btn')).toBeInTheDocument();
  });

  it('opens_popover_on_click', () => {
    renderWithProviders(<ColorPicker value="#ef4444" onChange={vi.fn()} />);
    fireEvent.click(screen.getByTestId('ref-color-picker-btn'));
    expect(screen.getByTestId('ref-color-picker-grid')).toBeInTheDocument();
  });

  it('does_not_open_when_disabled', () => {
    renderWithProviders(<ColorPicker value="#ef4444" onChange={vi.fn()} disabled />);
    fireEvent.click(screen.getByTestId('ref-color-picker-btn'));
    expect(screen.queryByTestId('ref-color-picker-grid')).not.toBeInTheDocument();
  });

  it('calls_onChange_when_color_selected', () => {
    const onChange = vi.fn();
    renderWithProviders(<ColorPicker value="#ef4444" onChange={onChange} />);
    fireEvent.click(screen.getByTestId('ref-color-picker-btn'));
    // Click the first color swatch in the grid
    const grid = screen.getByTestId('ref-color-picker-grid');
    const firstSwatch = grid.firstElementChild;
    if (firstSwatch) fireEvent.click(firstSwatch);
    expect(onChange).toHaveBeenCalledTimes(1);
  });
});
