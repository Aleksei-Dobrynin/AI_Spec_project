import dayjs from "dayjs";
import i18n from "@/i18n";

/**
 * Formats a date string or Date object using locale-aware format.
 * RU: DD.MM.YYYY
 * EN: MM/DD/YYYY
 */
export function formatDate(value: string | Date | null | undefined): string {
  if (!value) return "";
  const format = i18n.language.startsWith("ru") ? "DD.MM.YYYY" : "MM/DD/YYYY";
  return dayjs(value).format(format);
}

/**
 * Formats a date string or Date object using locale-aware format with time.
 * RU: DD.MM.YYYY HH:mm
 * EN: MM/DD/YYYY HH:mm
 */
export function formatDateTime(value: string | Date | null | undefined): string {
  if (!value) return "";
  const format = i18n.language.startsWith("ru") ? "DD.MM.YYYY HH:mm" : "MM/DD/YYYY HH:mm";
  return dayjs(value).format(format);
}
