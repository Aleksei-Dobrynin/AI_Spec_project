import * as Sentry from '@sentry/react';
import { logger } from '@/utils/logger';

// Note: @sentry/react is already mocked globally in setup.ts

describe('Logger', () => {
  beforeEach(() => {
    vi.clearAllMocks();
  });

  // -----------------------------------------------------------------------
  // Singleton
  // -----------------------------------------------------------------------
  describe('singleton', () => {
    it('Logger.getInstance returns the same instance every time', async () => {
      // The exported `logger` is Logger.getInstance().
      // Re-importing the module should yield the same reference (singleton).
      const mod = await import('@/utils/logger');
      expect(logger).toBe(mod.logger);
    });
  });

  // -----------------------------------------------------------------------
  // info
  // -----------------------------------------------------------------------
  describe('info', () => {
    it('calls console.info with formatted message and context', () => {
      const spy = vi.spyOn(console, 'info').mockImplementation(() => {});

      logger.info('Test info message', { key: 'value' });

      expect(spy).toHaveBeenCalledWith('[INFO] Test info message', { key: 'value' });

      spy.mockRestore();
    });
  });

  // -----------------------------------------------------------------------
  // warn
  // -----------------------------------------------------------------------
  describe('warn', () => {
    it('calls console.warn with formatted message and context', () => {
      const spy = vi.spyOn(console, 'warn').mockImplementation(() => {});

      logger.warn('Test warning', { detail: 123 });

      expect(spy).toHaveBeenCalledWith('[WARN] Test warning', { detail: 123 });

      spy.mockRestore();
    });
  });

  // -----------------------------------------------------------------------
  // error
  // -----------------------------------------------------------------------
  describe('error', () => {
    it('calls console.error with formatted message, error, and context', () => {
      const spy = vi.spyOn(console, 'error').mockImplementation(() => {});
      const testError = new Error('Something went wrong');

      logger.error('Test error', testError, { context: 'test' });

      expect(spy).toHaveBeenCalledWith('[ERROR] Test error', testError, { context: 'test' });

      spy.mockRestore();
    });

    it('calls Sentry.captureException with the provided error', () => {
      vi.spyOn(console, 'error').mockImplementation(() => {});
      const testError = new Error('Sentry test');

      logger.error('Sentry capture test', testError);

      expect(Sentry.captureException).toHaveBeenCalledWith(testError);

      vi.restoreAllMocks();
    });

    it('calls Sentry.captureException with a new Error when no error object is provided', () => {
      vi.spyOn(console, 'error').mockImplementation(() => {});

      logger.error('No error object');

      // When error param is undefined, logger creates new Error(message)
      expect(Sentry.captureException).toHaveBeenCalledWith(
        expect.objectContaining({ message: 'No error object' }),
      );

      vi.restoreAllMocks();
    });
  });
});
