FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
COPY src/Sentinel.Web/Sentinel.Web.csproj src/Sentinel.Web/
RUN dotnet restore src/Sentinel.Web/Sentinel.Web.csproj
COPY src/Sentinel.Web/ src/Sentinel.Web/
RUN dotnet publish src/Sentinel.Web/Sentinel.Web.csproj --configuration Release --no-restore --output /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS runtime
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
COPY --from=build /app/publish/ ./
ENTRYPOINT ["dotnet", "Sentinel.Web.dll"]
