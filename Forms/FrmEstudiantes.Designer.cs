// Diseño visual editable en Windows Forms Designer.
namespace AvanceFinal_SistemaGestionEstudiante.Forms;
public partial class FrmEstudiantes
{
    private System.ComponentModel.IContainer? components = null;
private Panel panelCampos = null!;
private Panel panelLista = null!;
private Label lblTitulo = null!;
private DataGridView tabla = null!;
private TextBox buscar = null!;
private TextBox cedula = null!;
private Label lblcedula = null!;
private TextBox nombre = null!;
private Label lblnombre = null!;
private NumericUpDown edad = null!;
private Label lbledad = null!;
private TextBox correo = null!;
private Label lblcorreo = null!;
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
lblTitulo.Name = "lblTitulo"; lblTitulo.Text = "Estudiantes"; lblTitulo.Font = new Font("Segoe UI", 20F, FontStyle.Bold); lblTitulo.ForeColor = Color.FromArgb(0, 111, 108); lblTitulo.Location = new Point(20, 16); lblTitulo.Size = new Size(345, 48);
panelCampos.Controls.Add(lblTitulo);
lblcedula = new Label(); lblcedula.Name = "lblcedula"; lblcedula.Text = "Cédula"; lblcedula.Location = new Point(22, 80); lblcedula.Size = new Size(330, 25); lblcedula.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
cedula = new TextBox(); cedula.Name = "cedula"; cedula.Location = new Point(22, 107); cedula.Size = new Size(330, 31); cedula.Font = new Font("Segoe UI", 11F);
panelCampos.Controls.Add(lblcedula); panelCampos.Controls.Add(cedula);
lblnombre = new Label(); lblnombre.Name = "lblnombre"; lblnombre.Text = "Nombre completo"; lblnombre.Location = new Point(22, 164); lblnombre.Size = new Size(330, 25); lblnombre.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
nombre = new TextBox(); nombre.Name = "nombre"; nombre.Location = new Point(22, 191); nombre.Size = new Size(330, 31); nombre.Font = new Font("Segoe UI", 11F);
panelCampos.Controls.Add(lblnombre); panelCampos.Controls.Add(nombre);
lbledad = new Label(); lbledad.Name = "lbledad"; lbledad.Text = "Edad"; lbledad.Location = new Point(22, 248); lbledad.Size = new Size(330, 25); lbledad.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
edad = new NumericUpDown(); edad.Name = "edad"; edad.Location = new Point(22, 275); edad.Size = new Size(330, 31); edad.Font = new Font("Segoe UI", 11F);
panelCampos.Controls.Add(lbledad); panelCampos.Controls.Add(edad);
lblcorreo = new Label(); lblcorreo.Name = "lblcorreo"; lblcorreo.Text = "Correo electrónico"; lblcorreo.Location = new Point(22, 332); lblcorreo.Size = new Size(330, 25); lblcorreo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
correo = new TextBox(); correo.Name = "correo"; correo.Location = new Point(22, 359); correo.Size = new Size(330, 31); correo.Font = new Font("Segoe UI", 11F);
panelCampos.Controls.Add(lblcorreo); panelCampos.Controls.Add(correo);
lblbloque = new Label(); lblbloque.Name = "lblbloque"; lblbloque.Text = "Bloque (Ingeniería en Sistemas)"; lblbloque.Location = new Point(22, 416); lblbloque.Size = new Size(330, 25); lblbloque.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
bloque = new NumericUpDown(); bloque.Name = "bloque"; bloque.Location = new Point(22, 443); bloque.Size = new Size(330, 31); bloque.Font = new Font("Segoe UI", 11F);
panelCampos.Controls.Add(lblbloque); panelCampos.Controls.Add(bloque);
btnGuardar = new Button(); btnGuardar.Name = "btnGuardar"; btnGuardar.Text = "Guardar"; btnGuardar.Location = new Point(20,520); btnGuardar.Size = new Size(155, 39); btnGuardar.BackColor = Color.FromArgb(0, 111, 108); btnGuardar.ForeColor = Color.White; btnGuardar.FlatStyle = FlatStyle.Flat; btnGuardar.Font = new Font("Segoe UI", 10F, FontStyle.Bold); panelCampos.Controls.Add(btnGuardar);
btnEliminar = new Button(); btnEliminar.Name = "btnEliminar"; btnEliminar.Text = "Eliminar"; btnEliminar.Location = new Point(195,520); btnEliminar.Size = new Size(155, 39); btnEliminar.BackColor = Color.FromArgb(0, 111, 108); btnEliminar.ForeColor = Color.White; btnEliminar.FlatStyle = FlatStyle.Flat; btnEliminar.Font = new Font("Segoe UI", 10F, FontStyle.Bold); panelCampos.Controls.Add(btnEliminar);
btnLimpiar = new Button(); btnLimpiar.Name = "btnLimpiar"; btnLimpiar.Text = "Limpiar"; btnLimpiar.Location = new Point(20,568); btnLimpiar.Size = new Size(155, 39); btnLimpiar.BackColor = Color.FromArgb(0, 111, 108); btnLimpiar.ForeColor = Color.White; btnLimpiar.FlatStyle = FlatStyle.Flat; btnLimpiar.Font = new Font("Segoe UI", 10F, FontStyle.Bold); panelCampos.Controls.Add(btnLimpiar);
tabla.Name = "tabla"; tabla.Dock = DockStyle.Fill; tabla.ReadOnly = true; tabla.AllowUserToAddRows = false; tabla.AllowUserToDeleteRows = false; tabla.MultiSelect = false; tabla.SelectionMode = DataGridViewSelectionMode.FullRowSelect; tabla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells; tabla.BackgroundColor = Color.White; tabla.RowHeadersVisible = false;
panelLista.Controls.Add(tabla);
buscar = new TextBox(); buscar.Name = "buscar"; buscar.Dock = DockStyle.Top; buscar.Height = 36; buscar.Font = new Font("Segoe UI", 11F); buscar.PlaceholderText = "Buscar por cédula o nombre"; panelLista.Controls.Add(buscar);
Controls.Add(panelLista); Controls.Add(panelCampos);
((System.ComponentModel.ISupportInitialize)tabla).EndInit(); panelCampos.ResumeLayout(false); panelLista.ResumeLayout(false); ResumeLayout(false);
    }
}
