FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish src/Presentation/Ghando.Endpoint.API/Ghando.Endpoint.API.csproj -c Release -o /out/api
RUN dotnet publish src/Infrastructure/Migrations/Migrations.csproj -c Release -o /out/migrator

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /out/api ./api
COPY --from=build /out/migrator ./migrator
RUN mkdir -p /app/api/wwwroot/uploads && chown -R $APP_UID /app
USER $APP_UID
WORKDIR /app/api
CMD ["sh", "-c", "dotnet /app/migrator/Migrations.dll && dotnet Ghando.Endpoint.API.dll"]

