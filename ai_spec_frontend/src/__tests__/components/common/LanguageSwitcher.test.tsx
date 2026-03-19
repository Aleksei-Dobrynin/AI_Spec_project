import { renderWithProviders, screen, fireEvent } from '@/__tests__/utils/renderWithProviders';
import { LanguageSwitcher } from '@/components/common/LanguageSwitcher';
import i18n from '@/i18n';

describe('LanguageSwitcher', () => {
  afterEach(() => {
    // Reset to RU after each test
    i18n.changeLanguage('ru');
  });

  it('renders_current_language_RU', () => {
    i18n.changeLanguage('ru');
    renderWithProviders(<LanguageSwitcher />);
    expect(screen.getByText('RU')).toBeInTheDocument();
  });

  it('has_data_cy_attribute', () => {
    renderWithProviders(<LanguageSwitcher />);
    expect(screen.getByTestId('header-lang-toggle')).toBeInTheDocument();
  });

  it('toggles_language_on_click', () => {
    i18n.changeLanguage('ru');
    renderWithProviders(<LanguageSwitcher />);
    fireEvent.click(screen.getByText('RU'));
    expect(screen.getByText('EN')).toBeInTheDocument();
  });
});
