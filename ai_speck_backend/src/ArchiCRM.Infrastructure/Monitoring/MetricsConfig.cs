using Prometheus;

namespace ArchiCRM.Infrastructure.Monitoring;

public static class MetricsConfig
{
    public static readonly Counter RequestCounter = Metrics.CreateCounter(
        "archcrm_http_requests_total",
        "Total HTTP requests",
        new CounterConfiguration
        {
            LabelNames = new[] { "method", "endpoint", "status" }
        });

    public static readonly Histogram RequestDuration = Metrics.CreateHistogram(
        "archcrm_http_request_duration_seconds",
        "Request duration in seconds",
        new HistogramConfiguration
        {
            LabelNames = new[] { "method", "endpoint" },
            Buckets = new[] { 0.005, 0.01, 0.025, 0.05, 0.1, 0.25, 0.5, 1, 2.5, 5, 10 }
        });
}
