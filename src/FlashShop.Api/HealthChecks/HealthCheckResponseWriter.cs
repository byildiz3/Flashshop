using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.Text.Json;

namespace FlashShop.Api.HealthChecks
{
    public class HealthCheckResponseWriter
    {
        public static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        public static Task WriteAsync(HttpContext httpContext,HealthReport report)
        {
            httpContext.Response.ContentType = "application/json";
            var response = new
            {
                status = report.Status.ToString(),
                totalDuration = report.TotalDuration.TotalMilliseconds,
                checks = report.Entries.Select(entry => new
                {
                    name = entry.Key,
                    status = entry.Value.Status.ToString(),
                    durationMs = entry.Value.Duration.TotalMilliseconds,
                    description = entry.Value.Description,
                    data = entry.Value.Data
                })
            };
            return httpContext.Response.WriteAsync(JsonSerializer.Serialize(response, JsonOptions));
        }
    }
}
