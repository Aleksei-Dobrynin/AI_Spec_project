import { renderWithProviders, screen } from '@/__tests__/utils/renderWithProviders';
import { ArchiLogo } from '@/components/common/ArchiLogo';

describe('ArchiLogo', () => {
  it('renders_SVG_element', () => {
    const { container } = renderWithProviders(<ArchiLogo />);
    expect(container.querySelector('svg')).toBeInTheDocument();
  });

  it('renders_text_by_default', () => {
    renderWithProviders(<ArchiLogo />);
    expect(screen.getByText('ArchiCRM')).toBeInTheDocument();
  });

  it('hides_text_when_showText_false', () => {
    renderWithProviders(<ArchiLogo showText={false} />);
    expect(screen.queryByText('ArchiCRM')).not.toBeInTheDocument();
  });

  it('applies_custom_size_to_SVG', () => {
    const { container } = renderWithProviders(<ArchiLogo size={64} />);
    const svg = container.querySelector('svg');
    expect(svg).toHaveAttribute('width', '64');
    expect(svg).toHaveAttribute('height', '64');
  });
});
