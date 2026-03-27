FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["src/AiCoach.Api/AiCoach.Api.csproj", "src/AiCoach.Api/"]
COPY ["src/AiCoach.Core/AiCoach.Core.csproj", "src/AiCoach.Core/"]
COPY ["src/AiCoach.Infrastructure/AiCoach.Infrastructure.csproj", "src/AiCoach.Infrastructure/"]
RUN dotnet restore "src/AiCoach.Api/AiCoach.Api.csproj"
COPY . .
RUN dotnet publish "src/AiCoach.Api/AiCoach.Api.csproj" -c Release -o /app/publish --no-restore

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "AiCoach.Api.dll"]
