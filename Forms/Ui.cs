using System.Drawing;

namespace AvanceFinal_SistemaGestionEstudiante.Forms;

internal static class Ui
{
    public static readonly Color Fondo = Color.FromArgb(246, 249, 251);
    public static readonly Color Verde = Color.FromArgb(0, 111, 108);
    public static readonly Color Azul = Color.FromArgb(25, 67, 92);
    public static readonly Color Texto = Color.FromArgb(27, 50, 64);

    public static Label Titulo(string texto) => new()
    {
        Text = texto, AutoSize = true, Font = new Font("Segoe UI", 19f, FontStyle.Bold),
        ForeColor = Texto, Margin = new Padding(12, 10, 10, 15)
    };
    public static Label Etiqueta(string texto) => new()
    {
        Text = texto, AutoSize = true, Font = new Font("Segoe UI", 10f, FontStyle.Bold),
        ForeColor = Texto, Margin = new Padding(3, 8, 3, 3)
    };
    public static Button Boton(string texto, EventHandler evento, bool destacado = false)
    {
        var b = new Button { Text = texto, Width = 134, Height = 36, Margin = new Padding(4),
            BackColor = destacado ? Verde : Azul, ForeColor = Color.White,
            Font = new Font("Segoe UI", 10, FontStyle.Bold), FlatStyle = FlatStyle.Flat };
        b.FlatAppearance.BorderSize = 0;
        b.Click += evento;
        return b;
    }
    public static TextBox Caja(int ancho = 300) => new() { Width = ancho, Font = new Font("Segoe UI", 11), Margin = new Padding(4, 2, 4, 9) };
    public static NumericUpDown Numero(int min, int max) => new() { Minimum = min, Maximum = max, Width = 110, Font = new Font("Segoe UI", 11), Margin = new Padding(4, 2, 4, 9) };
    public static ComboBox Lista(int ancho = 290) => new() { Width = ancho, DropDownStyle = ComboBoxStyle.DropDownList,
        Font = new Font("Segoe UI", 10), Margin = new Padding(4, 2, 4, 9) };
    public static DataGridView Tabla() => new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
        MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells,
        BackgroundColor = Color.White, BorderStyle = BorderStyle.FixedSingle,
        RowHeadersVisible = false, Font = new Font("Segoe UI", 10)
    };
    public static Panel Contenedor() => new() { Dock = DockStyle.Fill, BackColor = Fondo, Padding = new Padding(16) };
    public static FlowLayoutPanel Campos() => new() { Dock = DockStyle.Left, Width = 345, FlowDirection = FlowDirection.TopDown,
        WrapContents = false, AutoScroll = true, Padding = new Padding(12), BackColor = Color.White };
    public static FlowLayoutPanel Botones() => new() { FlowDirection = FlowDirection.LeftToRight, AutoSize = true,
        WrapContents = true, Width = 315, Margin = new Padding(0, 14, 0, 10) };
    public static void Error(Exception ex) => MessageBox.Show(ex.Message, "No se pudo completar la operación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    public static bool Confirmar() => MessageBox.Show("¿Desea eliminar el registro seleccionado?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
    public static bool CorreoValido(string texto) => System.Text.RegularExpressions.Regex.IsMatch(texto, @"^[^\s@]+@[^\s@]+\.[^\s@]+$");
    public static void Llenar(ComboBox combo, System.Data.DataTable tabla, string texto, string valor)
    {
        combo.DataSource = null;
        combo.DisplayMember = texto; combo.ValueMember = valor; combo.DataSource = tabla;
        combo.SelectedIndex = -1;
    }
    public static int IdCombo(ComboBox combo) => combo.SelectedValue is int i ? i : 0;
}
