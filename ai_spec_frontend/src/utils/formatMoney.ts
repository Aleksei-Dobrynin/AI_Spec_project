import i18n from "@/i18n";

/**
 * Formats a number as money with locale-aware currency suffix.
 * RU: "1 500 000 сом"
 * EN: "1 500 000 KGS"
 */
export function formatMoney(value: number | null | undefined): string {
  const suffix = i18n.t("currency.suffix");
  if (value == null) return `0 ${suffix}`;
  const formatted = Math.round(value)
    .toString()
    .replace(/\B(?=(\d{3})+(?!\d))/g, " ");
  return `${formatted} ${suffix}`;
}
