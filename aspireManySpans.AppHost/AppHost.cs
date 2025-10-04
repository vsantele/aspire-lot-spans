var builder = DistributedApplication.CreateBuilder(args);

var apiService = builder.AddProject<Projects.aspireManySpans_ApiService>("apiservice")
    .WithHttpHealthCheck("/health");

builder.Build().Run();
