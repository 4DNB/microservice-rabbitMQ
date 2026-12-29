FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY services/user-service/src ./services/user-service/src
RUN dotnet restore services/user-service/src/UserService.Api/UserService.Api.csproj
RUN dotnet publish services/user-service/src/UserService.Api/UserService.Api.csproj -c Release -o /out --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
COPY --from=build /out .
USER 65532:65532
ENTRYPOINT ["dotnet", "UserService.Api.dll"]
