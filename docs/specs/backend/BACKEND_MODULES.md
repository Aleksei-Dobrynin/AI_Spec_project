# ArchiCRM — Backend: Модули (Monitoring, Audit, Finance)

> **Version:** 2.0
> **Выделено из:** BACKEND_SPEC.md (секции 5–7)
> **Когда читать:** только при работе с мониторингом, аудитом или финансовым модулем

## 5. Monitoring (Grafana Stack)

### 5.1 Serilog → Loki

```csharp
// Infrastructure/Monitoring/SerilogConfig.cs
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .Enrich.WithProperty("Application", "ArchiCRM")
    .Enrich.WithMachineName()
    .WriteTo.Console()
    .WriteTo.GrafanaLoki("http://loki:3100", new[] {
        new LokiLabel { Key = "app", Value = "archcrm-api" }
    })
    .CreateLogger();
```

### 5.2 Prometheus Metrics

```csharp
// Custom metrics
private static readonly Counter RequestCounter = Metrics.CreateCounter(
    "archcrm_http_requests_total", "Total HTTP requests", new[] { "method", "endpoint", "status" });

private static readonly Histogram RequestDuration = Metrics.CreateHistogram(
    "archcrm_http_request_duration_seconds", "Request duration");
```

### 5.3 Docker Compose (monitoring stack)

```yaml
services:
  api:
    build: ./src/ArchiCRM.API
    ports: ["5000:8080"]
    environment:
      - ConnectionStrings__Default=Host=postgres;Database=archcrm;...
  postgres:
    image: postgres:16
    volumes: [pgdata:/var/lib/postgresql/data]
  grafana:
    image: grafana/grafana:latest
    ports: ["3000:3000"]
  loki:
    image: grafana/loki:latest
    ports: ["3100:3100"]
  prometheus:
    image: prom/prometheus:latest
    ports: ["9090:9090"]
```

---

## 6. Audit System

### 6.1 Audit Middleware

Automatically logs all CUD operations:

```csharp
// Middleware/AuditMiddleware.cs
// Intercepts POST, PUT, DELETE requests
// Captures: UserId, Action, TableName, EntityId, OldValues, NewValues, IP, Timestamp
// Writes to sys_audit_log via IAuditService
```

### 6.2 Audit Table

```sql
CREATE TABLE sys_audit_log (
    id              BIGSERIAL PRIMARY KEY,
    user_id         INT REFERENCES auth_user_account(id),
    action          VARCHAR(10) NOT NULL, -- 'create', 'update', 'delete'
    table_name      VARCHAR(100) NOT NULL,
    entity_id       INT NOT NULL,
    old_values      JSONB,
    new_values      JSONB,
    ip_address      VARCHAR(45),
    user_agent      VARCHAR(500),
    created_at      TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE INDEX idx_audit_table ON sys_audit_log(table_name, created_at DESC);
CREATE INDEX idx_audit_user ON sys_audit_log(user_id, created_at DESC);
```

---

## 7. Finance Module — Ledger Pattern

Balances are ALWAYS computed from immutable ledger entries, never stored:

```csharp
// Application/Services/FinanceService.cs
public async Task<ScheduleItemBalance> GetBalance(int scheduleItemId)
{
    // 1. Sum all invoices for this schedule item
    var invoiced = await _repo.SumInvoices(scheduleItemId);
    // 2. Sum all payments for those invoices
    var paid = await _repo.SumPayments(scheduleItemId);
    // 3. Compute status
    var status = paid >= computed ? PaymentStatus.Paid
               : paid > 0 ? PaymentStatus.Partial
               : invoiced > 0 ? PaymentStatus.Invoiced
               : PaymentStatus.Pending;
    
    return new ScheduleItemBalance(computed, invoiced, paid, status);
}
```
