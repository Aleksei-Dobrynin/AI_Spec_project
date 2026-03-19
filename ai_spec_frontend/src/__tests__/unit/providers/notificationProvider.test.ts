import { describe, it, expect, vi, beforeEach } from 'vitest';
import { notificationProvider } from '@/providers/notificationProvider';

describe('notificationProvider', () => {
  beforeEach(() => {
    vi.restoreAllMocks();
  });

  // =========================================================================
  // open
  // =========================================================================
  describe('open', () => {
    it('dispatches a CustomEvent "refine-notification"', () => {
      const dispatchSpy = vi.spyOn(window, 'dispatchEvent');

      notificationProvider.open({
        message: 'Запись сохранена',
        type: 'success',
      });

      expect(dispatchSpy).toHaveBeenCalledTimes(1);
      const event = dispatchSpy.mock.calls[0]![0] as CustomEvent;
      expect(event.type).toBe('refine-notification');
    });

    it('includes message, type, and description in event detail', () => {
      const dispatchSpy = vi.spyOn(window, 'dispatchEvent');

      notificationProvider.open({
        message: 'Ошибка при сохранении',
        type: 'error',
        description: 'Проверьте обязательные поля',
      });

      const event = dispatchSpy.mock.calls[0]![0] as CustomEvent;
      expect(event.detail).toEqual({
        message: 'Ошибка при сохранении',
        type: 'error',
        description: 'Проверьте обязательные поля',
      });
    });
  });

  // =========================================================================
  // close
  // =========================================================================
  describe('close', () => {
    it('is a no-op and does not throw', () => {
      expect(() => notificationProvider.close('some-key')).not.toThrow();
    });
  });
});
