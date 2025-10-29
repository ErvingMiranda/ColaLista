using System.Windows.Forms;

namespace ListasWinFormsDemo
{
    partial class FormAyuda
    {
        private System.ComponentModel.IContainer components = null;
        private TabControl tabs;
        private TabPage tabAsignacion;
        private TabPage tabGlosario;
        private RichTextBox txtAsignacion;
        private RichTextBox txtGlosario;
        private Button btnCerrar;
        private Panel pnlBottom; // nuevo panel inferior para alojar botón

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.Text = "Ayuda";
            this.MinimumSize = new System.Drawing.Size(680, 520);
            this.StartPosition = FormStartPosition.CenterParent;

            // TabControl
            this.tabs = new TabControl
            {
                Dock = DockStyle.Fill,
                Padding = new System.Drawing.Point(12, 6)
            };

            // Tab Asignación
            this.tabAsignacion = new TabPage { Text = "Asignación", Padding = new Padding(8) };
            this.txtAsignacion = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                DetectUrls = false,
                WordWrap = true,
                ScrollBars = RichTextBoxScrollBars.Vertical
            };
            this.tabAsignacion.Controls.Add(this.txtAsignacion);

            // Tab Glosario
            this.tabGlosario = new TabPage { Text = "Glosario", Padding = new Padding(8) };
            this.txtGlosario = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                DetectUrls = false,
                WordWrap = true,
                ScrollBars = RichTextBoxScrollBars.Vertical
            };
            this.tabGlosario.Controls.Add(this.txtGlosario);

            this.tabs.Controls.Add(this.tabAsignacion);
            this.tabs.Controls.Add(this.tabGlosario);

            // Panel inferior para botón Cerrar
            this.pnlBottom = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 56,
                Padding = new Padding(10)
            };

            // Botón Cerrar
            this.btnCerrar = new Button
            {
                Text = "Cerrar",
                Width = 100,
                Height = 32,
                Anchor = AnchorStyles.Right | AnchorStyles.Top,
                Left = 664 - 100 - 20, // se reajusta en Resize
                Top = 12
            };
            this.btnCerrar.Click += (s, e) => this.Close();

            this.pnlBottom.Controls.Add(this.btnCerrar);

            // Form
            this.ClientSize = new System.Drawing.Size(664, 484);
            this.Controls.Add(this.tabs);
            this.Controls.Add(this.pnlBottom);

            // mantener posición del botón en cambios de tamaño
            this.Resize += (s, e) =>
            {
                this.btnCerrar.Left = this.ClientSize.Width - this.btnCerrar.Width - 20;
            };
        }
    }
}
