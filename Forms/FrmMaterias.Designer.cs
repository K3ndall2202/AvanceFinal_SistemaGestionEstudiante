// Diseño visual editable en Windows Forms Designer.
namespace AvanceFinal_SistemaGestionEstudiante.Forms;
public partial class FrmMaterias
{
    private System.ComponentModel.IContainer? components = null;
private Panel panelCampos = null!;
private Panel panelLista = null!;
private Label lblTitulo = null!;
private DataGridView tabla = null!;
private TextBox codigo = null!;
private Label lblcodigo = null!;
private TextBox nombre = null!;
private Label lblnombre = null!;
private NumericUpDown bloque = null!;
private Label lblbloque = null!;
private Button btnGuardar = null!;
private Button btnEliminar = null!;
private Button btnLimpiar = null!;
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
lblTitulo.Name = "lblTitulo"; lblTitulo.Text = "Materias"; lblTitulo.Font = new Font("Segoe UI", 20F, FontStyle.Bold); lblTitulo.ForeColor = Color.FromArgb(0, 111, 108); lblTitulo.Location = new Point(20, 16); lblTitulo.Size = new Size(345, 48);
panelCampos.Controls.Add(lblTitulo);
lblcodigo = new Label(); lblcodigo.Name = "lblcodigo"; lblcodigo.Text = "Código de materia"; lblcodigo.Location = new Point(22, 80); lblcodigo.Size = new Size(330, 25); lblcodigo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
codigo = new TextBox(); codigo.Name = "codigo"; codigo.Location = new Point(22, 107); codigo.Size = new Size(330, 31); codigo.Font = new Font("Segoe UI", 11F);
panelCampos.Controls.Add(lblcodigo); panelCampos.Controls.Add(codigo);
lblnombre = new Label(); lblnombre.Name = "lblnombre"; lblnombre.Text = "Nombre de la materia"; lblnombre.Location = new Point(22, 164); lblnombre.Size = new Size(330, 25); lblnombre.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
nombre = new TextBox(); nombre.Name = "nombre"; nombre.Location = new Point(22, 191); nombre.Size = new Size(330, 31); nombre.Font = new Font("Segoe UI", 11F);
panelCampos.Controls.Add(lblnombre); panelCampos.Controls.Add(nombre);
lblbloque = new Label(); lblbloque.Name = "lblbloque"; lblbloque.Text = "Bloque (Ingeniería en Sistemas)"; lblbloque.Location = new Point(22, 248); lblbloque.Size = new Size(330, 25); lblbloque.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
bloque = new NumericUpDown(); bloque.Name = "bloque"; bloque.Location = new Point(22, 275); bloque.Size = new Size(330, 31); bloque.Font = new Font("Segoe UI", 11F);
panelCampos.Controls.Add(lblbloque); panelCampos.Controls.Add(bloque);
btnGuardar = new Button(); btnGuardar.Name = "btnGuardar"; btnGuardar.Text = "Guardar"; btnGuardar.Location = new Point(20,352); btnGuardar.Size = new Size(155, 39); btnGuardar.BackColor = Color.FromArgb(0, 111, 108); btnGuardar.ForeColor = Color.White; btnGuardar.FlatStyle = FlatStyle.Flat; btnGuardar.Font = new Font("Segoe UI", 10F, FontStyle.Bold); panelCampos.Controls.Add(btnGuardar);
btnEliminar = new Button(); btnEliminar.Name = "btnEliminar"; btnEliminar.Text = "Eliminar"; btnEliminar.Location = new Point(195,352); btnEliminar.Size = new Size(155, 39); btnEliminar.BackColor = Color.FromArgb(0, 111, 108); btnEliminar.ForeColor = Color.White; btnEliminar.FlatStyle = FlatStyle.Flat; btnEliminar.Font = new Font("Segoe UI", 10F, FontStyle.Bold); panelCampos.Controls.Add(btnEliminar);
btnLimpiar = new Button(); btnLimpiar.Name = "btnLimpiar"; btnLimpiar.Text = "Limpiar"; btnLimpiar.Location = new Point(20,400); btnLimpiar.Size = new Size(155, 39); btnLimpiar.BackColor = Color.FromArgb(0, 111, 108); btnLimpiar.ForeColor = Color.White; btnLimpiar.FlatStyle = FlatStyle.Flat; btnLimpiar.Font = new Font("Segoe UI", 10F, FontStyle.Bold); panelCampos.Controls.Add(btnLimpiar);
tabla.Name = "tabla"; tabla.Dock = DockStyle.Fill; tabla.ReadOnly = true; tabla.AllowUserToAddRows = false; tabla.AllowUserToDeleteRows = false; tabla.MultiSelect = false; tabla.SelectionMode = DataGridViewSelectionMode.FullRowSelect; tabla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells; tabla.BackgroundColor = Color.White; tabla.RowHeadersVisible = false;
panelLista.Controls.Add(tabla);
Controls.Add(panelLista); Controls.Add(panelCampos);
((System.ComponentModel.ISupportInitialize)tabla).EndInit(); panelCampos.ResumeLayout(false); panelLista.ResumeLayout(false); ResumeLayout(false);
    }
}
