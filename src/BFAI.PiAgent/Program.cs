using BFAI.PiAgent.Components;
using BFAI.PiAgent.Hardware;
using BFAI.PiAgent.Services;
using BFAI.PiAgent.Workers;

var builder = WebApplication.CreateBuilder(args);

// OpenTelemetry and health checks. On the Pi, telemetry export is off unless OTEL_EXPORTER_OTLP_ENDPOINT is set.
builder.AddServiceDefaults();

// Runs as a systemd service on the Pi; a no-op elsewhere.
builder.Host.UseSystemd();

// Real hardware on the Pi, fakes on a dev machine. Set "Hardware:UseFakes" to false on the Pi.
if (builder.Configuration.GetValue("Hardware:UseFakes", true))
{
    builder.Services.AddSingleton<ITemperatureProbes, FakeTemperatureProbes>();
    builder.Services.AddSingleton<IDeviceController, FakeDeviceController>();
}
else
{
    builder.Services.AddSingleton<ITemperatureProbes, Ds18b20Probes>();
    builder.Services.AddSingleton<IDeviceController, GpioDeviceController>();
}

builder.Services.AddSingleton<LiveState>();
builder.Services.AddSingleton<CloudLink>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<CloudLink>());
builder.Services.AddHostedService<TelemetryWorker>();

// Local kiosk UI, shown full screen in Chromium on the Pi's touchscreen. Works with no internet.
builder.Services.AddRazorComponents().AddInteractiveServerComponents();

var app = builder.Build();

app.MapDefaultEndpoints();
app.UseAntiforgery();
app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddAdditionalAssemblies(typeof(BFAI.UI.Components.ProbeTile).Assembly);

app.Run();
