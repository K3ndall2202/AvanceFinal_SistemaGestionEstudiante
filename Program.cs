using AvanceFinal_SistemaGestionEstudiante.Forms;
namespace AvanceFinal_SistemaGestionEstudiante;
internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new FrmPrincipal());
    }
}
