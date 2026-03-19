export interface IReferenceItem {
  id: number;
  name: string;
  code?: string | null;
  color?: string | null;
  sort_order: number;
  is_active: boolean;
}

export interface IReferenceTable {
  key: string;
  label: string;
  hasColor: boolean;
  hasCode: boolean;
}

export interface IReferenceGroup {
  label: string;
  tables: IReferenceTable[];
}

export const REFERENCE_GROUPS: IReferenceGroup[] = [
  {
    label: "refs.groups.organization",
    tables: [
      { key: "org_ref_legal_form", label: "refs.tables.org_ref_legal_form", hasColor: false, hasCode: false },
      { key: "org_ref_position", label: "refs.tables.org_ref_position", hasColor: false, hasCode: false },
      { key: "org_ref_specialization", label: "refs.tables.org_ref_specialization", hasColor: false, hasCode: false },
    ],
  },
  {
    label: "refs.groups.counterparties",
    tables: [
      { key: "cpty_ref_customer_type", label: "refs.tables.cpty_ref_customer_type", hasColor: false, hasCode: false },
    ],
  },
  {
    label: "refs.groups.objects",
    tables: [
      { key: "obj_ref_object_type", label: "refs.tables.obj_ref_object_type", hasColor: true, hasCode: true },
      { key: "obj_ref_object_status", label: "refs.tables.obj_ref_object_status", hasColor: true, hasCode: false },
    ],
  },
  {
    label: "refs.groups.contracts",
    tables: [
      { key: "cont_ref_contract_type", label: "refs.tables.cont_ref_contract_type", hasColor: false, hasCode: true },
      { key: "cont_ref_contract_status", label: "refs.tables.cont_ref_contract_status", hasColor: true, hasCode: false },
      { key: "cont_ref_court", label: "refs.tables.cont_ref_court", hasColor: false, hasCode: false },
      { key: "cont_ref_act_status", label: "refs.tables.cont_ref_act_status", hasColor: true, hasCode: false },
    ],
  },
  {
    label: "refs.groups.execution",
    tables: [
      { key: "exec_ref_stage_status", label: "refs.tables.exec_ref_stage_status", hasColor: true, hasCode: false },
      { key: "exec_ref_doc_type", label: "refs.tables.exec_ref_doc_type", hasColor: false, hasCode: true },
      { key: "exec_ref_doc_status", label: "refs.tables.exec_ref_doc_status", hasColor: true, hasCode: false },
      { key: "exec_ref_doc_purpose", label: "refs.tables.exec_ref_doc_purpose", hasColor: false, hasCode: false },
      { key: "exec_ref_authority", label: "refs.tables.exec_ref_authority", hasColor: false, hasCode: false },
    ],
  },
  {
    label: "refs.groups.finance",
    tables: [
      { key: "fin_ref_currency", label: "refs.tables.fin_ref_currency", hasColor: false, hasCode: true },
      { key: "fin_ref_schedule_item_type", label: "refs.tables.fin_ref_schedule_item_type", hasColor: false, hasCode: false },
      { key: "fin_ref_amount_mode", label: "refs.tables.fin_ref_amount_mode", hasColor: false, hasCode: false },
      { key: "fin_ref_invoice_status", label: "refs.tables.fin_ref_invoice_status", hasColor: true, hasCode: false },
      { key: "fin_ref_payment_method", label: "refs.tables.fin_ref_payment_method", hasColor: false, hasCode: false },
    ],
  },
  {
    label: "refs.groups.tasks",
    tables: [
      { key: "task_ref_task_status", label: "refs.tables.task_ref_task_status", hasColor: true, hasCode: false },
      { key: "task_ref_task_priority", label: "refs.tables.task_ref_task_priority", hasColor: true, hasCode: false },
      { key: "task_ref_meeting_type", label: "refs.tables.task_ref_meeting_type", hasColor: false, hasCode: false },
    ],
  },
  {
    label: "refs.groups.notifications",
    tables: [
      { key: "ntf_ref_event", label: "refs.tables.ntf_ref_event", hasColor: false, hasCode: true },
      { key: "ntf_ref_channel", label: "refs.tables.ntf_ref_channel", hasColor: false, hasCode: true },
      { key: "ntf_ref_priority", label: "refs.tables.ntf_ref_priority", hasColor: true, hasCode: false },
    ],
  },
  {
    label: "refs.groups.files",
    tables: [
      { key: "fs_ref_file_category", label: "refs.tables.fs_ref_file_category", hasColor: false, hasCode: false },
    ],
  },
];
