using System;
using System.Drawing;
using System.Windows.Forms;

namespace ListasWinFormsDemo
{
 public enum FuenteCopia
 {
 ListaOriginal,
 ListaEditada
 }

 internal sealed class FormCopiarDesde : Form
 {
 private GroupBox grp;
 private RadioButton rdbOriginal;
 private RadioButton rdbEditada;
 private Button btnAceptar;
 private Button btnCancelar;

 public FuenteCopia FuenteSeleccionada { get; private set; } = FuenteCopia.ListaEditada;

 public FormCopiarDesde()
 {
 InitializeComponent();
 }

 private void InitializeComponent()
 {
 this.Text = "Copiar lista";
 this.StartPosition = FormStartPosition.CenterParent;
 this.MinimumSize = new Size(560,240); // aumentado
 this.ClientSize = new Size(560,240); // aumentado

 grp = new GroupBox
 {
 Text = "¿Desde qué lista deseas copiar?",
 Dock = DockStyle.Top,
 Height =130,
 Padding = new Padding(10)
 };

 rdbEditada = new RadioButton { Text = "Lista editada", Left =16, Top =30, AutoSize = true, Checked = true };
 rdbOriginal = new RadioButton { Text = "Lista original", Left =16, Top =60, AutoSize = true };

 grp.Controls.Add(rdbEditada);
 grp.Controls.Add(rdbOriginal);

 var pnlBottom = new Panel { Dock = DockStyle.Bottom, Height =64, Padding = new Padding(10) };
 var flp = new FlowLayoutPanel
 {
 Dock = DockStyle.Fill,
 FlowDirection = FlowDirection.RightToLeft,
 WrapContents = false,
 Padding = new Padding(0),
 Margin = new Padding(0)
 };

 btnAceptar = new Button { Text = "Aceptar", Width =120, Height =36, Margin = new Padding(8,12,0,12) };
 btnCancelar = new Button { Text = "Cancelar", Width =120, Height =36, Margin = new Padding(8,12,0,12) };

 btnAceptar.Click += (s, e) =>
 {
 FuenteSeleccionada = rdbOriginal.Checked ? FuenteCopia.ListaOriginal : FuenteCopia.ListaEditada;
 this.DialogResult = DialogResult.OK;
 this.Close();
 };
 btnCancelar.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };

 Theme.StyleGroupBox(grp);
 Theme.StyleButton(btnAceptar, primary: true);
 Theme.StyleButton(btnCancelar, primary: false);

 flp.Controls.Add(btnCancelar);
 flp.Controls.Add(btnAceptar);
 pnlBottom.Controls.Add(flp);

 this.Controls.Add(grp);
 this.Controls.Add(pnlBottom);
 }
 }
}
