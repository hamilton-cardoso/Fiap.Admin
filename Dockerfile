FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["Fiap.Admin.Api/Fiap.Admin.Api.csproj", "Fiap.Admin.Api/"]
COPY ["Fiap.Admin.Application/Fiap.Admin.Application.csproj", "Fiap.Admin.Application/"]
COPY ["Fiap.Admin.Domain/Fiap.Admin.Domain.csproj", "Fiap.Admin.Domain/"]
COPY ["Fiap.Admin.Infrastructure/Fiap.Admin.Infrastructure.csproj", "Fiap.Admin.Infrastructure/"]
RUN dotnet restore "Fiap.Admin.Api/Fiap.Admin.Api.csproj"
COPY . .
WORKDIR "/src/Fiap.Admin.Api"
RUN dotnet build "Fiap.Admin.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Fiap.Admin.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Fiap.Admin.Api.dll"]