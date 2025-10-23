using OpenTelemetry.Trace;
using Sentry.OpenTelemetry;

var builder = WebApplication.CreateBuilder(args);


// Add OpenTelemetry
builder.Services.AddOpenTelemetry()
    .WithTracing(tracerProviderBuilder =>
        tracerProviderBuilder
            .AddAspNetCoreInstrumentation()
            .SetSampler(new AlwaysOnSampler())
            .AddConsoleExporter()
            .AddSentry());


// Add Sentry
// TODO: Replace with your actual DSN
builder.WebHost.UseSentry(opt =>  
{
    opt.Dsn = "<insert dsn here>";
    opt.MinimumBreadcrumbLevel = Microsoft.Extensions.Logging.LogLevel.Information;
    opt.MinimumEventLevel = Microsoft.Extensions.Logging.LogLevel.Error;
    opt.DisableDiagnosticSourceIntegration();
    opt.Experimental.EnableLogs = true;
    opt.UseOpenTelemetry();
    opt.Debug = true;
    opt.Environment = "development";
    opt.TracesSampleRate = 1.0;
    
});

builder.Services.AddHttpClient();

var app = builder.Build();

app.UseSentryTracing();
app.MapGet("/", async (HttpClient httpClient) =>
{
    var tasks = new List<Task<HttpResponseMessage>>();
    for (int i = 0; i < 5; i++)
    {
        tasks.Add(httpClient.GetAsync("https://www.google.com"));
    }

    await Task.WhenAll(tasks);

    return "5 requests sent to google.com";
});

app.Run();
