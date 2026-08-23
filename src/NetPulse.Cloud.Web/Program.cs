using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using NetPulse.Cloud.Core.Configuration;
using NetPulse.Cloud.Infrastructure.DependencyInjection;
using NetPulse.Cloud.Web.Endpoints;
using NetPulse.Cloud.Web.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddProblemDetails();
builder.Services.AddHealthChecks();
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddNetPulseInfrastructure();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services
    .AddOptions<NetPulseOptions>()
    .Bind(builder.Configuration.GetSection(NetPulseOptions.SectionName))
    .ValidateOnStart();
builder.Services.AddSingleton<ApplicationMetadata>();
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});

var app = builder.Build();

app.UseForwardedHeaders();

if (!app.Environment.IsDevelopment() && !app.Environment.IsEnvironment("Testing"))
{
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.UseExceptionHandler();
app.UseStaticFiles();
app.UseRouting();

var requestLogger = app.Services.GetRequiredService<ILoggerFactory>().CreateLogger("NetPulse.Requests");
app.Use(async (context, next) =>
{
    var startedAt = Stopwatch.GetTimestamp();

    try
    {
        await next(context);
    }
    finally
    {
        requestLogger.LogInformation(
            new EventId(1002, "NetPulse.Request.Completed"),
            "NetPulse.Request.Completed RequestId {RequestId} Method {Method} Path {Path} StatusCode {StatusCode} ElapsedMs {ElapsedMs}",
            context.TraceIdentifier,
            context.Request.Method,
            context.Request.Path.Value,
            context.Response.StatusCode,
            (long)Stopwatch.GetElapsedTime(startedAt).TotalMilliseconds);
    }
});

app.MapRazorPages();
app.MapNetPulseApi();
app.MapHealthChecks("/health", new HealthCheckOptions
{
    ResponseWriter = async (context, report) =>
    {
        var metadata = context.RequestServices.GetRequiredService<ApplicationMetadata>();
        var timeProvider = context.RequestServices.GetRequiredService<TimeProvider>();

        context.Response.ContentType = "application/json; charset=utf-8";
        await JsonSerializer.SerializeAsync(
            context.Response.Body,
            new
            {
                status = report.Status == HealthStatus.Healthy ? "Healthy" : report.Status.ToString(),
                service = metadata.Name,
                version = metadata.Version,
                checkedAtUtc = timeProvider.GetUtcNow()
            },
            cancellationToken: context.RequestAborted);
    }
});

var startupLogger = app.Services.GetRequiredService<ILoggerFactory>().CreateLogger("NetPulse.Startup");
var applicationMetadata = app.Services.GetRequiredService<ApplicationMetadata>();
startupLogger.LogInformation(
    new EventId(1001, "NetPulse.App.Started"),
    "NetPulse.App.Started Application {Application} Version {Version} Build {Build} Deployment {Deployment}",
    applicationMetadata.Name,
    applicationMetadata.Version,
    applicationMetadata.BuildIdentifier,
    applicationMetadata.DeploymentLabel);

app.Run();

public partial class Program;
