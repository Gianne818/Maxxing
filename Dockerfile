# 1. Build client-side assets with Node
FROM node:20-alpine AS node-builder
WORKDIR /app
COPY package*.json ./
RUN npm install
COPY . .
RUN npm run build

# 2. Build and publish .NET application
# Change '8.0' to '9.0' if your project targets .NET 9
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS dotnet-builder
WORKDIR /source

# Cache dependencies
COPY UiUxMaxxing/*.csproj UiUxMaxxing/
RUN dotnet restore UiUxMaxxing/UiUxMaxxing.csproj

# Copy source code and compiled static frontend assets
COPY . .
COPY --from=node-builder /app/UiUxMaxxing/wwwroot ./UiUxMaxxing/wwwroot

WORKDIR /source/UiUxMaxxing
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

# 3. Final runtime image
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=dotnet-builder /app/publish .

# Render defaults to port 10000; honor $PORT when provided
ENV PORT=10000
EXPOSE 10000

ENTRYPOINT ["sh", "-c", "ASPNETCORE_URLS=http://+:${PORT:-10000} exec dotnet UiUxMaxxing.dll"]