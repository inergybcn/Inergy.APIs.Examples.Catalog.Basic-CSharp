using System.IO;
using DotNetEnv;

public class FindEnv
{
    /// <summary>
    /// Busca el archivo .env en el directorio actual o en los directorios superiores.
    /// </summary>
    /// <returns>Ruta del archivo .env si se encuentra, de lo contrario null.</returns>

    public static string? FindEnvFile()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null)
        {
            var envPath = Path.Combine(dir.FullName, ".env");
            if (File.Exists(envPath))
                return envPath;

            dir = dir.Parent;
        }
        return null;
    }

    public static void LoadEnv()
    {
        // Busca el archivo .env en el directorio actual o en los superiores

        var envFile = FindEnvFile();
        if (envFile != null)
        {
            Env.Load(envFile);
            Console.WriteLine($"✅ .env cargado desde: {envFile}");
        }
        else
        {
            Console.WriteLine("❌ No se encontró el archivo .env");
        }
    }
}