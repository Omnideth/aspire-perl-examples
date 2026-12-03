#:package Aspire.Hosting.AppHost@17.0.0
#:package Aspire.Hosting.Dotnet@17.0.0
#:package CommunityToolkit.Aspire.Hosting.Perl@17.0.0

using Aspire.Hosting;

var builder = DistributedApplication.CreateBuilder(args);

var script = builder.AddPerlScript("script", "scripts", "hello.pl")
    .WithCpanMinus()
    .WithLocalLib()
    .WithPackage("JSON::PP");

builder.Build().Run();