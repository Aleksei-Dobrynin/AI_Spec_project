/**
 * Mock data for Organization module (M8) — used while backend is not available.
 * DEV_MODE only.
 */
import type {
  ICompany,
  IBankAccount,
  IDepartmentNode,
  IEmployeeFull,
} from "@/types/models/organization";

// ──────────────────────── Company (M8.F03) ────────────────────────

export const MOCK_COMPANY: ICompany = {
  id: 1,
  name: 'ОсОО "АрхиСтрой Бишкек"',
  shortName: "АрхиСтрой",
  legalFormId: 1,
  legalFormName: "ОсОО",
  inn: "02312200510187",
  okpo: "31295467",
  address: "г. Бишкек, ул. Токтогула 125, оф. 301",
  headOfOrgId: 1,
  headOfOrgName: "Асанов Бакыт Маратович",
  phone: "+996 312 90-12-34",
  email: "info@archistroy.kg",
};

export const MOCK_BANK_ACCOUNTS: IBankAccount[] = [
  {
    id: 1,
    bankName: 'ОАО "РСК Банк"',
    bankAccount: "1280001234567890",
    bik: "128001",
    currencyId: 1,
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
    currencyCode: "USD",
    isPrimary: false,
    isActive: true,
  },
];

// ──────────────────────── Departments (M8.F04) ────────────────────────

export const MOCK_DEPARTMENTS: IDepartmentNode[] = [
  {
    id: 1,
    name: "Руководство",
    code: "MGT",
    parentId: null,
    headEmployeeId: 1,
    headEmployeeName: "Асанов Б.М.",
    employeeCount: 3,
    children: [
      {
        id: 2,
        name: "Проектный отдел",
        code: "PRJ",
        parentId: 1,
        headEmployeeId: 2,
        headEmployeeName: "Иванов А.С.",
        employeeCount: 8,
        children: [
          {
            id: 5,
            name: "Группа архитектуры",
            code: "ARCH",
            parentId: 2,
            headEmployeeId: 5,
            headEmployeeName: "Козлова Е.В.",
            employeeCount: 4,
            children: [],
          },
          {
            id: 6,
            name: "Группа конструктива",
            code: "STRUCT",
            parentId: 2,
            headEmployeeId: 6,
            headEmployeeName: "Сидоров К.Н.",
            employeeCount: 3,
            children: [],
          },
        ],
      },
      {
        id: 3,
        name: "Отдел продаж",
        code: "SALES",
        parentId: 1,
        headEmployeeId: 3,
        headEmployeeName: "Петров П.И.",
        employeeCount: 5,
        children: [],
      },
      {
        id: 4,
        name: "Бухгалтерия и финансы",
        code: "FIN",
        parentId: 1,
        headEmployeeId: 4,
        headEmployeeName: "Ким Н.А.",
        employeeCount: 4,
        children: [],
      },
    ],
  },
];

// ──────────────────────── Employees (M8.F01, M8.F02) ────────────────────────

export const MOCK_EMPLOYEES: IEmployeeFull[] = [
  {
    id: 1,
    firstName: "Бакыт",
    lastName: "Асанов",
    middleName: "Маратович",
    position: "Генеральный директор",
    positionId: 1,
    email: "b.asanov@archistroy.kg",
    phone: "+996 555 10-10-10",
    departmentId: 1,
    departmentName: "Руководство",
    hireDate: "2018-03-15",
    isActive: true,
    specializations: [],
  },
  {
    id: 2,
    firstName: "Алексей",
    lastName: "Иванов",
    middleName: "Сергеевич",
    position: "Главный архитектор",
    positionId: 2,
    email: "a.ivanov@archistroy.kg",
    phone: "+996 555 20-20-20",
    departmentId: 2,
    departmentName: "Проектный отдел",
    hireDate: "2019-06-01",
    isActive: true,
    specializations: [
      {
        id: 1,
        name: "Архитектурное проектирование",
        code: "АР",
        certificateNumber: "АП-2023-0451",
        certificateIssued: "2023-01-15",
        certificateExpires: "2028-01-15",
      },
      {
        id: 2,
        name: "Градостроительство",
        code: "ГС",
        certificateNumber: "ГС-2022-1102",
        certificateIssued: "2022-06-10",
        certificateExpires: "2027-06-10",
      },
    ],
  },
  {
    id: 3,
    firstName: "Павел",
    lastName: "Петров",
    middleName: "Игоревич",
    position: "Менеджер проектов",
    positionId: 5,
    email: "p.petrov@archistroy.kg",
    phone: "+996 555 30-30-30",
    departmentId: 3,
    departmentName: "Отдел продаж",
    hireDate: "2020-01-10",
    isActive: true,
    specializations: [],
  },
  {
    id: 4,
    firstName: "Наталья",
    lastName: "Ким",
    middleName: "Александровна",
    position: "Главный бухгалтер",
    positionId: 7,
    email: "n.kim@archistroy.kg",
    phone: "+996 555 40-40-40",
    departmentId: 4,
    departmentName: "Бухгалтерия и финансы",
    hireDate: "2018-05-20",
    isActive: true,
    specializations: [],
  },
  {
    id: 5,
    firstName: "Елена",
    lastName: "Козлова",
    middleName: "Викторовна",
    position: "Ведущий архитектор",
    positionId: 3,
    email: "e.kozlova@archistroy.kg",
    phone: "+996 555 50-50-50",
    departmentId: 5,
    departmentName: "Группа архитектуры",
    hireDate: "2020-09-01",
    isActive: true,
    specializations: [
      {
        id: 3,
        name: "Архитектурное проектирование",
        code: "АР",
        certificateNumber: "АП-2024-0812",
        certificateIssued: "2024-03-01",
        certificateExpires: "2029-03-01",
      },
    ],
  },
  {
    id: 6,
    firstName: "Константин",
    lastName: "Сидоров",
    middleName: "Николаевич",
    position: "Ведущий конструктор",
    positionId: 4,
    email: "k.sidorov@archistroy.kg",
    phone: "+996 555 60-60-60",
    departmentId: 6,
    departmentName: "Группа конструктива",
    hireDate: "2019-11-15",
    isActive: true,
    specializations: [
      {
        id: 4,
        name: "Проектирование конструкций",
        code: "ПК",
        certificateNumber: "ПК-2023-0299",
        certificateIssued: "2023-07-20",
        certificateExpires: "2028-07-20",
      },
    ],
  },
  {
    id: 7,
    firstName: "Айгуль",
    lastName: "Токтобаева",
    position: "Архитектор",
    positionId: 3,
    email: "a.toktobaeva@archistroy.kg",
    phone: "+996 555 70-70-70",
    departmentId: 5,
    departmentName: "Группа архитектуры",
    hireDate: "2022-02-14",
    isActive: true,
    specializations: [],
  },
  {
    id: 8,
    firstName: "Дмитрий",
    lastName: "Орлов",
    position: "Инженер-конструктор",
    positionId: 4,
    email: "d.orlov@archistroy.kg",
    phone: "+996 555 80-80-80",
    departmentId: 6,
    departmentName: "Группа конструктива",
    hireDate: "2021-08-01",
    isActive: false,
    dismissDate: "2025-12-31",
    specializations: [],
  },
];

/** Flat list of departments for selects */
export const MOCK_DEPARTMENTS_FLAT = [
  { id: 1, name: "Руководство", code: "MGT" },
  { id: 2, name: "Проектный отдел", code: "PRJ" },
  { id: 3, name: "Отдел продаж", code: "SALES" },
  { id: 4, name: "Бухгалтерия и финансы", code: "FIN" },
  { id: 5, name: "Группа архитектуры", code: "ARCH" },
  { id: 6, name: "Группа конструктива", code: "STRUCT" },
];

/** Available specializations reference */
export const MOCK_SPECIALIZATIONS_REF = [
  { id: 1, name: "Архитектурное проектирование" },
  { id: 2, name: "Градостроительство" },
  { id: 3, name: "Проектирование конструкций" },
  { id: 4, name: "Инженерные сети" },
  { id: 5, name: "Ландшафтный дизайн" },
];

/** Positions reference (справочник должностей) */
export const MOCK_POSITIONS_REF: string[] = [
  "Генеральный директор",
  "Главный архитектор",
  "Ведущий архитектор",
  "Архитектор",
  "Главный конструктор",
  "Ведущий конструктор",
  "Инженер-конструктор",
  "Менеджер проектов",
  "Главный бухгалтер",
  "Бухгалтер",
  "Офис-менеджер",
  "Менеджер по продажам",
  "Инженер ОВиК",
  "Инженер ВК",
  "Инженер ЭОМ",
  "Ландшафтный дизайнер",
];

/** Mock employee lookup data */
export const MOCK_EMPLOYEE_LOOKUP = [
  { id: 1, label: "Асанов Бакыт Маратович", position: "Генеральный директор", departmentName: "Руководство" },
  { id: 2, label: "Иванов Алексей Сергеевич", position: "Главный архитектор", departmentName: "Проектный отдел" },
  { id: 3, label: "Петров Павел Игоревич", position: "Менеджер проектов", departmentName: "Отдел продаж" },
];

/** Mock users for login uniqueness check */
export const MOCK_USERS_LOGINS: string[] = [
  "admin",
  "a.ivanov",
  "p.petrov",
];
