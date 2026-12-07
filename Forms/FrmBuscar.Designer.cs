// Diseño visual editable en Windows Forms Designer.
namespace AvanceFinal_SistemaGestionEstudiante.Forms;
public partial class FrmBuscar
{
    private System.ComponentModel.IContainer? components = null;
private Panel panelCampos = null!;
private Panel panelLista = null!;
private Label lblTitulo = null!;
private DataGridView tabla = null!;
private TextBox buscar = null!;
private Button btnCargar = null!;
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
lblTitulo.Name = "lblTitulo"; lblTitulo.Text = "Buscar estudiante"; lblTitulo.Font = new Font("Segoe UI", 20F, FontStyle.Bold); lblTitulo.ForeColor = Color.FromArgb(0, 111, 108); lblTitulo.Location = new Point(20, 16); lblTitulo.Size = new Size(345, 48);
panelCampos.Controls.Add(lblTitulo);
btnCargar = new Button(); btnCargar.Name = "btnCargar"; btnCargar.Text = "Buscar"; btnCargar.Location = new Point(20,100); btnCargar.Size = new Size(155, 39); btnCargar.BackColor = Color.FromArgb(0, 111, 108); btnCargar.ForeColor = Color.White; btnCargar.FlatStyle = FlatStyle.Flat; btnCargar.Font = new Font("Segoe UI", 10F, FontStyle.Bold); panelCampos.Controls.Add(btnCargar);
tabla.Name = "tabla"; tabla.Dock = DockStyle.Fill; tabla.ReadOnly = true; tabla.AllowUserToAddRows = false; tabla.AllowUserToDeleteRows = false; tabla.MultiSelect = false; tabla.SelectionMode = DataGridViewSelectionMode.FullRowSelect; tabla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells; tabla.BackgroundColor = Color.White; tabla.RowHeadersVisible = false;
panelLista.Controls.Add(tabla);
buscar = new TextBox(); buscar.Name = "buscar"; buscar.Dock = DockStyle.Top; buscar.Height = 36; buscar.Font = new Font("Segoe UI", 11F); buscar.PlaceholderText = "Buscar por cédula o nombre"; panelLista.Controls.Add(buscar);
panelCampos.Visible = false; panelCampos.Width = 0; buscar.Dock = DockStyle.None; buscar.Location = new Point(18, 90); buscar.Size = new Size(360, 32); panelLista.Controls.Add(buscar);
panelCampos.Controls.Remove(btnCargar); panelLista.Controls.Add(btnCargar); btnCargar.Location = new Point(390, 90);
tabla.Dock = DockStyle.None; tabla.Location = new Point(16, 145); tabla.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right; tabla.Size = new Size(1090, 470);
lblTitulo.Parent = panelLista; lblTitulo.Location = new Point(20,16);
Controls.Add(panelLista); Controls.Add(panelCampos);
((System.ComponentModel.ISupportInitialize)tabla).EndInit(); panelCampos.ResumeLayout(false); panelLista.ResumeLayout(false); ResumeLayout(false);
    }
}
