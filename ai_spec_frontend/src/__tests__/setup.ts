import '@testing-library/jest-dom';
import { configure } from '@testing-library/react';

// Configure testing-library to use data-cy as the testId attribute
configure({ testIdAttribute: 'data-cy' });

// ---------------------------------------------------------------------------
// Mock @sentry/react globally — prevents Sentry from initialising in tests
// ---------------------------------------------------------------------------
vi.mock('@sentry/react', () => ({
  init: vi.fn(),
  browserTracingIntegration: vi.fn(),
  replayIntegration: vi.fn(),
  captureException: vi.fn(),
  captureMessage: vi.fn(),
  setUser: vi.fn(),
  withScope: vi.fn(),
  ErrorBoundary: ({ children }: { children: React.ReactNode }) => children,
}));

// ---------------------------------------------------------------------------
// Mock window.matchMedia — required by MUI responsive components
// ---------------------------------------------------------------------------
Object.defineProperty(window, 'matchMedia', {
  writable: true,
  value: vi.fn().mockImplementation((query: string) => ({
    matches: false,
    media: query,
    onchange: null,
    addListener: vi.fn(), // deprecated but MUI may still call it
    removeListener: vi.fn(), // deprecated but MUI may still call it
    addEventListener: vi.fn(),
    removeEventListener: vi.fn(),
    dispatchEvent: vi.fn(),
  })),
});

// ---------------------------------------------------------------------------
// Set default env vars used by the application
// ---------------------------------------------------------------------------
process.env.VITE_API_URL = 'http://localhost:5000/api';

// ---------------------------------------------------------------------------
// Silence localStorage warnings — jsdom provides localStorage by default,
// but we clear it before each test to avoid cross-test leakage.
// ---------------------------------------------------------------------------
beforeEach(() => {
  localStorage.clear();
});
