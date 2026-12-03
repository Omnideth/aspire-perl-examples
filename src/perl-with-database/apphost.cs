#:package Aspire.Hosting.AppHost@17.0.0
#:package Aspire.Hosting.Dotnet@17.0.0
#:package Aspire.Hosting.JavaScript@17.0.0
#:package Aspire.Hosting.PostgreSQL@17.0.0
#:package CommunityToolkit.Aspire.Hosting.OpenTelemetryCollector@17.0.0
#:package CommunityToolkit.Aspire.Hosting.Perl@17.0.0

using Aspire.Hosting;

var builder = DistributedApplication.CreateBuilder(args);

var collector = builder.AddOpenTelemetryCollector("otel-collector", settings =>
    settings.ForceNonSecureReceiver = true)
    .WithConfig("./otel-collector-config.yaml");

var server = builder.AddPostgres("server")
    .WithInitFiles("./migrations");

var database = server.AddDatabase("postgres");

var worker = builder.AddPerlScript("worker", "scripts", "workerService.pl")
    .WithCpanMinus()
    .WithLocalLib()
    .WithPackage("OpenTelemetry::SDK", force: true)
    .WithPackage("DBI")
    .WithPackage("DBD::Pg", force: true, skipTest: true)
    .WithEnvironment("OTEL_EXPORTER_OTLP_PROTOCOL", "http/json")
    .WithEnvironment("OTEL_PERL_EXPORTER_OTLP_PROTOCOL", "http/json")
    .WithEnvironment("OTEL_PERL_EXPORTER_OTLP_ENDPOINT", collector.GetEndpoint("http"))
    .WithOpenTelemetryCollectorRouting(collector)
    .WithReference(database)
    .WaitFor(database);

var api = builder.AddPerlApi("api", "scripts", "apiService.pl")
    .WithHttpEndpoint(env: "PORT")
    .WithCarton()
    .WithProjectDependencies(cartonDeployment: false)
    .WithLocalLib()
    .WithEnvironment("OTEL_EXPORTER_OTLP_PROTOCOL", "http/json")
    .WithEnvironment("OTEL_PERL_EXPORTER_OTLP_PROTOCOL", "http/json")
    .WithEnvironment("OTEL_PERL_EXPORTER_OTLP_ENDPOINT", collector.GetEndpoint("http"))
    .WithOpenTelemetryCollectorRouting(collector)
    .WithReference(database)
    .WaitFor(database);

var frontend = builder.AddViteApp("frontend", "./frontend")
    .WithExternalHttpEndpoints()
    .WithReference(api)
    .WaitFor(api);

builder.Build().Run();
