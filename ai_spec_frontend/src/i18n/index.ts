import i18n from "i18next";
import { initReactI18next } from "react-i18next";
import LanguageDetector from "i18next-browser-languagedetector";
import dayjs from "dayjs";
import "dayjs/locale/ru";
import "dayjs/locale/en";

import ru from "@/locales/ru/translation.json";
import en from "@/locales/en/translation.json";

const STORAGE_KEY = "archcrm_lang";

i18n
  .use(LanguageDetector)
  .use(initReactI18next)
  .init({
    resources: {
      ru: { translation: ru },
      en: { translation: en },
    },
    fallbackLng: "ru",
    interpolation: { escapeValue: false },
    detection: {
      order: ["localStorage", "navigator"],
      lookupLocalStorage: STORAGE_KEY,
      caches: ["localStorage"],
    },
  });

// Sync dayjs locale with i18next language
const syncDayjsLocale = (lng: string) => {
  dayjs.locale(lng === "ru" ? "ru" : "en");
};

syncDayjsLocale(i18n.language);
i18n.on("languageChanged", syncDayjsLocale);

export default i18n;
