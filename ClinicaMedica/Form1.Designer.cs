namespace ClinicaColas
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.GroupBox grpRegistro;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.Label lblEspecialidad;
        private System.Windows.Forms.ComboBox cboEspecialidad;
        private System.Windows.Forms.Button btnEncolar;

        private System.Windows.Forms.GroupBox grpCola;
        private System.Windows.Forms.Label lblTituloCola;
        private System.Windows.Forms.DataGridView dgvCola;
        private System.Windows.Forms.Button btnAtender;
        private System.Windows.Forms.Button btnVerSiguiente;
        private System.Windows.Forms.Button btnVaciarEspecialidad;
        private System.Windows.Forms.Button btnVerTodas;

        private System.Windows.Forms.Button btnVerAsignacion;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.ErrorProvider errorProvider; // Ícono de error (X)

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) { components.Dispose(); }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.grpRegistro = new System.Windows.Forms.GroupBox();
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblId = new System.Windows.Forms.Label();
            this.txtId = new System.Windows.Forms.TextBox();
            this.lblEspecialidad = new System.Windows.Forms.Label();
            this.cboEspecialidad = new System.Windows.Forms.ComboBox();
            this.btnEncolar = new System.Windows.Forms.Button();

            this.grpCola = new System.Windows.Forms.GroupBox();
            this.lblTituloCola = new System.Windows.Forms.Label();
            this.dgvCola = new System.Windows.Forms.DataGridView();
            this.btnAtender = new System.Windows.Forms.Button();
            this.btnVerSiguiente = new System.Windows.Forms.Button();
            this.btnVaciarEspecialidad = new System.Windows.Forms.Button();
            this.btnVerTodas = new System.Windows.Forms.Button();

            this.btnVerAsignacion = new System.Windows.Forms.Button();
            this.lblEstado = new System.Windows.Forms.Label();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);

            this.grpRegistro.SuspendLayout();
            this.grpCola.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCola)).BeginInit();
            this.SuspendLayout();

            // --- Form ---
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Text = "Clínica - Colas por Especialidad";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.MinimumSize = new System.Drawing.Size(860, 600);
            this.BackColor = System.Drawing.Color.WhiteSmoke;

            // ErrorProvider (ícono X)
            this.errorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider.ContainerControl = this;

            // --- grpRegistro ---
            this.grpRegistro.Text = "Registro de paciente";
            this.grpRegistro.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                                                | System.Windows.Forms.AnchorStyles.Right)));
            this.grpRegistro.Location = new System.Drawing.Point(16, 16);
            this.grpRegistro.Size = new System.Drawing.Size(810, 130);

            // lblNombre
            this.lblNombre.Text = "Nombre:";
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(16, 32);

            // txtNombre
            this.txtNombre.Location = new System.Drawing.Point(90, 28);
            this.txtNombre.Size = new System.Drawing.Size(230, 23);
            this.txtNombre.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));

            // lblId
            this.lblId.Text = "Cédula:";
            this.lblId.AutoSize = true;
            this.lblId.Location = new System.Drawing.Point(340, 32);

            // txtId
            this.txtId.Location = new System.Drawing.Point(412, 28);
            this.txtId.Size = new System.Drawing.Size(180, 23);

            // lblEspecialidad
            this.lblEspecialidad.Text = "Especialidad:";
            this.lblEspecialidad.AutoSize = true;
            this.lblEspecialidad.Location = new System.Drawing.Point(16, 72);

            // cboEspecialidad
            this.cboEspecialidad.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboEspecialidad.Location = new System.Drawing.Point(90, 68);
            this.cboEspecialidad.Size = new System.Drawing.Size(230, 23);
            this.cboEspecialidad.SelectedIndexChanged += new System.EventHandler(this.cboEspecialidad_SelectedIndexChanged);

            // btnEncolar
            this.btnEncolar.Text = "Encolar";
            this.btnEncolar.Location = new System.Drawing.Point(612, 28);
            this.btnEncolar.Size = new System.Drawing.Size(170, 30);
            this.btnEncolar.BackColor = System.Drawing.Color.FromArgb(60, 130, 80);
            this.btnEncolar.ForeColor = System.Drawing.Color.White;
            this.btnEncolar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEncolar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEncolar.Click += new System.EventHandler(this.btnEncolar_Click);

            // agregar controles a grpRegistro
            this.grpRegistro.Controls.Add(this.lblNombre);
            this.grpRegistro.Controls.Add(this.txtNombre);
            this.grpRegistro.Controls.Add(this.lblId);
            this.grpRegistro.Controls.Add(this.txtId);
            this.grpRegistro.Controls.Add(this.lblEspecialidad);
            this.grpRegistro.Controls.Add(this.cboEspecialidad);
            this.grpRegistro.Controls.Add(this.btnEncolar);

            // --- grpCola ---
            this.grpCola.Text = "Cola seleccionada";
            this.grpCola.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                                                | System.Windows.Forms.AnchorStyles.Left)
                                                | System.Windows.Forms.AnchorStyles.Right)));
            this.grpCola.Location = new System.Drawing.Point(16, 160);
            this.grpCola.Size = new System.Drawing.Size(810, 340);

            // lblTituloCola
            this.lblTituloCola.Text = "Cola de: (sin especialidad)";
            this.lblTituloCola.AutoSize = true;
            this.lblTituloCola.Location = new System.Drawing.Point(16, 28);

            // dgvCola
            this.dgvCola.Location = new System.Drawing.Point(16, 56);
            this.dgvCola.Size = new System.Drawing.Size(650, 260);
            this.dgvCola.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                                                | System.Windows.Forms.AnchorStyles.Left)
                                                | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvCola.AllowUserToAddRows = false;
            this.dgvCola.AllowUserToDeleteRows = false;
            this.dgvCola.ReadOnly = true;
            this.dgvCola.RowHeadersVisible = false;
            this.dgvCola.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCola.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            // btnAtender
            this.btnAtender.Text = "Atender (Dequeue)";
            this.btnAtender.Location = new System.Drawing.Point(680, 56);
            this.btnAtender.Size = new System.Drawing.Size(110, 36);
            this.btnAtender.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAtender.BackColor = System.Drawing.Color.FromArgb(40, 90, 160);
            this.btnAtender.ForeColor = System.Drawing.Color.White;
            this.btnAtender.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAtender.Click += new System.EventHandler(this.btnAtender_Click);

            // btnVerSiguiente
            this.btnVerSiguiente.Text = "Ver siguiente (Peek)";
            this.btnVerSiguiente.Location = new System.Drawing.Point(680, 104);
            this.btnVerSiguiente.Size = new System.Drawing.Size(110, 36);
            this.btnVerSiguiente.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnVerSiguiente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVerSiguiente.Click += new System.EventHandler(this.btnVerSiguiente_Click);

            // btnVaciarEspecialidad
            this.btnVaciarEspecialidad.Text = "Vaciar cola";
            this.btnVaciarEspecialidad.Location = new System.Drawing.Point(680, 152);
            this.btnVaciarEspecialidad.Size = new System.Drawing.Size(110, 36);
            this.btnVaciarEspecialidad.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnVaciarEspecialidad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVaciarEspecialidad.Click += new System.EventHandler(this.btnVaciarEspecialidad_Click);

            // btnVerTodas
            this.btnVerTodas.Text = "Ver todas las colas";
            this.btnVerTodas.Location = new System.Drawing.Point(680, 200);
            this.btnVerTodas.Size = new System.Drawing.Size(110, 36);
            this.btnVerTodas.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnVerTodas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVerTodas.Click += new System.EventHandler(this.btnVerTodas_Click);

            // agregar controles a grpCola
            this.grpCola.Controls.Add(this.lblTituloCola);
            this.grpCola.Controls.Add(this.dgvCola);
            this.grpCola.Controls.Add(this.btnAtender);
            this.grpCola.Controls.Add(this.btnVerSiguiente);
            this.grpCola.Controls.Add(this.btnVaciarEspecialidad);
            this.grpCola.Controls.Add(this.btnVerTodas);

            // btnVerAsignacion
            this.btnVerAsignacion.Text = "Ver asignación";
            this.btnVerAsignacion.Location = new System.Drawing.Point(16, 512);
            this.btnVerAsignacion.Size = new System.Drawing.Size(140, 32);
            this.btnVerAsignacion.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnVerAsignacion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVerAsignacion.Click += new System.EventHandler(this.btnVerAsignacion_Click);

            // lblEstado
            this.lblEstado.Text = "Listo.";
            this.lblEstado.AutoSize = true;
            this.lblEstado.Location = new System.Drawing.Point(176, 518);
            this.lblEstado.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));

            // Form controls
            this.Controls.Add(this.grpRegistro);
            this.Controls.Add(this.grpCola);
            this.Controls.Add(this.btnVerAsignacion);
            this.Controls.Add(this.lblEstado);

            // Eventos de teclado para entrada rápida
            this.txtNombre.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtNombre_KeyDown);
            this.txtId.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtId_KeyDown);
            // Validaciones en tiempo real y formato de nombre al perder foco
            this.txtNombre.TextChanged += new System.EventHandler(this.txtNombre_TextChangedValidacionNombre);
            this.txtId.TextChanged += new System.EventHandler(this.txtId_TextChangedValidacionId);
            this.txtNombre.Leave += new System.EventHandler(this.txtNombre_Leave);

            // Layout final
            this.ClientSize = new System.Drawing.Size(842, 561);

            this.grpRegistro.ResumeLayout(false);
            this.grpRegistro.PerformLayout();
            this.grpCola.ResumeLayout(false);
            this.grpCola.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCola)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
