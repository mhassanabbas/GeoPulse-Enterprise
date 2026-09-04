# Build context for this Dockerfile is the GeoPulse/ solution folder
# (so it can see GeoPulse.Domain, GeoPulse.Application, GeoPulse.Infrastructure,
# and GeoPulse.API, since GeoPulse.API references the other three).

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy just the .csproj files first so Docker can cache the restore step
COPY GeoPulse.Domain/GeoPulse.Domain.csproj GeoPulse.Domain/
COPY GeoPulse.Application/GeoPulse.Application.csproj GeoPulse.Application/
COPY GeoPulse.Infrastructure/GeoPulse.Infrastructure.csproj GeoPulse.Infrastructure/
COPY GeoPulse.API/GeoPulse.API.csproj GeoPulse.API/
RUN dotnet restore GeoPulse.API/GeoPulse.API.csproj

# Now copy everything else and publish
COPY . .
RUN dotnet publish GeoPulse.API/GeoPulse.API.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

# Disable file-watching for config reload — containers often can't use
# inotify (the Linux file-watching feature) due to instance limits, which
# causes a crash on startup otherwise. Config doesn't need to hot-reload
# in production anyway. (Learned this the hard way on a different project.)
ENV DOTNET_hostBuilder__reloadConfigOnChange=false

# Render sets $PORT at runtime; ASP.NET Core needs to listen on it
ENTRYPOINT ["/bin/sh", "-c", "ASPNETCORE_URLS=http://+:${PORT:-8080} dotnet GeoPulse.API.dll"]
