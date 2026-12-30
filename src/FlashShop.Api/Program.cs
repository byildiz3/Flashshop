using FlashShop.Api.ExceptionHandling;
using FlashShop.Api.HealthChecks;
using FlashShop.Api.Middleware;
using FlashShop.Api.OpenApi;
using FlashShop.Application;
using FlashShop.Application.Common.Diagnostics;
using FlashShop.Infrastructure;
using FlashShop.Infrastructure.Authentication;
using FlashShop.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Npgsql;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Scalar.AspNetCore;
using Serilog;
using Serilog.Events;
using System.Diagnostics;
using System.Security.Claims;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();
try
{
    var builder = WebApplication.CreateBuilder(args);
    builder.Services.AddSerilog((services, configuration) => configuration
      .ReadFrom.Configuration(builder.Configuration)
      .ReadFrom.Services(services));

    builder.Logging.AddSimpleConsole(options =>
    {
        options.IncludeScopes = true;
        options.TimestampFormat = "HH:mm:ss";
    });

    // Log scope'una TraceId, SpanId ve ParentId'nin eklenmesini garanti et
    builder.Logging.Configure(options =>
        options.ActivityTrackingOptions =
            ActivityTrackingOptions.TraceId |
            ActivityTrackingOptions.SpanId |
            ActivityTrackingOptions.ParentId);
    // Add services to the container.

    builder.Services.AddOpenTelemetry()
        .ConfigureResource(resource => resource
                            .AddService(builder.Configuration["OpenTelemetry:ServiceName"] ?? "Flashshop.Api"))
        .WithTracing(tracing => tracing
                        .AddAspNetCoreInstrumentation(options =>
                        {
                            options.Filter = httpContext => !httpContext.Request.Path.StartsWithSegments("/swagger") && !httpContext.Request.Path.StartsWithSegments("/health");
                            options.RecordException = true;
                        })
                        .AddHttpClientInstrumentation()
                        .AddNpgsql()
                        .AddRedisInstrumentation()
                        .AddSource("MassTransit")
                        .AddSource(FlashShopDiagnostics.ActivitySourceName)
                        .AddOtlpExporter(options =>
                                            options.Endpoint = new Uri(builder.Configuration["OpenTelemetry:OtlpEndpoint"]!)));


    builder.Services.AddControllers();

    // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
    builder.Services.AddOpenApi(options =>
    {
        options.AddDocumentTransformer((document, context, cancellationToken) =>
        {
            document.Info = new Microsoft.OpenApi.OpenApiInfo
            {
                Title = "FlashShop.Api",
                Version = "v1",
                Description = "Yüksek trafikli flash sale senaryosu için e-ticaret backend'i: " +
                          "Redis, PostgreSQL, RabbitMQ (MassTransit), OpenTelemetry"
            };
            return Task.CompletedTask;
        });
        options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
    });
    builder.Services.AddApplication();
    builder.Services.AddInfrastracture(builder.Configuration);
    builder.Services.AddProblemDetails(options =>
    {
        options.CustomizeProblemDetails = context =>
        {
            var httpContext = context.HttpContext;
            context.ProblemDetails.Instance = $"{httpContext.Request.Method} {httpContext.Request.Path} ";
            context.ProblemDetails.Extensions.TryAdd("traceId", Activity.Current?.Id ?? httpContext.TraceIdentifier);
        };
    });
    builder.Services.AddExceptionHandler<ValidationExceptionHandler>();
    builder.Services.AddExceptionHandler<DomainExceptionHandler>();
    builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
    const string FrontendCorsPolicy = "Frontend";
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("Frontend", policy =>
            policy.WithOrigins("http://localhost:5173")
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .WithExposedHeaders("Server-Timing", "X-Cache", "Retry-After"));
    });
    var jwtOptions = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>();
    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwtOptions.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwtOptions.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = jwtOptions.CreateSigningKey(),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromSeconds(30)
                };
            });
    builder.Services.AddAuthorization();
    var app = builder.Build();
    if (app.Configuration.GetValue<bool>("Database:MigrateOnStartup"))
    {
        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        Log.Information("Veritabanı migration uygulanıyor");
        await dbContext.Database.MigrateAsync();
    }
    app.UseSerilogRequestLogging(options =>
    {
        options.GetLevel = (httpContext, elapsedMs, exception) =>
        {
            if (exception is not null || httpContext.Response.StatusCode >= 500)
                return httpContext.Request.Path.StartsWithSegments("/health")
                    ? Serilog.Events.LogEventLevel.Warning : LogEventLevel.Error;

            return httpContext.Request.Path.StartsWithSegments("/health")
            ? LogEventLevel.Verbose : LogEventLevel.Information;
        };
        options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
        {
            // Giriş yapmış kullanıcı varsa ID'sini özet log'a ekle.
            // E-posta DEĞİL, ID: Kişisel veriyi log'a taşımıyoruz.
            var userId = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier)
                         ?? httpContext.User.FindFirstValue("sub");
            if (userId is not null)
                diagnosticContext.Set("UserId", userId);
        };
     
    });

    app.UseExceptionHandler();
    app.UseStatusCodePages();
    app.UseMiddleware<RequestTimingMiddleware>();
    app.UseMiddleware<CacheStatusMiddleware>();

    app.UseCors("Frontend");

    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
        app.MapScalarApiReference(options => options.WithTitle("FlashShop API"));
        app.UseSwaggerUI(options =>options.SwaggerEndpoint("/openapi/v1.json", "FlashShop API v1"));
        await app.Services.InitializeDatabaseAsync();
        await app.Services.VerifyRedisAsync();
        app.MapGet("/", () => Results.Redirect("/swagger"))
       .ExcludeFromDescription();
    }

    app.UseHttpsRedirection();

    app.UseAuthentication();
    app.UseMiddleware<RateLimitMiddleware>();
    app.UseAuthorization();
    app.MapControllers();
    app.MapHealthChecks("/health/live", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
    {
        Predicate = _ => false
    }).AllowAnonymous();
    app.MapHealthChecks("/health/ready", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
    {
        Predicate = check => check.Tags.Contains("ready"),
        ResponseWriter = HealthCheckResponseWriter.WriteAsync
    }).AllowAnonymous();
    app.Run();


}
catch (Exception exception) when (exception is not HostAbortedException)
{ 
    Log.Fatal(exception, "FlashShop.Api başlatılamadı");
}
finally
{ 
    Log.CloseAndFlush();
}
