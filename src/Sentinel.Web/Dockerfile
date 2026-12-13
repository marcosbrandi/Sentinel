FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
COPY src/Sentinel.Web/Sentinel.Web.csproj src/Sentinel.Web/
RUN dotnet restore src/Sentinel.Web/Sentinel.Web.csproj
COPY src/Sentinel.Web/ src/Sentinel.Web/
RUN dotnet publish src/Sentinel.Web/Sentinel.Web.csproj --configuration Release --no-restore --output /app/publish

FROM nginx:1.27-alpine AS runtime
COPY src/Sentinel.Web/nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /app/publish/wwwroot/ /usr/share/nginx/html/
EXPOSE 8080
