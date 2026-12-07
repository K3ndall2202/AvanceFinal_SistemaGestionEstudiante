using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using AvanceFinal_SistemaGestionEstudiante.Data;
using AvanceFinal_SistemaGestionEstudiante.Models;

namespace AvanceFinal_SistemaGestionEstudiante.Forms;
public partial class FrmCalificaciones : UserControl
{
    private int seleccionNota;
    public FrmCalificaciones()
    {
        InitializeComponent();
        btnGuardar.Click += (_, _) => Guardar();
        btnEliminar.Click += (_, _) => Eliminar();
        btnCargarTodo.Click += (_, _) => CargarTodo();
        nota.Minimum = 0; nota.Maximum = 100; nota.DecimalPlaces = 2; tabla.SelectionChanged += (_, _) => { if (tabla.SelectedRows.Count > 0 && tabla.SelectedRows[0].DataBoundItem is DataRowView v) seleccionNota = Convert.ToInt32(v["IdCalificacion"]); }; estudiantes.SelectedIndexChanged += (_, _) => CargarMateriasDelEstudiante(); if (System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime) CargarTodo();
    }
    private void CargarTodo()
    {
        try
        {
            Ui.Llenar(estudiantes, Academico.Estudiantes(), "NombreCompleto", "IdEstudiante");
            materias.DataSource = null;
            materias.Items.Clear();  // Se llenan al escoger un estudiante.
            tabla.DataSource = Academico.Calificaciones(); tabla.ClearSelection(); seleccionNota = 0;
        }
        catch(Exception ex) { Ui.Error(ex); }
    }
    private void CargarMateriasDelEstudiante()
    {
        if (estudiantes.SelectedItem is not DataRowView fila) return;
        var bloque = Convert.ToInt32(fila["Bloque"]);
        try { Ui.Llenar(materias, Academico.Materias(bloque), "NombreMateria", "IdMateria"); }
        catch(Exception ex) { Ui.Error(ex); }
    }
    private void Guardar()
    {
        int idEst = Ui.IdCombo(estudiantes), idMat = Ui.IdCombo(materias);
        if (idEst == 0 || idMat == 0)
        { MessageBox.Show("Debe seleccionar un estudiante y una materia."); return; }
        try { Academico.GuardarNota(idEst, idMat, nota.Value); MessageBox.Show("Nota guardada correctamente."); CargarTodo(); }
        catch(Exception ex) { Ui.Error(ex); }
    }
    private void Eliminar()
    {
        if (seleccionNota == 0 || !Ui.Confirmar()) return;
        try { Academico.EliminarNota(seleccionNota); CargarTodo(); } catch(Exception ex) { Ui.Error(ex); }
    }
}
