using System;
using System.Drawing;
using System.Windows.Forms;
namespace AvanceFinal_SistemaGestionEstudiante.Forms;

public partial class FrmPrincipal : Form
{
    public FrmPrincipal()
    {
        InitializeComponent();
        btnInicio.Click += (_, _) => Inicio();
        btnEstudiantes.Click += (_, _) => Abrir(new FrmEstudiantes());
        btnMaterias.Click += (_, _) => Abrir(new FrmMaterias());
        btnNotas.Click += (_, _) => Abrir(new FrmCalificaciones());
        btnReportes.Click += (_, _) => Abrir(new FrmReportes());
        btnBuscar.Click += (_, _) => Abrir(new FrmBuscar());
        btnSalir.Click += (_, _) => Close();
        tarEstudiantes.Click += (_, _) => Abrir(new FrmEstudiantes());
        tarMaterias.Click += (_, _) => Abrir(new FrmMaterias());
        tarNotas.Click += (_, _) => Abrir(new FrmCalificaciones());
        tarReportes.Click += (_, _) => Abrir(new FrmReportes());
        tarBuscar.Click += (_, _) => Abrir(new FrmBuscar());
        Inicio();
    }
    private void Abrir(Control vista)
    {
        panelContenido.Controls.Clear();
        vista.Dock = DockStyle.Fill;
        panelContenido.Controls.Add(vista);
    }
    private void Inicio()
    {
        panelContenido.Controls.Clear();
        panelContenido.Controls.Add(panelInicio);
        panelInicio.Dock = DockStyle.Fill;
    }

    private void FrmPrincipal_Load(object sender, EventArgs e)
    {


    }
}
