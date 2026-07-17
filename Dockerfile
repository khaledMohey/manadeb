# ---- Build React SPA ----
FROM node:20-alpine AS client
WORKDIR /src/client
COPY client/package.json client/package-lock.json ./
RUN npm install --no-audit --no-fund
COPY client/ ./
ENV VITE_BASE=/
RUN npm run build

# ---- Build ASP.NET API ----
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY src/WDMS.Domain/WDMS.Domain.csproj WDMS.Domain/
COPY src/WDMS.Application/WDMS.Application.csproj WDMS.Application/
COPY src/WDMS.Infrastructure/WDMS.Infrastructure.csproj WDMS.Infrastructure/
COPY src/WDMS.Api/WDMS.Api.csproj WDMS.Api/
RUN dotnet restore WDMS.Api/WDMS.Api.csproj
COPY src/WDMS.Domain/ WDMS.Domain/
COPY src/WDMS.Application/ WDMS.Application/
COPY src/WDMS.Infrastructure/ WDMS.Infrastructure/
COPY src/WDMS.Api/ WDMS.Api/
COPY --from=client /src/client/dist/ WDMS.Api/wwwroot/
RUN dotnet publish WDMS.Api/WDMS.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

# ---- Runtime ----
FROM mcr.microsoft.com/dotnet/aspnet:8.0-bookworm-slim AS final
WORKDIR /app
RUN mkdir -p /app/data
COPY --from=build /app/publish .
ENV ASPNETCORE_ENVIRONMENT=Production
ENV WDMS_DATA_DIR=/app/data
ENV ASPNETCORE_URLS=http://0.0.0.0:8080
EXPOSE 8080
CMD ["sh", "-c", "dotnet WDMS.Api.dll --urls http://0.0.0.0:${PORT:-8080}"]
