# Mantenimiento del ejemplo básico en C#

- `Program.cs` contiene el login, la consulta del Catálogo y el ID del proyecto. `FindEnv.cs` gestiona la búsqueda y carga de `.env` desde `AppContext.BaseDirectory`.
- Si cambias la configuración, mantén sincronizadas las claves que lee `Program.cs` y las instrucciones de [README.md](README.md).
- Si cambias el nombre del proyecto o la versión de .NET, revisa `GetContractsExample.csproj`, la solución y las imágenes de compilación y ejecución de `Dockerfile`.
- Conserva `.env` fuera del repositorio y del contexto de Docker. Para validar el cuerpo del login o el encabezado Bearer, usa valores ficticios y respuestas simuladas.

## Verificación local

```sh
dotnet build GetContractsExample.csproj
git diff --check
```

Si el cambio afecta al contenedor, ejecuta también `docker build -t integrationcatalog .`. Ambas compilaciones se pueden comprobar sin credenciales de Inergy. Reserva la ejecución del ejemplo para un proyecto de prueba autorizado.
