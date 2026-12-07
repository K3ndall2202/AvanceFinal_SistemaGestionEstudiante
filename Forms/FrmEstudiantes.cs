using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using AvanceFinal_SistemaGestionEstudiante.Data;
using AvanceFinal_SistemaGestionEstudiante.Models;

namespace AvanceFinal_SistemaGestionEstudiante.Forms;
public partial class FrmEstudiantes : UserControl
{
    private int seleccionado;
    public FrmEstudiantes()
    {
        InitializeComponent();
        btnGuardar.Click += (_, _) => Guardar();
        btnEliminar.Click += (_, _) => Eliminar();
        btnLimpiar.Click += (_, _) => Limpiar();
        buscar.TextChanged += (_, _) => Cargar();
        edad.Minimum = 1; edad.Maximum = 120; edad.Value = 18; bloque.Minimum = 1; bloque.Maximum = 9; tabla.SelectionChanged += (_, _) => Seleccionar(); if (System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime) Cargar();
    }
    private void Cargar()
    {
        try { tabla.DataSource = Academico.Estudiantes(buscar.Text.Trim()); tabla.ClearSelection(); seleccionado = 0; }
        catch (Exception ex) { Ui.Error(ex); }
    }
    private void Seleccionar()
    {
        if (tabla.SelectedRows.Count == 0) return;
        var f = tabla.SelectedRows[0];
        if (f.DataBoundItem is not DataRowView v) return;
        seleccionado = Convert.ToInt32(v["IdEstudiante"]);
        cedula.Text = v["Cedula"].ToString(); nombre.Text = v["NombreCompleto"].ToString();
        correo.Text = v["Correo"].ToString(); edad.Value = Convert.ToDecimal(v["Edad"]); bloque.Value = Convert.ToDecimal(v["Bloque"]);
    }
    private void Guardar()
    {
        if (string.IsNullOrWhiteSpace(cedula.Text) || string.IsNullOrWhiteSpace(nombre.Text) || !Ui.CorreoValido(correo.Text))
        { MessageBox.Show("Complete la cédula, el nombre y un correo válido."); return; }
        try
        {
            Academico.GuardarEstudiante(new Estudiante { IdEstudiante = seleccionado, Cedula = cedula.Text.Trim(),
                NombreCompleto = nombre.Text.Trim(), Correo = correo.Text.Trim(), Edad = (int)edad.Value,
                Carrera = Academico.Carrera, Bloque = (int)bloque.Value });
            Limpiar(); Cargar(); MessageBox.Show("Estudiante guardado.");
        }
        catch (Exception ex) { Ui.Error(ex); }
    }
    private void Eliminar()
    {
        if (seleccionado == 0 || !Ui.Confirmar()) return;
        try { Academico.EliminarEstudiante(seleccionado); Limpiar(); Cargar(); }
        catch (Exception ex) { Ui.Error(ex); }
    }
    private void Limpiar() { seleccionado = 0; cedula.Clear(); nombre.Clear(); correo.Clear(); edad.Value = 18; bloque.Value = 1; tabla.ClearSelection(); }
}
