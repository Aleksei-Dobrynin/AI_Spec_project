/**
 * M4 — Шаблоны услуг (Service Templates)
 * DB: tmpl_service, tmpl_stage_group, tmpl_stage_item, tmpl_required_doc, tmpl_payment_schedule
 */

/** Справочник: тип платежа (fin_ref_schedule_item_type) */
export interface IScheduleItemType {
  id: number;
  name: string;
  code?: string;
}

/** Справочник: режим суммы (fin_ref_amount_mode) — Фикс / Процент */
export interface IAmountMode {
  id: number;
  name: string;
  code?: string;
}

/** Строка шаблона графика платежей */
export interface ITemplatePaymentScheduleItem {
  id?: number;
  itemTypeId: number;
  itemTypeName?: string;
  amountModeId: number;
  amountModeName?: string;
  amountValue: number;
  triggerStageGroupId?: number | null;
  triggerStageItemId?: number | null;
  offsetDaysFromContract?: number | null;
  paymentTermDays: number;
  sortOrder: number;
  description: string;
}

/** Требуемый документ подэтапа */
export interface ITemplateRequiredDoc {
  id?: number;
  docName: string;
  docTypeId: number;
  docTypeName?: string;
  docPurposeId: number;
  docPurposeName?: string;
  authorityId?: number | null;
  authorityName?: string | null;
  isMandatory: boolean;
  hasExpiry: boolean;
  defaultNotifyDays?: number | null;
  sortOrder: number;
}

/** Подэтап шаблона (tmpl_stage_item) */
export interface ITemplateStageItem {
  id?: number;
  name: string;
  code: string;
  plannedDurationDays: number;
  offsetDays: number;
  offsetReference: string;
  specializationId: number;
  specializationName?: string;
  sortOrder: number;
  description: string;
  requiredDocs: ITemplateRequiredDoc[];
}

/** Группа этапов шаблона (tmpl_stage_group) */
export interface ITemplateStageGroup {
  id?: number;
  name: string;
  sortOrder: number;
  description: string;
  stageItems: ITemplateStageItem[];
}

/** Шаблон услуги — список (M4.F01) */
export interface ITemplateListDto {
  id: number;
  name: string;
  code: string;
  contractTypeId: number;
  contractTypeName: string;
  contractTypeColor?: string;
  groupCount: number;
  itemCount: number;
  docCount: number;
  paymentScheduleCount: number;
  isActive: boolean;
}

/** Шаблон услуги — полный (M4.F02, GET /api/templates/{id}) */
export interface ITemplateDetailDto {
  id: number;
  name: string;
  code: string;
  contractTypeId: number;
  contractTypeName: string;
  description: string;
  isActive: boolean;
  sortOrder: number;
  stageGroups: ITemplateStageGroup[];
  paymentSchedule: ITemplatePaymentScheduleItem[];
}

/** DTO для создания/обновления шаблона */
export interface ITemplateSaveDto {
  name: string;
  code: string;
  contractTypeId: number;
  description: string;
  isActive: boolean;
  sortOrder?: number;
  stageGroups: ITemplateStageGroup[];
  paymentSchedule: ITemplatePaymentScheduleItem[];
}
