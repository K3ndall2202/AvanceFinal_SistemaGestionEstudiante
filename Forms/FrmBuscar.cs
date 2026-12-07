using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using AvanceFinal_SistemaGestionEstudiante.Data;
using AvanceFinal_SistemaGestionEstudiante.Models;

namespace AvanceFinal_SistemaGestionEstudiante.Forms;
public partial class FrmBuscar : UserControl
{
    
    public FrmBuscar()
    {
        InitializeComponent();
        btnCargar.Click += (_, _) => Cargar();
        
    }
    private void Cargar()
    {
        if (string.IsNullOrWhiteSpace(buscar.Text)) { MessageBox.Show("Escriba una cédula o nombre."); return; }
        try { tabla.DataSource = Academico.Historial(buscar.Text.Trim()); } catch(Exception ex) { Ui.Error(ex); }
    }
}
