import { formatMoney } from '@/utils/formatMoney';
import i18n from '@/i18n';

describe('formatMoney', () => {
  beforeEach(async () => {
    // Ensure Russian locale for consistent suffix
    await i18n.changeLanguage('ru');
  });

  it('returns "0 сом" for null', () => {
    expect(formatMoney(null)).toBe('0 сом');
  });

  it('returns "0 сом" for undefined', () => {
    expect(formatMoney(undefined)).toBe('0 сом');
  });

  it('returns "0 сом" for 0', () => {
    expect(formatMoney(0)).toBe('0 сом');
  });

  it('formats 1500000 with space-separated thousands', () => {
    expect(formatMoney(1500000)).toBe('1 500 000 сом');
  });

  it('applies Math.round for decimal values', () => {
    expect(formatMoney(1234.56)).toBe('1 235 сом');
    expect(formatMoney(1234.49)).toBe('1 234 сом');
    expect(formatMoney(99.5)).toBe('100 сом');
  });

  it('handles negative values', () => {
    expect(formatMoney(-500)).toBe('-500 сом');
    expect(formatMoney(-1500000)).toBe('-1 500 000 сом');
  });

  it('uses "KGS" suffix in English locale', async () => {
    await i18n.changeLanguage('en');

    expect(formatMoney(1000)).toBe('1 000 KGS');
  });
});
