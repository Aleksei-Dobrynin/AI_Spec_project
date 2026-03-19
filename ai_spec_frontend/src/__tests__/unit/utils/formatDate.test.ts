import { formatDate, formatDateTime } from '@/utils/formatDate';
import i18n from '@/i18n';

describe('formatDate', () => {
  beforeEach(async () => {
    await i18n.changeLanguage('ru');
  });

  it('returns "" for null', () => {
    expect(formatDate(null)).toBe('');
  });

  it('returns "" for undefined', () => {
    expect(formatDate(undefined)).toBe('');
  });

  it('formats a valid date string as "DD.MM.YYYY" in RU locale', () => {
    // 2024-03-15 => 15.03.2024
    expect(formatDate('2024-03-15')).toBe('15.03.2024');
  });

  it('formats a Date object as "DD.MM.YYYY" in RU locale', () => {
    const date = new Date(2024, 0, 5); // January 5, 2024
    expect(formatDate(date)).toBe('05.01.2024');
  });

  it('formats as "MM/DD/YYYY" in EN locale', async () => {
    await i18n.changeLanguage('en');

    expect(formatDate('2024-03-15')).toBe('03/15/2024');
  });

  it('uses dayjs for parsing ISO date strings', () => {
    const result = formatDate('2024-12-31T23:59:59.000Z');
    // dayjs parses ISO strings and formats in local display
    expect(result).toMatch(/\d{2}\.\d{2}\.\d{4}/);
  });
});

describe('formatDateTime', () => {
  beforeEach(async () => {
    await i18n.changeLanguage('ru');
  });

  it('returns "" for null', () => {
    expect(formatDateTime(null)).toBe('');
  });

  it('returns "" for undefined', () => {
    expect(formatDateTime(undefined)).toBe('');
  });

  it('formats a valid datetime as "DD.MM.YYYY HH:mm" in RU locale', () => {
    // Use a fixed datetime string that dayjs will parse consistently
    expect(formatDateTime('2024-03-15T14:30:00')).toBe('15.03.2024 14:30');
  });

  it('formats as "MM/DD/YYYY HH:mm" in EN locale', async () => {
    await i18n.changeLanguage('en');

    expect(formatDateTime('2024-03-15T14:30:00')).toBe('03/15/2024 14:30');
  });
});
