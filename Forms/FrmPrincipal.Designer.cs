// Formulario principal con controles independientes editables en el Diseñador de Windows Forms.
// Sin TableLayoutPanel: no aparecen líneas de cuadrícula entre las tarjetas.
namespace AvanceFinal_SistemaGestionEstudiante.Forms;

public partial class FrmPrincipal
{
    private System.ComponentModel.IContainer? components = null;
    private Panel panelCabecera = null!;
    private Panel panelMenu = null!;
    private Panel panelContenido = null!;
    private Panel panelInicio = null!;
    private Label lblCabecera = null!;
    private Label lblDescripcion = null!;
    private Label lblBienvenida = null!;
    private Button btnInicio = null!;
    private Button btnEstudiantes = null!;
    private Button btnMaterias = null!;
    private Button btnNotas = null!;
    private Button btnReportes = null!;
    private Button btnBuscar = null!;
    private Button btnSalir = null!;
    private Button tarEstudiantes = null!;
    private Button tarMaterias = null!;
    private Button tarNotas = null!;
    private Button tarReportes = null!;
    private Button tarBuscar = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        panelCabecera = new Panel();
        lblCabecera = new Label();
        lblDescripcion = new Label();
        panelMenu = new Panel();
        btnInicio = new Button();
        btnEstudiantes = new Button();
        btnMaterias = new Button();
        btnNotas = new Button();
        btnReportes = new Button();
        btnBuscar = new Button();
        btnSalir = new Button();
        panelContenido = new Panel();
        panelInicio = new Panel();
        lblBienvenida = new Label();
        tarEstudiantes = new Button();
        tarMaterias = new Button();
        tarNotas = new Button();
        tarReportes = new Button();
        tarBuscar = new Button();
        panelCabecera.SuspendLayout();
        panelMenu.SuspendLayout();
        panelContenido.SuspendLayout();
        panelInicio.SuspendLayout();
        SuspendLayout();
        // 
        // panelCabecera
        // 
        panelCabecera.BackColor = Color.FromArgb(226, 244, 242);
        panelCabecera.Controls.Add(lblCabecera);
        panelCabecera.Controls.Add(lblDescripcion);
        panelCabecera.Dock = DockStyle.Top;
        panelCabecera.Location = new Point(0, 0);
        panelCabecera.Name = "panelCabecera";
        panelCabecera.Size = new Size(1260, 98);
        panelCabecera.TabIndex = 2;
        // 
        // lblCabecera
        // 
        lblCabecera.AutoSize = true;
        lblCabecera.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
        lblCabecera.ForeColor = Color.FromArgb(0, 111, 108);
        lblCabecera.Location = new Point(30, 10);
        lblCabecera.Name = "lblCabecera";
        lblCabecera.Size = new Size(629, 57);
        lblCabecera.TabIndex = 0;
        lblCabecera.Text = "Sistema de Gestión Académica";
        // 
        // lblDescripcion
        // 
        lblDescripcion.AutoSize = true;
        lblDescripcion.Font = new Font("Segoe UI", 11F);
        lblDescripcion.Location = new Point(32, 64);
        lblDescripcion.Name = "lblDescripcion";
        lblDescripcion.Size = new Size(479, 25);
        lblDescripcion.TabIndex = 1;
        lblDescripcion.Text = "Administración de estudiantes, materias y calificaciones";
        // 
        // panelMenu
        // 
        panelMenu.BackColor = Color.White;
        panelMenu.Controls.Add(btnInicio);
        panelMenu.Controls.Add(btnEstudiantes);
        panelMenu.Controls.Add(btnMaterias);
        panelMenu.Controls.Add(btnNotas);
        panelMenu.Controls.Add(btnReportes);
        panelMenu.Controls.Add(btnBuscar);
        panelMenu.Controls.Add(btnSalir);
        panelMenu.Dock = DockStyle.Top;
        panelMenu.Location = new Point(0, 98);
        panelMenu.Name = "panelMenu";
        panelMenu.Size = new Size(1260, 56);
        panelMenu.TabIndex = 1;
        // 
        // btnInicio
        // 
        btnInicio.BackColor = Color.White;
        btnInicio.FlatStyle = FlatStyle.Flat;
        btnInicio.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnInicio.ForeColor = Color.FromArgb(25, 67, 92);
        btnInicio.Location = new Point(12, 10);
        btnInicio.Name = "btnInicio";
        btnInicio.Size = new Size(116, 34);
        btnInicio.TabIndex = 0;
        btnInicio.Text = "Inicio";
        btnInicio.UseVisualStyleBackColor = false;
        // 
        // btnEstudiantes
        // 
        btnEstudiantes.BackColor = Color.White;
        btnEstudiantes.FlatStyle = FlatStyle.Flat;
        btnEstudiantes.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnEstudiantes.ForeColor = Color.FromArgb(25, 67, 92);
        btnEstudiantes.Location = new Point(136, 10);
        btnEstudiantes.Name = "btnEstudiantes";
        btnEstudiantes.Size = new Size(116, 34);
        btnEstudiantes.TabIndex = 1;
        btnEstudiantes.Text = "Estudiantes";
        btnEstudiantes.UseVisualStyleBackColor = false;
        // 
        // btnMaterias
        // 
        btnMaterias.BackColor = Color.White;
        btnMaterias.FlatStyle = FlatStyle.Flat;
        btnMaterias.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnMaterias.ForeColor = Color.FromArgb(25, 67, 92);
        btnMaterias.Location = new Point(260, 10);
        btnMaterias.Name = "btnMaterias";
        btnMaterias.Size = new Size(116, 34);
        btnMaterias.TabIndex = 2;
        btnMaterias.Text = "Materias";
        btnMaterias.UseVisualStyleBackColor = false;
        // 
        // btnNotas
        // 
        btnNotas.BackColor = Color.White;
        btnNotas.FlatStyle = FlatStyle.Flat;
        btnNotas.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnNotas.ForeColor = Color.FromArgb(25, 67, 92);
        btnNotas.Location = new Point(384, 10);
        btnNotas.Name = "btnNotas";
        btnNotas.Size = new Size(148, 34);
        btnNotas.TabIndex = 3;
        btnNotas.Text = "Asignar notas";
        btnNotas.UseVisualStyleBackColor = false;
        // 
        // btnReportes
        // 
        btnReportes.BackColor = Color.White;
        btnReportes.FlatStyle = FlatStyle.Flat;
        btnReportes.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnReportes.ForeColor = Color.FromArgb(25, 67, 92);
        btnReportes.Location = new Point(540, 10);
        btnReportes.Name = "btnReportes";
        btnReportes.Size = new Size(116, 34);
        btnReportes.TabIndex = 4;
        btnReportes.Text = "Reportes";
        btnReportes.UseVisualStyleBackColor = false;
        // 
        // btnBuscar
        // 
        btnBuscar.BackColor = Color.White;
        btnBuscar.FlatStyle = FlatStyle.Flat;
        btnBuscar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnBuscar.ForeColor = Color.FromArgb(25, 67, 92);
        btnBuscar.Location = new Point(664, 10);
        btnBuscar.Name = "btnBuscar";
        btnBuscar.Size = new Size(148, 34);
        btnBuscar.TabIndex = 5;
        btnBuscar.Text = "Buscar estudiante";
        btnBuscar.UseVisualStyleBackColor = false;
        // 
        // btnSalir
        // 
        btnSalir.BackColor = Color.White;
        btnSalir.FlatStyle = FlatStyle.Flat;
        btnSalir.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnSalir.ForeColor = Color.FromArgb(25, 67, 92);
        btnSalir.Location = new Point(820, 10);
        btnSalir.Name = "btnSalir";
        btnSalir.Size = new Size(116, 34);
        btnSalir.TabIndex = 6;
        btnSalir.Text = "Salir";
        btnSalir.UseVisualStyleBackColor = false;
        // 
        // panelContenido
        // 
        panelContenido.BackColor = Color.FromArgb(247, 250, 252);
        panelContenido.Controls.Add(panelInicio);
        panelContenido.Dock = DockStyle.Fill;
        panelContenido.Location = new Point(0, 154);
        panelContenido.Name = "panelContenido";
        panelContenido.Size = new Size(1260, 656);
        panelContenido.TabIndex = 0;
        // 
        // panelInicio
        // 
        panelInicio.AutoScroll = true;
        panelInicio.BackColor = Color.FromArgb(247, 250, 252);
        panelInicio.Controls.Add(lblBienvenida);
        panelInicio.Controls.Add(tarEstudiantes);
        panelInicio.Controls.Add(tarMaterias);
        panelInicio.Controls.Add(tarNotas);
        panelInicio.Controls.Add(tarReportes);
        panelInicio.Controls.Add(tarBuscar);
        panelInicio.Dock = DockStyle.Fill;
        panelInicio.Location = new Point(0, 0);
        panelInicio.Name = "panelInicio";
        panelInicio.Size = new Size(1260, 656);
        panelInicio.TabIndex = 0;
        // 
        // lblBienvenida
        // 
        lblBienvenida.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblBienvenida.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblBienvenida.ForeColor = Color.FromArgb(25, 67, 92);
        lblBienvenida.Location = new Point(36, 24);
        lblBienvenida.Name = "lblBienvenida";
        lblBienvenida.Size = new Size(2190, 98);
        lblBienvenida.TabIndex = 0;
        lblBienvenida.Text = "Bienvenido\nSeleccione una opción para comenzar.";
        lblBienvenida.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // tarEstudiantes
        // 
        tarEstudiantes.BackColor = Color.FromArgb(226, 243, 255);
        tarEstudiantes.FlatStyle = FlatStyle.Flat;
        tarEstudiantes.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        tarEstudiantes.ForeColor = Color.FromArgb(25, 67, 92);
        tarEstudiantes.Location = new Point(36, 142);
        tarEstudiantes.Name = "tarEstudiantes";
        tarEstudiantes.Size = new Size(372, 210);
        tarEstudiantes.TabIndex = 1;
        tarEstudiantes.Text = "Estudiantes\n\nRegistrar, editar, eliminar y consultar estudiantes";
        tarEstudiantes.UseVisualStyleBackColor = false;
        // 
        // tarMaterias
        // 
        tarMaterias.BackColor = Color.FromArgb(255, 248, 224);
        tarMaterias.FlatStyle = FlatStyle.Flat;
        tarMaterias.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        tarMaterias.ForeColor = Color.FromArgb(25, 67, 92);
        tarMaterias.Location = new Point(444, 142);
        tarMaterias.Name = "tarMaterias";
        tarMaterias.Size = new Size(372, 210);
        tarMaterias.TabIndex = 2;
        tarMaterias.Text = "Materias\n\nGestionar materias por carrera y bloque";
        tarMaterias.UseVisualStyleBackColor = false;
        // 
        // tarNotas
        // 
        tarNotas.BackColor = Color.FromArgb(255, 235, 236);
        tarNotas.FlatStyle = FlatStyle.Flat;
        tarNotas.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        tarNotas.ForeColor = Color.FromArgb(25, 67, 92);
        tarNotas.Location = new Point(852, 142);
        tarNotas.Name = "tarNotas";
        tarNotas.Size = new Size(372, 210);
        tarNotas.TabIndex = 3;
        tarNotas.Text = "Asignar notas\n\nIngresar manualmente las calificaciones";
        tarNotas.UseVisualStyleBackColor = false;
        // 
        // tarReportes
        // 
        tarReportes.BackColor = Color.FromArgb(240, 234, 255);
        tarReportes.FlatStyle = FlatStyle.Flat;
        tarReportes.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        tarReportes.ForeColor = Color.FromArgb(25, 67, 92);
        tarReportes.Location = new Point(240, 384);
        tarReportes.Name = "tarReportes";
        tarReportes.Size = new Size(372, 210);
        tarReportes.TabIndex = 4;
        tarReportes.Text = "Reportes\n\nConsultar promedios y resultados";
        tarReportes.UseVisualStyleBackColor = false;
        // 
        // tarBuscar
        // 
        tarBuscar.BackColor = Color.FromArgb(224, 249, 249);
        tarBuscar.FlatStyle = FlatStyle.Flat;
        tarBuscar.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        tarBuscar.ForeColor = Color.FromArgb(25, 67, 92);
        tarBuscar.Location = new Point(648, 384);
        tarBuscar.Name = "tarBuscar";
        tarBuscar.Size = new Size(372, 210);
        tarBuscar.TabIndex = 5;
        tarBuscar.Text = "Buscar estudiante\n\nVer datos e historial de calificaciones";
        tarBuscar.UseVisualStyleBackColor = false;
        // 
        // FrmPrincipal
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(247, 250, 252);
        ClientSize = new Size(1260, 810);
        Controls.Add(panelContenido);
        Controls.Add(panelMenu);
        Controls.Add(panelCabecera);
        MinimumSize = new Size(1100, 700);
        Name = "FrmPrincipal";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Sistema de Gestión de Estudiantes - Avance Final";
        Load += FrmPrincipal_Load;
        panelCabecera.ResumeLayout(false);
        panelCabecera.PerformLayout();
        panelMenu.ResumeLayout(false);
        panelContenido.ResumeLayout(false);
        panelInicio.ResumeLayout(false);
        ResumeLayout(false);
    }
}
