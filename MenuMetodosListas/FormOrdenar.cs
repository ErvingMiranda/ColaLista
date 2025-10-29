using System;
using System.Drawing;
using System.Windows.Forms;

namespace ListasWinFormsDemo
{
 public enum CriterioOrden
 {
 NombreAsc,
 NombreDesc,
 EdadAsc,
 EdadDesc
 }

 internal sealed class FormOrdenar : Form
 {
 private GroupBox grp;
 private RadioButton rdbNombreAsc;
 private RadioButton rdbNombreDesc;
 private RadioButton rdbEdadAsc;
 private RadioButton rdbEdadDesc;
 private Button btnAceptar;
 private Button btnGuardar;
 private Button btnCancelar;

 public CriterioOrden OpcionSeleccionada { get; private set; } = CriterioOrden.NombreAsc;
 public bool AplicarEnEditada { get; private set; } = false;

 public FormOrdenar()
 {
 InitializeComponent();
 }

 private void InitializeComponent()
 {
 this.Text = "Ordenar lista";
 this.StartPosition = FormStartPosition.CenterParent;
 this.MinimumSize = new Size(640,320); // aumentado
 this.ClientSize = new Size(640,320); // aumentado

 grp = new GroupBox
 {
 Text = "Criterio de orden",
 Dock = DockStyle.Top,
 Height =160,
 Padding = new Padding(10)
 };

 rdbNombreAsc = new RadioButton { Text = "Nombre (A ? Z)", Left =16, Top =28, AutoSize = true, Checked = true };
 rdbNombreDesc = new RadioButton { Text = "Nombre (Z ? A)", Left =16, Top =54, AutoSize = true };
 rdbEdadAsc = new RadioButton { Text = "Edad (menor a mayor)", Left =320, Top =28, AutoSize = true };
 rdbEdadDesc = new RadioButton { Text = "Edad (mayor a menor)", Left =320, Top =54, AutoSize = true };

 grp.Controls.Add(rdbNombreAsc);
 grp.Controls.Add(rdbNombreDesc);
 grp.Controls.Add(rdbEdadAsc);
 grp.Controls.Add(rdbEdadDesc);

 // Panel inferior con FlowLayout para botones
 var pnlBottom = new Panel { Dock = DockStyle.Bottom, Height =64, Padding = new Padding(10) };
 var flp = new FlowLayoutPanel
 {
 Dock = DockStyle.Fill,
 FlowDirection = FlowDirection.RightToLeft,
 WrapContents = false,
 Padding = new Padding(0),
 Margin = new Padding(0)
 };

 btnCancelar = new Button { Text = "Cancelar", Width =110, Height =36, Margin = new Padding(8,12,0,12) };
 btnGuardar = new Button { Text = "Guardar cambios", Width =160, Height =36, Margin = new Padding(8,12,0,12) };
 btnAceptar = new Button { Text = "Solo vista ordenada", Width =180, Height =36, Margin = new Padding(8,12,0,12) };

 btnAceptar.Click += (s, e) =>
 {
 LeerSeleccion();
 AplicarEnEditada = false;
 this.DialogResult = DialogResult.OK;
 this.Close();
 };
 btnGuardar.Click += (s, e) =>
 {
 LeerSeleccion();
 AplicarEnEditada = true;
 this.DialogResult = DialogResult.OK;
 this.Close();
 };
 btnCancelar.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };

 // estilo
 Theme.StyleGroupBox(grp);
 Theme.StyleButton(btnAceptar, primary: false);
 Theme.StyleButton(btnGuardar, primary: true);
 Theme.StyleButton(btnCancelar, primary: false);

 flp.Controls.Add(btnCancelar);
 flp.Controls.Add(btnGuardar);
 flp.Controls.Add(btnAceptar);
 pnlBottom.Controls.Add(flp);

 this.Controls.Add(grp);
 this.Controls.Add(pnlBottom);
 }

 private void LeerSeleccion()
 {
 if (rdbNombreAsc.Checked) OpcionSeleccionada = CriterioOrden.NombreAsc;
 else if (rdbNombreDesc.Checked) OpcionSeleccionada = CriterioOrden.NombreDesc;
 else if (rdbEdadAsc.Checked) OpcionSeleccionada = CriterioOrden.EdadAsc;
 else OpcionSeleccionada = CriterioOrden.EdadDesc;
 }
 }
}
