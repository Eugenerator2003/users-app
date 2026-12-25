# См. статью по ссылке https://aka.ms/customizecontainer, чтобы узнать как настроить контейнер отладки и как Visual Studio использует этот Dockerfile для создания образов для ускорения отладки.

# Этот этап используется при запуске из VS в быстром режиме (по умолчанию для конфигурации отладки)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081


# Этот этап используется для сборки проекта службы
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["UsersApp.WebApp/UsersApp.WebApp.csproj","UsersApp.WebApp/"]
RUN dotnet restore "./UsersApp.WebApp/UsersApp.WebApp.csproj"
COPY . .
WORKDIR "/src/UsersApp.WebApp"
RUN dotnet build "./UsersApp.WebApp.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Этот этап используется для публикации проекта службы, который будет скопирован на последний этап
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./UsersApp.WebApp.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Этот этап используется в рабочей среде или при запуске из VS в обычном режиме (по умолчанию, когда конфигурация отладки не используется)
from base as final
user root
run apt-get update && apt-get install -y mysql-client
user $APP_UID

WORKDIR /app
COPY --from=publish /app/publish .
COPY ["./init_db.sql", "init_db.sql"]
COPY ["./init_users.sql", "init_users.sql"]
ENTRYPOINT ["dotnet", "UsersApp.WebApp.dll"]

