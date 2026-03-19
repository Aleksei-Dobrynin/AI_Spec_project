/**
 * Mock data for Counterparties module (M2) — used while backend is not available.
 * DEV_MODE only.
 */
import type {
  ICptyOrgListDto,
  ICptyOrgDetailDto,
  ICptyPersonListDto,
  ICptyPersonDetailDto,
  ICptyBankAccountDto,
  ILegalFormRef,
  ICurrencyRef,
} from "@/types/models/counterparty";

// ──────────────────────── Reference: Legal Forms ────────────────────────

export const MOCK_LEGAL_FORMS: ILegalFormRef[] = [
  { id: 1, name: "ОсОО", code: "OSOO", isActive: true },
  { id: 2, name: "ОАО", code: "OAO", isActive: true },
  { id: 3, name: "ИП", code: "IP", isActive: true },
  { id: 4, name: "ОсДО", code: "OSDO", isActive: true },
  { id: 5, name: "ОЮЛ", code: "OUL", isActive: true },
];

// ──────────────────────── Reference: Currencies ────────────────────────

export const MOCK_CURRENCIES: ICurrencyRef[] = [
  { id: 1, name: "Кыргызский сом", code: "KGS", symbol: "сом", isActive: true },
  { id: 2, name: "Доллар США", code: "USD", symbol: "$", isActive: true },
  { id: 3, name: "Евро", code: "EUR", symbol: "\u20AC", isActive: true },
];

// ──────────────────────── Organizations (M2.F01, M2.F02) ────────────────────────

export const MOCK_ORG_LIST: ICptyOrgListDto[] = [
  {
    id: 1,
    name: 'ОсОО "БишкекСтройИнвест"',
    shortName: "БишкекСтройИнвест",
    legalFormId: 1,
    legalFormName: "ОсОО",
    inn: "02312200510187",
    okpo: "31295467",
    directorName: "Сатыбалдиев Азамат Кубанычевич",
    phone: "+996 312 65-43-21",
    email: "info@bsi.kg",
    address: "г. Бишкек, ул. Киевская 218, оф. 505",
    isActive: true,
    objectCount: 3,
  },
  {
    id: 2,
    name: 'ОАО "КыргызЦемент"',
    shortName: "КыргызЦемент",
    legalFormId: 2,
    legalFormName: "ОАО",
    inn: "01507200412345",
    okpo: "28173654",
    directorName: "Жолдошев Бакыт Таалайбекович",
    phone: "+996 312 55-00-11",
    email: "sales@kyrgyzcement.kg",
    address: "г. Бишкек, пр. Чуй 115А",
    isActive: true,
    objectCount: 1,
  },
  {
    id: 3,
    name: 'ОсОО "АлаТоо Проект"',
    shortName: "АлаТоо Проект",
    legalFormId: 1,
    legalFormName: "ОсОО",
    inn: "02312200698712",
    okpo: "45982301",
    directorName: "Маматова Айгуль Советовна",
    phone: "+996 555 12-34-56",
    email: "info@alatoo-project.kg",
    address: "г. Бишкек, ул. Токтогула 92, оф. 210",
    isActive: true,
    objectCount: 2,
  },
  {
    id: 4,
    name: 'ИП "Касымов С.Д."',
    shortName: "Касымов С.Д.",
    legalFormId: 3,
    legalFormName: "ИП",
    inn: "22201198800451",
    okpo: "67120345",
    directorName: "Касымов Сыргак Джумабекович",
    phone: "+996 700 98-76-54",
    email: "kasymov.sd@mail.kg",
    address: "г. Бишкек, ул. Жибек Жолу 45",
    isActive: true,
    objectCount: 0,
  },
  {
    id: 5,
    name: 'ОсОО "МегаСтрой Плюс"',
    shortName: "МегаСтрой Плюс",
    legalFormId: 1,
    legalFormName: "ОсОО",
    inn: "02312200754321",
    okpo: "51038274",
    directorName: "Орозбаев Нурлан Кенжебекович",
    phone: "+996 312 90-10-20",
    email: "megastroy@inbox.kg",
    address: "г. Бишкек, ул. Ахунбаева 67А",
    isActive: true,
    objectCount: 0,
  },
  {
    id: 6,
    name: 'ОсДО "СтройСервис Комплект"',
    shortName: "СтройСервис",
    legalFormId: 4,
    legalFormName: "ОсДО",
    inn: "02312200823190",
    okpo: "38745120",
    directorName: "Абдыкалыков Эрмек Талантович",
    phone: "+996 312 34-56-78",
    email: "ssk@stroyservice.kg",
    address: "г. Бишкек, ул. Манаса 40",
    isActive: true,
    objectCount: 1,
  },
];

// ──────────────────────── Persons (M2.F01, M2.F03) ────────────────────────

export const MOCK_PERSON_LIST: ICptyPersonListDto[] = [
  {
    id: 1,
    lastName: "Исакова",
    firstName: "Дамира",
    middleName: "Маратовна",
    inn: "12345678901234",
    phone: "+996 555 11-22-33",
    email: "d.isakova@mail.kg",
    birthDate: "1985-04-15",
    address: "г. Бишкек, мкр. Аламедин-1, д. 34, кв. 12",
    objectCount: 2,
  },
  {
    id: 2,
    lastName: "Тургунбаев",
    firstName: "Алмаз",
    middleName: "Бакирович",
    inn: "23456789012345",
    phone: "+996 700 44-55-66",
    email: "a.turgunbaev@gmail.com",
    birthDate: "1978-11-03",
    address: "г. Бишкек, ул. Московская 187, кв. 5",
    objectCount: 1,
  },
  {
    id: 3,
    lastName: "Жумабекова",
    firstName: "Нургуль",
    middleName: "Кайратовна",
    inn: "34567890123456",
    phone: "+996 550 77-88-99",
    email: "n.jumabekova@inbox.kg",
    birthDate: "1992-07-22",
    address: "г. Бишкек, ул. Боконбаева 55",
    objectCount: 0,
  },
  {
    id: 4,
    lastName: "Петров",
    firstName: "Сергей",
    middleName: "Иванович",
    inn: "45678901234567",
    phone: "+996 770 10-20-30",
    email: "s.petrov@bk.ru",
    birthDate: "1970-01-30",
    address: "г. Бишкек, мкр. Джал, д. 10, кв. 78",
    objectCount: 1,
  },
  {
    id: 5,
    lastName: "Асанова",
    firstName: "Айжан",
    middleName: "",
    inn: "56789012345678",
    phone: "+996 556 40-50-60",
    email: "",
    birthDate: "1995-12-10",
    address: "г. Бишкек, ул. Ибраимова 44",
    objectCount: 0,
  },
];

// ──────────────────────── Bank Accounts ────────────────────────

export const MOCK_BANK_ACCOUNTS: ICptyBankAccountDto[] = [
  {
    id: 1,
    bankName: 'ОАО "РСК Банк"',
    bankAccount: "1280001234567890",
    bik: "128001",
    currencyId: 1,
    currencyName: "Кыргызский сом",
    currencyCode: "KGS",
    isPrimary: true,
    isActive: true,
  },
  {
    id: 2,
    bankName: 'ОАО "Оптима Банк"',
    bankAccount: "1280009876543210",
    bik: "128009",
    currencyId: 2,
    currencyName: "Доллар США",
    currencyCode: "USD",
    isPrimary: false,
    isActive: true,
  },
];

// ──────────────────────── Detail objects (for modal pre-fill) ────────────────────────

export const MOCK_ORG_DETAILS: Record<number, ICptyOrgDetailDto> = {
  1: {
    id: 1,
    name: 'ОсОО "БишкекСтройИнвест"',
    shortName: "БишкекСтройИнвест",
    legalFormId: 1,
    legalFormName: "ОсОО",
    inn: "02312200510187",
    okpo: "31295467",
    directorName: "Сатыбалдиев Азамат Кубанычевич",
    address: "г. Бишкек, ул. Киевская 218, оф. 505",
    phone: "+996 312 65-43-21",
    email: "info@bsi.kg",
    isActive: true,
    bankAccounts: [
      {
        id: 1,
        bankName: 'ОАО "РСК Банк"',
        bankAccount: "1280001234567890",
        bik: "128001",
        currencyId: 1,
        currencyName: "Кыргызский сом",
        currencyCode: "KGS",
        isPrimary: true,
        isActive: true,
      },
      {
        id: 2,
        bankName: 'ОАО "Оптима Банк"',
        bankAccount: "1280009876543210",
        bik: "128009",
        currencyId: 2,
        currencyName: "Доллар США",
        currencyCode: "USD",
        isPrimary: false,
        isActive: true,
      },
    ],
  },
};

export const MOCK_PERSON_DETAILS: Record<number, ICptyPersonDetailDto> = {
  1: {
    id: 1,
    lastName: "Исакова",
    firstName: "Дамира",
    middleName: "Маратовна",
    patronymicVariant: "",
    birthDate: "1985-04-15",
    passportId: "AN 1234567",
    passportIssuedBy: "МКК-50 г. Бишкек",
    passportIssuedDate: "2015-06-20",
    inn: "12345678901234",
    phone: "+996 555 11-22-33",
    email: "d.isakova@mail.kg",
    address: "г. Бишкек, мкр. Аламедин-1, д. 34, кв. 12",
  },
};
