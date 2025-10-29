using System.Windows.Forms; // Controles y componentes de Windows Forms

namespace ListasWinFormsDemo
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        // Controles del grupo de datos de entrada
        private GroupBox grupoDatos;
        private Label etiquetaNombre;
        private TextBox textoNombre;
        private Label etiquetaEdad;
        private TextBox textoEdad;
        private Label etiquetaIndice;
        private TextBox textoIndice;
        private TableLayoutPanel tablaDatos; // Distribución de los campos

        // Controles del grupo de acciones
        private GroupBox grupoAccion;
        private FlowLayoutPanel panelAcciones;
        private ComboBox comboAccion;
        private Button botonEjecutar;
        private Button botonAyuda;

        // Controles del grupo de vistas/listas
        private GroupBox grupoVistas;
        private TableLayoutPanel tablaVistas;
        private Panel panelOriginal;
        private Panel panelEditada; // Antes: panTrabajo
        private Panel panelOrdenada;
        private Panel panelCopia;
        private Label etiquetaOriginal;
        private Label etiquetaEditada; // Antes: lblTrabajo
        private Label etiquetaOrdenada;
        private Label etiquetaCopia;
        private ListBox listaOriginal;
        private ListBox listaEditada; // Antes: lstTrabajo
        private ListBox listaOrdenada;
        private ListBox listaCopia;
        private Label etiquetaTotalEditada; // Antes: lblCountTrabajo

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            // ======= FORM =======
            this.Text = "Operaciones con listas";
            this.MinimumSize = new System.Drawing.Size(1060, 660);
            this.StartPosition = FormStartPosition.CenterScreen;

            // ======= GRUPO DATOS =======
            this.grupoDatos = new GroupBox { Text = "Datos de entrada", Dock = DockStyle.Top, Height = 92, Padding = new Padding(10) };

            // Tabla para organizar Nombre, Edad e Índice
            this.tablaDatos = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 6,
                RowCount = 1,
                Padding = new Padding(0),
            };
            this.tablaDatos.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize)); // Etiqueta Nombre
            this.tablaDatos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F)); // Texto Nombre
            this.tablaDatos.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize)); // Etiqueta Edad
            this.tablaDatos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F)); // Texto Edad
            this.tablaDatos.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize)); // Etiqueta Índice
            this.tablaDatos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F)); // Texto Índice
            this.tablaDatos.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tablaDatos.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            this.tablaDatos.Margin = new Padding(0);

            this.etiquetaNombre = new Label { Text = "Nombre", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(6, 6, 6, 6) };
            this.textoNombre = new TextBox { Dock = DockStyle.Fill, Margin = new Padding(0, 3, 12, 3) };

            this.etiquetaEdad = new Label { Text = "Edad", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(6) };
            this.textoEdad = new TextBox { Dock = DockStyle.Fill, Margin = new Padding(0, 3, 12, 3) };

            this.etiquetaIndice = new Label { Text = "Índice", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(6) };
            this.textoIndice = new TextBox { Dock = DockStyle.Fill, Margin = new Padding(0, 3, 6, 3) };

            this.tablaDatos.Controls.Add(this.etiquetaNombre, 0, 0);
            this.tablaDatos.Controls.Add(this.textoNombre, 1, 0);
            this.tablaDatos.Controls.Add(this.etiquetaEdad, 2, 0);
            this.tablaDatos.Controls.Add(this.textoEdad, 3, 0);
            this.tablaDatos.Controls.Add(this.etiquetaIndice, 4, 0);
            this.tablaDatos.Controls.Add(this.textoIndice, 5, 0);

            this.grupoDatos.Controls.Add(this.tablaDatos);

            // ======= GRUPO ACCIÓN (FlowLayout evita solapes) =======
            this.grupoAccion = new GroupBox { Text = "Operación", Dock = DockStyle.Top, Height = 88, Padding = new Padding(10) };

            this.panelAcciones = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(0),
                Margin = new Padding(0)
            };

            this.comboAccion = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 520, Margin = new Padding(0, 6, 8, 6) };
            this.botonEjecutar = new Button { Text = "Ejecutar", Width = 120, Margin = new Padding(0, 6, 8, 6) };
            this.botonAyuda = new Button { Text = "Ayuda (Asignación & Glosario)", Width = 260, Margin = new Padding(0, 6, 8, 6) };

            this.botonEjecutar.Click += new System.EventHandler(this.btnEjecutar_Click);
            this.botonAyuda.Click += new System.EventHandler(this.btnAyuda_Click);

            this.panelAcciones.Controls.Add(this.comboAccion);
            this.panelAcciones.Controls.Add(this.botonEjecutar);
            this.panelAcciones.Controls.Add(this.botonAyuda);
            this.grupoAccion.Controls.Add(this.panelAcciones);

            // ======= GRUPO VISTAS =======
            this.grupoVistas = new GroupBox { Text = "Vistas", Dock = DockStyle.Fill, Padding = new Padding(10) };

            this.etiquetaTotalEditada = new Label { Text = "Elementos en lista editada:0", Dock = DockStyle.Top, Height = 22, TextAlign = System.Drawing.ContentAlignment.MiddleRight };

            // Tabla de4 columnas para mostrar: Original, Editada, Ordenada y Copia
            this.tablaVistas = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 1,
                Padding = new Padding(4),
            };
            this.tablaVistas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.tablaVistas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.tablaVistas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.tablaVistas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.tablaVistas.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            this.panelOriginal = CrearPanelLista(out this.etiquetaOriginal, out this.listaOriginal, "Lista original");
            this.panelEditada = CrearPanelLista(out this.etiquetaEditada, out this.listaEditada, "Lista editada");
            this.panelOrdenada = CrearPanelLista(out this.etiquetaOrdenada, out this.listaOrdenada, "Vista ordenada");
            this.panelCopia = CrearPanelLista(out this.etiquetaCopia, out this.listaCopia, "Copia de la lista");

            // Márgenes entre columnas para evitar que choquen visualmente
            this.panelOriginal.Margin = new Padding(6);
            this.panelEditada.Margin = new Padding(6);
            this.panelOrdenada.Margin = new Padding(6);
            this.panelCopia.Margin = new Padding(6);

            this.tablaVistas.Controls.Add(this.panelOriginal, 0, 0);
            this.tablaVistas.Controls.Add(this.panelEditada, 1, 0);
            this.tablaVistas.Controls.Add(this.panelOrdenada, 2, 0);
            this.tablaVistas.Controls.Add(this.panelCopia, 3, 0);

            this.grupoVistas.Controls.Add(this.tablaVistas);
            this.grupoVistas.Controls.Add(this.etiquetaTotalEditada);

            // ======= ENSAMBLADO =======
            this.Controls.Add(this.grupoVistas);
            this.Controls.Add(this.grupoAccion);
            this.Controls.Add(this.grupoDatos);
        }

        private Panel CrearPanelLista(out Label etiqueta, out ListBox lista, string titulo)
        {
            var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(6) };

            etiqueta = new Label { Text = titulo, AutoSize = true, Dock = DockStyle.Top, Padding = new Padding(0, 0, 0, 6) };
            lista = new ListBox { Dock = DockStyle.Fill, IntegralHeight = false };

            panel.Controls.Add(lista);
            panel.Controls.Add(etiqueta);
            return panel;
        }
    }
}
