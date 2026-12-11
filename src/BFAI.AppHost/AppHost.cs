// Local development only: runs the API, Pi agent (with fake hardware) and dashboard together,
// with a SQL Server container standing in for Azure SQL. Needs Docker or Podman.
// Production stays on App Service F1 / Static Web Apps Free, deployed outside Aspire.
var builder = DistributedApplication.CreateBuilder(args);

var sql = builder.AddSqlServer("sql")
    .WithDataVolume()
    .AddDatabase("Bfai");

var api = builder.AddDotnetProject("api", "../BFAI.Api/BFAI.Api.csproj")
    .WithReference(sql)
    .WaitFor(sql);

builder.AddDotnetProject("pi-agent", "../BFAI.PiAgent/BFAI.PiAgent.csproj")
    .WithEnvironment("Hardware__UseFakes", "true")
    .WithEnvironment("Cloud__ApiBaseUrl", api.GetEndpoint("https"))
    .WaitFor(api);

builder.AddDotnetProject("dashboard", "../BFAI.Dashboard/BFAI.Dashboard.csproj")
    .WaitFor(api);

builder.Build().Run();
