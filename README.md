# Inergy.Examples.IntegrationAPIs-csharp
Ejemplo de uso de las APIs de Inergy, escrito en C# .Net8

## Cómo ejecuto este ejemplo?
Crearemos un archivo con las variables de entorno `.env` que tendrá este contenido:
```
API_AUTH_URL=https://auth-dev.inergy.online
API_CATALOG_URL=https://sie-api-catalog-dev.inergy.online
API_EMAIL=#tu_correo_con_cuenta_inergy
API_PASSWORD=#password
```

### Visual Studio Code
Si quieres solo ejecutarlo, necesitas .NET8 y DotNetEnv:
- https://dotnet.microsoft.com/en-us/download/dotnet/8.0
- `dotnet add package DotNetEnv`

Una vez hecho esto, solo ejecuta `dotnet run`, pero puedes debugar con F5, estando en Program.cs

### Docker
Si no quieres tener instalado .NET 8 ni packages ni nada, solo necesitas docker:
```
docker build -t integrationcatalog .
docker run --rm --env-file .env integrationcatalog
```