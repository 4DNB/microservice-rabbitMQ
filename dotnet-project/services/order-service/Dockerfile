FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY services/order-service/src ./services/order-service/src
RUN dotnet restore services/order-service/src/OrderService.Api/OrderService.Api.csproj
RUN dotnet publish services/order-service/src/OrderService.Api/OrderService.Api.csproj -c Release -o /out --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /out .
USER 65532:65532
ENTRYPOINT ["dotnet", "OrderService.Api.dll"]
