/** Object lifecycle statuses */
export enum ObjectStatus {
  New = "new",
  Active = "active",
  Paused = "paused",
  Completed = "completed",
  Archived = "archived",
}

/** Contract types */
export enum ContractType {
  Service = "service",
  Subcontract = "subcontract",
  Supply = "supply",
}

/** Contract statuses */
export enum ContractStatus {
  Draft = "draft",
  Active = "active",
  Completed = "completed",
  Terminated = "terminated",
}

/** Task priorities */
export enum TaskPriority {
  Low = "low",
  Medium = "medium",
  High = "high",
  Critical = "critical",
}

/** Task statuses */
export enum TaskStatus {
  New = "new",
  InProgress = "in_progress",
  Review = "review",
  Done = "done",
  Cancelled = "cancelled",
}

/** Stage item statuses */
export enum StageStatus {
  NotStarted = "not_started",
  InProgress = "in_progress",
  Review = "review",
  Approved = "approved",
}

/** Payment status */
export enum PaymentStatus {
  Pending = "pending",
  Partial = "partial",
  Paid = "paid",
  Overdue = "overdue",
}

/** User roles */
export enum UserRole {
  Admin = "admin",
  Manager = "manager",
  Architect = "architect",
  Office = "office",
  Sales = "sales",
}
