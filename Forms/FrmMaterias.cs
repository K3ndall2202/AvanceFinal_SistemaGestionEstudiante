using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using AvanceFinal_SistemaGestionEstudiante.Data;
using AvanceFinal_SistemaGestionEstudiante.Models;

namespace AvanceFinal_SistemaGestionEstudiante.Forms;
public partial class FrmMaterias : UserControl
{
    private int seleccionado;
    public FrmMaterias()
    {
        InitializeComponent();
        btnGuardar.Click += (_, _) => Guardar();
        btnEliminar.Click += (_, _) => Eliminar();
        btnLimpiar.Click += (_, _) => Limpiar();
        bloque.Minimum = 1; bloque.Maximum = 9; tabla.SelectionChanged += (_, _) => Seleccionar(); if (System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime) Cargar();
    }
    private void Cargar() { try { tabla.DataSource = Academico.Materias(); tabla.ClearSelection(); } catch(Exception ex) { Ui.Error(ex); } }
    private void Seleccionar()
    {
        if (tabla.SelectedRows.Count == 0 || tabla.SelectedRows[0].DataBoundItem is not DataRowView v) return;
        seleccionado = Convert.ToInt32(v["IdMateria"]); codigo.Text = v["CodigoMateria"].ToString();
        nombre.Text = v["NombreMateria"].ToString(); bloque.Value = Convert.ToDecimal(v["Bloque"]);
    }
    private void Guardar()
    {
        if (string.IsNullOrWhiteSpace(codigo.Text) || string.IsNullOrWhiteSpace(nombre.Text))
        { MessageBox.Show("Ingrese el código y nombre de la materia."); return; }
        try { Academico.GuardarMateria(new Materia { IdMateria = seleccionado, CodigoMateria = codigo.Text.Trim(),
            NombreMateria = nombre.Text.Trim(), Carrera = Academico.Carrera, Bloque = (int)bloque.Value });
            Limpiar(); Cargar(); MessageBox.Show("Materia guardada."); } catch(Exception ex) { Ui.Error(ex); }
    }
    private void Eliminar()
    {
        if (seleccionado == 0 || !Ui.Confirmar()) return;
        try { Academico.EliminarMateria(seleccionado); Limpiar(); Cargar(); } catch(Exception ex) { Ui.Error(ex); }
    }
    private void Limpiar() { seleccionado = 0; codigo.Clear(); nombre.Clear(); bloque.Value = 1; tabla.ClearSelection(); }
}
