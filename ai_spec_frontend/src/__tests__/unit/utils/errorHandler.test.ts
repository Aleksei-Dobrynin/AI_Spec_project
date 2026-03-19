import { mapServerErrors } from '@/utils/errorHandler';
import type { UseFormSetError } from 'react-hook-form';

describe('mapServerErrors', () => {
  let setError: ReturnType<typeof vi.fn>;

  beforeEach(() => {
    setError = vi.fn();
  });

  it('maps field errors to setError calls and returns null', () => {
    const error = {
      response: {
        status: 422,
        data: {
          code: 'VALIDATION_ERROR',
          message: 'Validation failed',
          errors: {
            login: ['Логин уже занят'],
            email: ['Некорректный формат email'],
          },
        },
      },
    };

    const result = mapServerErrors(error, setError as unknown as UseFormSetError<any>);

    expect(result).toBeNull();
    expect(setError).toHaveBeenCalledTimes(2);
    expect(setError).toHaveBeenCalledWith('login', {
      type: 'server',
      message: 'Логин уже занят',
    });
    expect(setError).toHaveBeenCalledWith('email', {
      type: 'server',
      message: 'Некорректный формат email',
    });
  });

  it('returns data.message when no field-level errors exist', () => {
    const error = {
      response: {
        status: 400,
        data: {
          code: 'BAD_REQUEST',
          message: 'Неверный запрос',
        },
      },
    };

    const result = mapServerErrors(error, setError as unknown as UseFormSetError<any>);

    expect(result).toBe('Неверный запрос');
    expect(setError).not.toHaveBeenCalled();
  });

  it('returns fallback message when response has no data', () => {
    const error = { response: undefined };

    const result = mapServerErrors(error, setError as unknown as UseFormSetError<any>);

    expect(result).toBe('Ошибка сервера. Попробуйте позже.');
    expect(setError).not.toHaveBeenCalled();
  });

  it('returns fallback message for non-axios error (no response)', () => {
    const error = new Error('Network Error');

    const result = mapServerErrors(error, setError as unknown as UseFormSetError<any>);

    expect(result).toBe('Ошибка сервера. Попробуйте позже.');
    expect(setError).not.toHaveBeenCalled();
  });

  it('returns default save error when data exists but no message or errors', () => {
    const error = {
      response: {
        status: 500,
        data: {
          code: 'INTERNAL_ERROR',
        },
      },
    };

    const result = mapServerErrors(error, setError as unknown as UseFormSetError<any>);

    expect(result).toBe('Ошибка сохранения');
    expect(setError).not.toHaveBeenCalled();
  });
});
