using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using AvanceFinal_SistemaGestionEstudiante.Data;
using AvanceFinal_SistemaGestionEstudiante.Models;

namespace AvanceFinal_SistemaGestionEstudiante.Forms;
public partial class FrmReportes : UserControl
{
    
    public FrmReportes()
    {
        InitializeComponent();
        btnCargar.Click += (_, _) => Cargar();
        if (System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime) Cargar();
    }
    private void Cargar()
    {
        try
        {
            var datos = Academico.Reporte(); tabla.DataSource = datos;
            int total = 0, conNotas = 0; decimal suma = 0;
            foreach (System.Data.DataRow fila in datos.Rows)
            {
                total++;
                if (fila["Promedio"] != DBNull.Value) { conNotas++; suma += Convert.ToDecimal(fila["Promedio"]); }
            }
            resumen.Text = $"Estudiantes: {total}    |    Con calificaciones: {conNotas}    |    Promedio general: {(conNotas == 0 ? "Sin notas" : (suma / conNotas).ToString("0.00"))}";
        }
        catch(Exception ex) { Ui.Error(ex); }
    }
}
