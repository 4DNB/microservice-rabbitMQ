FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY services/products-service/src ./services/products-service/src
RUN dotnet restore services/products-service/src/ProductsService.Api/ProductsService.Api.csproj
RUN dotnet publish services/products-service/src/ProductsService.Api/ProductsService.Api.csproj -c Release -o /out --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /out .
USER 65532:65532
ENTRYPOINT ["dotnet", "ProductsService.Api.dll"]
