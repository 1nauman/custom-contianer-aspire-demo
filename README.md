# Aspire Custom Container Demo

This is a .NET Aspire application that demonstrates how to use a custom container in an Aspire application. The application consists of a Blazor web frontend, a web API backend, and a Memcached container for caching.

## Project Overview

The application is composed of the following projects:

*   **Web:** A Blazor web application that displays weather forecast data.
*   **ApiService:** A web API that provides weather forecast data. It uses a cache to store the data.
*   **AppHost:** The application host that composes the application and configures the services.
*   **ServiceDefaults:** A project that contains common service configurations for the application.

## Custom Container

The application uses a Memcached container for caching. The container is configured in the `AppHost/AppHost.cs` file:

```csharp
var memcached = builder.AddContainer("val-key", "memcached", "latest")
    .WithEndpoint(port: 11211, targetPort: 11211, name: "tcp")
    .GetEndpoint("tcp");
```

This code adds a container named "val-key" to the application. The container is based on the "memcached" image with the "latest" tag. It exposes a TCP endpoint on port 11211.

The `ApiService` project has a reference to this container:

```csharp
var apiService = builder.AddProject<Projects.ApiService>("apiservice")
    .WithReference(memcached)
    .WithHttpHealthCheck("/health");
```

This makes the Memcached container available to the `ApiService` as a service.

## How the Custom Container is Used

The `ApiService` uses the Memcached container for caching. The `ApiService/Program.cs` file configures the Memcached client:

```csharp
builder.Services.AddEnyimMemcached(options =>
{
    var memcachedEndpoint = builder.Configuration["services:val-key:tcp:0"];
    if (!string.IsNullOrEmpty(memcachedEndpoint))
    {
        var host = memcachedEndpoint.Replace("tcp://", "").Split(":");
        options.AddServer(host[0], int.Parse(host[1]));
    }
});
```

This code gets the endpoint of the "val-key" container from the configuration and configures the Memcached client to use it. The `ApiService` then uses the `DistributedCacheService` to cache the weather forecast data in Memcached.

## Building and Running

To build and run the application, you can use the following commands from the root directory:

```bash
dotnet restore
dotnet build
dotnet run --project src/AppHost/AppHost.csproj
```

This will start the application and make it available at the URL specified in the `AppHost`'s `launchSettings.json` file.
