# Imagen base de runtime Linux
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime

WORKDIR /app

# Copiamos la carpeta publish ya generada
COPY ./publish .

# Arranca la API
ENTRYPOINT ["dotnet", "MICRO.MERCADOLIBRE.PRODUCT.dll"]