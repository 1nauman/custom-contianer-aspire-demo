var builder = DistributedApplication.CreateBuilder(args);

//var valKeyCache = builder.AddValkey("val-key");
var memcached = builder.AddContainer("val-key", "memcached", "latest")
    .WithEndpoint(port: 11211, targetPort: 11211, name: "tcp")
    .GetEndpoint("tcp");

var apiService = builder.AddProject<Projects.ApiService>("apiservice")
    .WithReference(memcached)
    .WithHttpHealthCheck("/health");

builder.AddProject<Projects.Web>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(apiService)
    .WaitFor(apiService);

builder.Build().Run();