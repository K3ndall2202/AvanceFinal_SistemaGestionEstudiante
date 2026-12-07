// Diseño visual editable en Windows Forms Designer.
namespace AvanceFinal_SistemaGestionEstudiante.Forms;
public partial class FrmReportes
{
    private System.ComponentModel.IContainer? components = null;
private Panel panelCampos = null!;
private Panel panelLista = null!;
private Label lblTitulo = null!;
private DataGridView tabla = null!;
private Label resumen = null!;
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
lblTitulo.Name = "lblTitulo"; lblTitulo.Text = "Reportes académicos"; lblTitulo.Font = new Font("Segoe UI", 20F, FontStyle.Bold); lblTitulo.ForeColor = Color.FromArgb(0, 111, 108); lblTitulo.Location = new Point(20, 16); lblTitulo.Size = new Size(345, 48);
panelCampos.Controls.Add(lblTitulo);
btnCargar = new Button(); btnCargar.Name = "btnCargar"; btnCargar.Text = "Actualizar"; btnCargar.Location = new Point(20,100); btnCargar.Size = new Size(155, 39); btnCargar.BackColor = Color.FromArgb(0, 111, 108); btnCargar.ForeColor = Color.White; btnCargar.FlatStyle = FlatStyle.Flat; btnCargar.Font = new Font("Segoe UI", 10F, FontStyle.Bold); panelCampos.Controls.Add(btnCargar);
tabla.Name = "tabla"; tabla.Dock = DockStyle.Fill; tabla.ReadOnly = true; tabla.AllowUserToAddRows = false; tabla.AllowUserToDeleteRows = false; tabla.MultiSelect = false; tabla.SelectionMode = DataGridViewSelectionMode.FullRowSelect; tabla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells; tabla.BackgroundColor = Color.White; tabla.RowHeadersVisible = false;
panelLista.Controls.Add(tabla);
panelCampos.Width = 230;
resumen = new Label(); resumen.Name = "resumen"; resumen.Dock = DockStyle.Top; resumen.Height = 55; resumen.Font = new Font("Segoe UI", 10F, FontStyle.Bold); panelLista.Controls.Add(resumen);
Controls.Add(panelLista); Controls.Add(panelCampos);
((System.ComponentModel.ISupportInitialize)tabla).EndInit(); panelCampos.ResumeLayout(false); panelLista.ResumeLayout(false); ResumeLayout(false);
    }
}
