# FROM mcr.microsoft.com/dotnet/aspnet:9.0
# WORKDIR /app
# COPY publish .
# ENTRYPOINT ["dotnet", "UserService.API.dll"]


# --- Base runtime image ---
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app

# --- Build stage (for production builds) ---
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["UserService.API/UserService.API.csproj", "UserService.API/"]
COPY ["UserService.Application/UserService.Application.csproj", "UserService.Application/"]
COPY ["UserService.Infrastructure/UserService.Infrastructure.csproj", "UserService.Infrastructure/"]
RUN dotnet restore "UserService.API/UserService.API.csproj"
COPY . .
WORKDIR /src/UserService.API
RUN dotnet publish -c Release -o /app/publish

# --- Final stage ---
FROM base AS final
WORKDIR /app

# If a publish folder exists locally, copy it (local dev).
# Otherwise, fall back to the build stage (production).
# COPY publish ./
COPY --from=build /app/publish ./

ENTRYPOINT ["dotnet", "UserService.API.dll"]
