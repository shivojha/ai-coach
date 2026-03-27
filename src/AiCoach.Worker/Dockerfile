FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["src/AiCoach.Worker/AiCoach.Worker.csproj", "src/AiCoach.Worker/"]
COPY ["src/AiCoach.Core/AiCoach.Core.csproj", "src/AiCoach.Core/"]
COPY ["src/AiCoach.Infrastructure/AiCoach.Infrastructure.csproj", "src/AiCoach.Infrastructure/"]
RUN dotnet restore "src/AiCoach.Worker/AiCoach.Worker.csproj"
COPY . .
RUN dotnet publish "src/AiCoach.Worker/AiCoach.Worker.csproj" -c Release -o /app/publish --no-restore

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "AiCoach.Worker.dll"]
