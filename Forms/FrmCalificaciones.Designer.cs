// Diseño visual editable en Windows Forms Designer.
namespace AvanceFinal_SistemaGestionEstudiante.Forms;
public partial class FrmCalificaciones
{
    private System.ComponentModel.IContainer? components = null;
private Panel panelCampos = null!;
private Panel panelLista = null!;
private Label lblTitulo = null!;
private DataGridView tabla = null!;
private ComboBox estudiantes = null!;
private Label lblestudiantes = null!;
private ComboBox materias = null!;
private Label lblmaterias = null!;
private NumericUpDown nota = null!;
private Label lblnota = null!;
private Button btnGuardar = null!;
private Button btnEliminar = null!;
private Button btnCargarTodo = null!;
    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }
    private void InitializeComponent()
    {
        SuspendLayout();
panelCampos = new Panel(); panelLista = new Panel(); lblTitulo = new Label(); tabla = new DataGridView();
panelCampos.SuspendLayout(); panelLista.SuspendLayout(); ((System.ComponentModel.ISupportInitialize)tabla).BeginInit();
BackColor = Color.FromArgb(247, 250, 252); Size = new Size(1160, 660); Dock = DockStyle.Fill;
panelCampos.Name = "panelCampos"; panelCampos.Dock = DockStyle.Left; panelCampos.Width = 390; panelCampos.BackColor = Color.White; panelCampos.AutoScroll = true; panelCampos.Padding = new Padding(12);
panelLista.Name = "panelLista"; panelLista.Dock = DockStyle.Fill; panelLista.BackColor = Color.White; panelLista.Padding = new Padding(12);
lblTitulo.Name = "lblTitulo"; lblTitulo.Text = "Asignar notas"; lblTitulo.Font = new Font("Segoe UI", 20F, FontStyle.Bold); lblTitulo.ForeColor = Color.FromArgb(0, 111, 108); lblTitulo.Location = new Point(20, 16); lblTitulo.Size = new Size(345, 48);
panelCampos.Controls.Add(lblTitulo);
lblestudiantes = new Label(); lblestudiantes.Name = "lblestudiantes"; lblestudiantes.Text = "Estudiante"; lblestudiantes.Location = new Point(22, 80); lblestudiantes.Size = new Size(330, 25); lblestudiantes.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
estudiantes = new ComboBox(); estudiantes.Name = "estudiantes"; estudiantes.Location = new Point(22, 107); estudiantes.Size = new Size(330, 31); estudiantes.Font = new Font("Segoe UI", 11F);
estudiantes.DropDownStyle = ComboBoxStyle.DropDownList;
panelCampos.Controls.Add(lblestudiantes); panelCampos.Controls.Add(estudiantes);
lblmaterias = new Label(); lblmaterias.Name = "lblmaterias"; lblmaterias.Text = "Materia"; lblmaterias.Location = new Point(22, 164); lblmaterias.Size = new Size(330, 25); lblmaterias.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
materias = new ComboBox(); materias.Name = "materias"; materias.Location = new Point(22, 191); materias.Size = new Size(330, 31); materias.Font = new Font("Segoe UI", 11F);
materias.DropDownStyle = ComboBoxStyle.DropDownList;
panelCampos.Controls.Add(lblmaterias); panelCampos.Controls.Add(materias);
lblnota = new Label(); lblnota.Name = "lblnota"; lblnota.Text = "Nota final (0 a 100)"; lblnota.Location = new Point(22, 248); lblnota.Size = new Size(330, 25); lblnota.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
nota = new NumericUpDown(); nota.Name = "nota"; nota.Location = new Point(22, 275); nota.Size = new Size(330, 31); nota.Font = new Font("Segoe UI", 11F);
panelCampos.Controls.Add(lblnota); panelCampos.Controls.Add(nota);
btnGuardar = new Button(); btnGuardar.Name = "btnGuardar"; btnGuardar.Text = "Guardar nota"; btnGuardar.Location = new Point(20,355); btnGuardar.Size = new Size(155, 39); btnGuardar.BackColor = Color.FromArgb(0, 111, 108); btnGuardar.ForeColor = Color.White; btnGuardar.FlatStyle = FlatStyle.Flat; btnGuardar.Font = new Font("Segoe UI", 10F, FontStyle.Bold); panelCampos.Controls.Add(btnGuardar);
btnEliminar = new Button(); btnEliminar.Name = "btnEliminar"; btnEliminar.Text = "Eliminar nota"; btnEliminar.Location = new Point(195,355); btnEliminar.Size = new Size(155, 39); btnEliminar.BackColor = Color.FromArgb(0, 111, 108); btnEliminar.ForeColor = Color.White; btnEliminar.FlatStyle = FlatStyle.Flat; btnEliminar.Font = new Font("Segoe UI", 10F, FontStyle.Bold); panelCampos.Controls.Add(btnEliminar);
btnCargarTodo = new Button(); btnCargarTodo.Name = "btnCargarTodo"; btnCargarTodo.Text = "Actualizar"; btnCargarTodo.Location = new Point(20,404); btnCargarTodo.Size = new Size(155, 39); btnCargarTodo.BackColor = Color.FromArgb(0, 111, 108); btnCargarTodo.ForeColor = Color.White; btnCargarTodo.FlatStyle = FlatStyle.Flat; btnCargarTodo.Font = new Font("Segoe UI", 10F, FontStyle.Bold); panelCampos.Controls.Add(btnCargarTodo);
tabla.Name = "tabla"; tabla.Dock = DockStyle.Fill; tabla.ReadOnly = true; tabla.AllowUserToAddRows = false; tabla.AllowUserToDeleteRows = false; tabla.MultiSelect = false; tabla.SelectionMode = DataGridViewSelectionMode.FullRowSelect; tabla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells; tabla.BackgroundColor = Color.White; tabla.RowHeadersVisible = false;
panelLista.Controls.Add(tabla);
Controls.Add(panelLista); Controls.Add(panelCampos);
((System.ComponentModel.ISupportInitialize)tabla).EndInit(); panelCampos.ResumeLayout(false); panelLista.ResumeLayout(false); ResumeLayout(false);
    }
}
