FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
COPY src/Sentinel.Api/Sentinel.Api.csproj src/Sentinel.Api/
COPY src/Sentinel.Application/Sentinel.Application.csproj src/Sentinel.Application/
COPY src/Sentinel.Infrastructure/Sentinel.Infrastructure.csproj src/Sentinel.Infrastructure/
COPY src/Sentinel.Domain/Sentinel.Domain.csproj src/Sentinel.Domain/
RUN dotnet restore src/Sentinel.Api/Sentinel.Api.csproj
COPY src/Sentinel.Api/ src/Sentinel.Api/
COPY src/Sentinel.Application/ src/Sentinel.Application/
COPY src/Sentinel.Infrastructure/ src/Sentinel.Infrastructure/
COPY src/Sentinel.Domain/ src/Sentinel.Domain/
RUN dotnet publish src/Sentinel.Api/Sentinel.Api.csproj --configuration Release --no-restore --output /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS runtime
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
COPY --from=build /app/publish/ ./
ENTRYPOINT ["dotnet", "Sentinel.Api.dll"]
