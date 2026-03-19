import { describe, it, expect, vi, beforeEach } from 'vitest';
import { renderHook } from '@testing-library/react';
import React from 'react';
import { ThemeProvider } from '@mui/material/styles';
import { getTheme } from '@/styles/theme';
import { useBreakpoint } from '@/hooks/useBreakpoint';

// ---------------------------------------------------------------------------
// Helper: creates a wrapper with MUI ThemeProvider
// ---------------------------------------------------------------------------
function createWrapper() {
  const theme = getTheme('light');
  return function Wrapper({ children }: { children: React.ReactNode }) {
    return React.createElement(ThemeProvider, { theme }, children);
  };
}

describe('useBreakpoint', () => {
  beforeEach(() => {
    // Reset matchMedia mock — the setup.ts provides a default that returns
    // matches: false for all queries.
    vi.mocked(window.matchMedia).mockImplementation((query: string) => ({
      matches: false,
      media: query,
      onchange: null,
      addListener: vi.fn(),
      removeListener: vi.fn(),
      addEventListener: vi.fn(),
      removeEventListener: vi.fn(),
      dispatchEvent: vi.fn(),
    }));
  });

  it('returns desktop=false, mobile=false, tablet=false when matchMedia returns false for all', () => {
    const { result } = renderHook(() => useBreakpoint(), {
      wrapper: createWrapper(),
    });

    // With matchMedia returning false for all queries:
    // - isMobile (down("md") / max-width ~899px) = false
    // - isTablet (between("md","lg") / min-width 900 AND max-width 1199) = false
    // - isDesktop (up("lg") / min-width 1200) = false
    expect(result.current.isMobile).toBe(false);
    expect(result.current.isTablet).toBe(false);
    expect(result.current.isDesktop).toBe(false);
  });

  it('returns isMobile=true when matchMedia matches mobile query', () => {
    vi.mocked(window.matchMedia).mockImplementation((query: string) => ({
      matches: query.includes('max-width') && !query.includes('min-width'),
      media: query,
      onchange: null,
      addListener: vi.fn(),
      removeListener: vi.fn(),
      addEventListener: vi.fn(),
      removeEventListener: vi.fn(),
      dispatchEvent: vi.fn(),
    }));

    const { result } = renderHook(() => useBreakpoint(), {
      wrapper: createWrapper(),
    });

    expect(result.current.isMobile).toBe(true);
  });

  it('returns isDesktop=true when matchMedia matches desktop query', () => {
    vi.mocked(window.matchMedia).mockImplementation((query: string) => ({
      // MUI up("lg") produces a query with min-width: 1200px (no max-width)
      matches: query.includes('min-width') && !query.includes('max-width'),
      media: query,
      onchange: null,
      addListener: vi.fn(),
      removeListener: vi.fn(),
      addEventListener: vi.fn(),
      removeEventListener: vi.fn(),
      dispatchEvent: vi.fn(),
    }));

    const { result } = renderHook(() => useBreakpoint(), {
      wrapper: createWrapper(),
    });

    expect(result.current.isDesktop).toBe(true);
  });
});
