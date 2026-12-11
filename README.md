# BFAI (Beer Factory AI)

Runs a 3-kettle brew day from a Raspberry Pi 5, with a cloud dashboard and a kettle-side touchscreen.
The full design is in the project's architecture doc ("BFAI architecture and tech choices").

## Layout

| Project | What it is | Runs on |
| --- | --- | --- |
| `src/BFAI.Contracts` | Shared message types: telemetry, commands, batch events, hub names | Everywhere |
| `src/BFAI.UI.Components` | Shared Razor components (probe and device tiles, overview) | Kiosk, dashboard, phone app later |
| `src/BFAI.Api` | ASP.NET Core API, SignalR hub, EF Core (Azure SQL) | Azure App Service F1 |
| `src/BFAI.Dashboard` | Blazor WebAssembly dashboard | Azure Static Web Apps Free |
| `src/BFAI.PiAgent` | .NET worker: probes, relays, brew engine, cloud link, local kiosk UI | Raspberry Pi 5 |
| `src/BFAI.AppHost` | Aspire AppHost: runs everything locally with a SQL Server container | Dev machine |
| `src/BFAI.ServiceDefaults` | Aspire defaults: OpenTelemetry, health checks, resilience | API, Pi agent |
| `tests/BFAI.Contracts.Tests` | xUnit tests for the contracts | CI |

Targets .NET 10 (LTS). Aspire is used for local development only; production runs on App Service F1 and Static Web Apps Free, because Aspire's App Service deployment is in preview, container-based and defaults to a paid Premium plan. Package versions live in `Directory.Packages.props`.

## Rules the code must keep

- Control loops run on the Pi. The cloud sets targets, relays and records. It never runs a loop.
- Brewing keeps going safely if the internet drops. Any fault turns heaters off.
- The kiosk's STOP ALL works with no internet.

## Running locally

With Aspire (needs Docker or Podman): run `src/BFAI.AppHost`. It starts SQL Server, the API, the Pi agent with fake hardware and the dashboard, and opens the Aspire dashboard with logs, traces and metrics for all of them.

Without Aspire:

1. `dotnet run --project src/BFAI.Api` (https://localhost:7100). Needs `ConnectionStrings:Bfai` for the batch endpoints.
2. `dotnet run --project src/BFAI.PiAgent` (kiosk on http://localhost:5080, fake probes and relays by default).
3. `dotnet run --project src/BFAI.Dashboard` (https://localhost:7200).

## Raspberry Pi 5 setup (summary)

- Raspberry Pi OS 64-bit.
- DS18B20 probes: add `dtoverlay=w1-gpio` to `/boot/firmware/config.txt`, fit a 4.7k pull-up from data to 3.3V. All 9 probes share one data pin.
- GPIO goes through libgpiod on the Pi 5 (`LibGpiodDriver`).
- Publish from a dev machine: `dotnet publish src/BFAI.PiAgent -c Release -r linux-arm64 --self-contained`, copy over, run as a systemd service.
- Set `Hardware:UseFakes` to `false` on the Pi.
- Kiosk: Chromium in kiosk mode pointed at `http://localhost:5080`.
