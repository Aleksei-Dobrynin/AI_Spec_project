import { renderWithProviders, screen } from '@/__tests__/utils/renderWithProviders';
import { Ava } from '@/components/common/Ava';

describe('Ava', () => {
  it('renders_initials_when_no_image', () => {
    renderWithProviders(<Ava name="Иванов Пётр" />);
    expect(screen.getByText('ИП')).toBeInTheDocument();
  });

  it('renders_single_initial_for_single_name', () => {
    renderWithProviders(<Ava name="Admin" />);
    expect(screen.getByText('A')).toBeInTheDocument();
  });

  it('renders_image_when_avatarUrl_provided', () => {
    renderWithProviders(<Ava name="Иванов Пётр" avatarUrl="/avatar.jpg" />);
    const img = screen.getByRole('img');
    expect(img).toHaveAttribute('src', '/avatar.jpg');
  });

  it('uses_employee_data_for_display', () => {
    const employee = { firstName: 'Пётр', lastName: 'Иванов', avatarUrl: undefined } as never;
    renderWithProviders(<Ava employee={employee} />);
    expect(screen.getByText('ИП')).toBeInTheDocument();
  });

  it('renders_question_mark_for_empty_name', () => {
    renderWithProviders(<Ava name="" />);
    expect(screen.getByText('?')).toBeInTheDocument();
  });
});
