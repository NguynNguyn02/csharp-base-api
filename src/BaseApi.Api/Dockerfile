FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
ENV ASPNETCORE_HTTP_PORTS=80
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/BaseApi.Api/BaseApi.Api.csproj", "src/BaseApi.Api/"]
COPY ["src/BaseApi.Application/BaseApi.Application.csproj", "src/BaseApi.Application/"]
COPY ["src/BaseApi.Domain/BaseApi.Domain.csproj", "src/BaseApi.Domain/"]
COPY ["src/BaseApi.Infrastructure/BaseApi.Infrastructure.csproj", "src/BaseApi.Infrastructure/"]
COPY ["src/BaseApi.Core/BaseApi.Core.csproj", "src/BaseApi.Core/"]
RUN dotnet restore "src/BaseApi.Api/BaseApi.Api.csproj"
COPY . .
WORKDIR "/src/src/BaseApi.Api"
RUN dotnet build "BaseApi.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "BaseApi.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "BaseApi.Api.dll"]
