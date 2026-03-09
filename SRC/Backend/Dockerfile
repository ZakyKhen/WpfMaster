# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY WpfMaster.Api.csproj .
RUN dotnet restore

COPY . .
RUN dotnet publish -c Release -o /app/publish --no-restore

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

# Render sets PORT at runtime. Program.cs reads it and binds to 0.0.0.0.
EXPOSE 10000

ENTRYPOINT ["dotnet", "WpfMaster.Api.dll"]
