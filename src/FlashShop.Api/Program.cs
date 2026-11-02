using FlashShop.Api.ExceptionHandling;
using FlashShop.Api.Middleware;
using FlashShop.Application;
using FlashShop.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddApplication();
builder.Services.AddInfrastracture(builder.Configuration);
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<DomainExceptionHandler>();
const string FrontendCorsPolicy = "Frontend";
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .WithExposedHeaders("Server-Timing", "X-Cache"));
});
var app = builder.Build();
app.UseMiddleware<RequestTimingMiddleware>();
app.UseMiddleware<CacheStatusMiddleware>();
app.UseExceptionHandler();
app.UseCors("Frontend");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    await app.Services.InitializeDatabaseAsync();
    await app.Services.VerifyRedisAsync();

}

app.UseHttpsRedirection();

app.UseAuthorization();
app.MapControllers();

app.Run();
