# Consulta de contratos de SIE con C# (.NET 8)

Aplicación de consola que obtiene un token de Auth y lista los contratos (CUPS) de un proyecto en el Catálogo de Inergy. Tras iniciar sesión con `POST /account/login`, hace una consulta de solo lectura a `GET /project/{idProyecto}/contracts` con el token Bearer e imprime la respuesta JSON.

## Requisitos y configuración

Necesitas una cuenta de Inergy con acceso al proyecto y al Catálogo. Para ejecutar la aplicación puedes usar el SDK de .NET 8 o Docker.

Crea un archivo `.env` en la raíz con las siguientes variables. Sustituye el correo y la contraseña de ejemplo por tus credenciales. Escribe las URLs sin barra final.

```dotenv
API_AUTH_URL=https://auth-dev.inergy.online
API_CATALOG_URL=https://sie-api-catalog-dev.inergy.online
API_EMAIL=usuario@example.com
API_PASSWORD=tu_contraseña
```

Si las cuatro variables ya están definidas en el entorno del proceso, la aplicación las usa directamente. Si falta alguna, [FindEnv.cs](FindEnv.cs) busca `.env` desde el directorio del ejecutable hacia sus directorios superiores. El archivo queda excluido de Git y del contexto de Docker.

En [Program.cs](Program.cs), cambia el valor inicial de `project` (`795`) por el ID de un proyecto al que tengas acceso.

## Ejecutar con .NET

Desde la raíz del repositorio:

```sh
dotnet run --project GetContractsExample.csproj
```

El proyecto ya declara `DotNetEnv` y `dotnet run` restaura esa dependencia.

## Ejecutar con Docker

```sh
docker build -t integrationcatalog .
docker run --rm --env-file .env integrationcatalog
```

Si cambias el ID en `Program.cs`, vuelve a construir la imagen antes de ejecutar el contenedor. Si la consola indica que faltan variables, comprueba el nombre del archivo y las cuatro claves. Si falla la autenticación o la consulta, revisa el entorno elegido y los permisos de la cuenta.

Consulta [AGENTS.md](AGENTS.md) para mantener o verificar el ejemplo.
