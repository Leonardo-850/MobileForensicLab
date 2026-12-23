using System.Windows;
using MFL.Infrastructure.Persistence;

namespace MFL.Desktop;

public partial class App : global::System.Windows.Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        try
        {
            string version =
                SqliteProviderGuard.EnsureReady();

            if (Array.Exists(e.Args, arg =>
                arg.Equals(
                    "--verify-sqlite",
                    StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show(
                    $"Motor SQLite3MC: {version}\n" +
                    "Algoritmo: ChaCha20-Poly1305\n" +
                    "Proveedor verificado correctamente.",
                    "Mobile Forensic Lab - Seguridad",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }

            if (Array.Exists(e.Args, arg =>
                arg.Equals(
                    "--initialize-lab-db",
                    StringComparison.OrdinalIgnoreCase)))
            {
                LabDatabaseInitializer.InitializeAndVerify();

                MessageBox.Show(
                    "Base de datos inicializada correctamente.\n\n" +
                    "Migraciones aplicadas.\n" +
                    "Clave DPAPI recuperada.\n" +
                    "Acceso sin clave rechazado.\n" +
                    "Acceso con clave incorrecta rechazado.",
                    "Mobile Forensic Lab - Seguridad",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "La verificacion de seguridad ha fallado.\n" +
                $"Tipo de error: {ex.GetType().Name}\n" +
                "El inicio de la aplicacion ha sido bloqueado.",
                "Mobile Forensic Lab - Seguridad",
                MessageBoxButton.OK,
                MessageBoxImage.Error);

            Shutdown(1);
            return;
        }

        base.OnStartup(e);
    }
}