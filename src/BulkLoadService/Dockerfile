FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["BulkLoadService.API/BulkLoadService.API.csproj",                       "BulkLoadService.API/"]
COPY ["BulkLoadService.Application/BulkLoadService.Application.csproj",       "BulkLoadService.Application/"]
COPY ["BulkLoadService.Domain/BulkLoadService.Domain.csproj",                 "BulkLoadService.Domain/"]
COPY ["BulkLoadService.Infrastructure/BulkLoadService.Infrastructure.csproj", "BulkLoadService.Infrastructure/"]
RUN dotnet restore "BulkLoadService.API/BulkLoadService.API.csproj"
COPY . .
RUN dotnet publish "BulkLoadService.API/BulkLoadService.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "BulkLoadService.API.dll"]
