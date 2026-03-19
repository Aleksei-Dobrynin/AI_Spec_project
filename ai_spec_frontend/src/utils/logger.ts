import * as Sentry from "@sentry/react";

class Logger {
  private static instance: Logger;

  static getInstance(): Logger {
    if (!Logger.instance) {
      Logger.instance = new Logger();
    }
    return Logger.instance;
  }

  info(message: string, context?: Record<string, unknown>) {
    console.info(`[INFO] ${message}`, context);
    this.sendToLoki("info", message, context);
  }

  warn(message: string, context?: Record<string, unknown>) {
    console.warn(`[WARN] ${message}`, context);
    this.sendToLoki("warn", message, context);
  }

  error(message: string, error?: Error, context?: Record<string, unknown>) {
    console.error(`[ERROR] ${message}`, error, context);
    Sentry.captureException(error || new Error(message));
    this.sendToLoki("error", message, { ...context, stack: error?.stack });
  }

  private async sendToLoki(
    _level: string,
    _message: string,
    _context?: Record<string, unknown>,
  ) {
    // TODO: POST to Grafana Loki endpoint when configured
    // const lokiUrl = import.meta.env.VITE_GRAFANA_LOKI_URL;
  }
}

export const logger = Logger.getInstance();
