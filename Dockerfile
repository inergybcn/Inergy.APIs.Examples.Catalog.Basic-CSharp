# Etapa 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /src
COPY *.csproj ./
RUN dotnet restore

COPY . ./
RUN dotnet publish GetContractsExample.csproj -c Release -o /app/publish

# Etapa 2: Runtime
FROM mcr.microsoft.com/dotnet/runtime:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish ./

CMD ["dotnet", "GetContractsExample.dll"]

# Construir la imagen
# docker build -t myapiclient .

# Ejecutar (usando el .env de tu máquina local, sin exponerlo en la imagen)
# docker run --rm --env-file .env myapiclient