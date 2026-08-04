FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["ControlService.API/ControlService.API.csproj",                       "ControlService.API/"]
COPY ["ControlService.Application/ControlService.Application.csproj",       "ControlService.Application/"]
COPY ["ControlService.Domain/ControlService.Domain.csproj",                 "ControlService.Domain/"]
COPY ["ControlService.Infrastructure/ControlService.Infrastructure.csproj", "ControlService.Infrastructure/"]
RUN dotnet restore "ControlService.API/ControlService.API.csproj"
COPY . .
RUN dotnet publish "ControlService.API/ControlService.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ControlService.API.dll"]
