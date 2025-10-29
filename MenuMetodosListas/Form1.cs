using System; // Tipos base, eventos y utilidades generales
using System.Collections.Generic; // Colecciones genéricas como List<T>
using System.Drawing; // Colores, fuentes y dibujo GDI+ usados en OwnerDraw
using System.Linq; // Consultas y utilidades sobre colecciones (OrderBy, Any, ToList)
using System.Windows.Forms; // Controles, formularios y eventos de Windows Forms
using System.Globalization; // Formateo de texto (TitleCase)

namespace ListasWinFormsDemo
{
 public partial class Form1 : Form
 {
 private readonly List<Miembro> _listaOriginal = new List<Miembro>
 {
 new Miembro("Erving",17),
 new Miembro("Fernando",17),
 new Miembro("Osman",17),
 new Miembro("Mery",17),
 };

 private readonly List<Miembro> _listaEditada; // Copia editable de la lista original
 private List<Miembro> _listaOrdenada = new List<Miembro>();
 private List<Miembro> _listaCopia = new List<Miembro>();

 // Estado para pantalla completa
 private bool _isFullscreen = false;
 private FormWindowState _prevWindowState;
 private FormBorderStyle _prevBorderStyle;
 private Rectangle _prevBounds;

 // Resaltado de elementos recién añadidos en listaEditada
 private readonly HashSet<Miembro> _recienAnadidos = new HashSet<Miembro>(ReferenceEqualityComparer<Miembro>.Instance);
 private readonly System.Windows.Forms.Timer _recentTimer = new System.Windows.Forms.Timer { Interval =2500 };

 // Indicador de validación en vivo para el nombre y la edad
 private ErrorProvider _errores;

 public Form1()
 {
 InitializeComponent();

 // Inicializar proveedor de errores (icono de alerta junto al control)
 _errores = new ErrorProvider
 {
 BlinkStyle = ErrorBlinkStyle.NeverBlink
 };
 _errores.ContainerControl = this;

 // Placeholders como indicativo suave cuando está vacío
 textoNombre.PlaceholderText = "Juan Perez";
 textoEdad.PlaceholderText = "21";
 textoIndice.PlaceholderText = "0";

 // Tema y suavizado
 ApplyTheme();
 this.DoubleBuffered = true;

 // Atajos de teclado globales
 this.KeyPreview = true;
 this.KeyDown += Form1_KeyDown;

 // Validación y formateo en vivo
 this.textoNombre.TextChanged += Campos_TextChanged;
 this.textoNombre.Leave += TextoNombre_Leave;
 this.textoEdad.TextChanged += Campos_TextChanged;

 // Owner draw para resaltar añadidos en la lista editada
 listaEditada.DrawMode = DrawMode.OwnerDrawFixed;
 listaEditada.DrawItem += LstEditada_DrawItem;
 _recentTimer.Tick += (s, e) =>
 {
 _recienAnadidos.Clear();
 listaEditada.Invalidate();
 _recentTimer.Stop();
 };

 _listaEditada = _listaOriginal.Select(m => new Miembro(m.Nombre, m.Edad)).ToList();
 CargarAcciones();

 // Ajuste de inputs/vistas según acción
 this.comboAccion.SelectedIndexChanged += CmbAccion_SelectedIndexChanged;
 UpdateInputsForAction();
 UpdateViewsForAction();

 // Validar estado inicial
 ValidarCamposYActualizarUI();

 RefrescarVistas();
 }

 private void Campos_TextChanged(object sender, EventArgs e)
 {
 // Validación reactiva: no bloquea la escritura, pero evita enviar si no cumple
 ValidarCamposYActualizarUI();
 }

 private void TextoNombre_Leave(object sender, EventArgs e)
 {
 // Formateo automático a TitleCase al salir del campo
 FormatearNombreTitleCase();
 }

 private void ValidarCamposYActualizarUI()
 {
 string accion = comboAccion.SelectedItem?.ToString() ?? string.Empty;
 bool requiereNombre = AccionRequiereNombre(accion);
 bool requiereEdad = AccionRequiereEdad(accion);

 // Nombre: sin X cuando está vacío; X solo si hay texto y es inválido
 var txtNom = textoNombre.Text ?? string.Empty;
 if (requiereNombre)
 {
 if (string.IsNullOrWhiteSpace(txtNom))
 {
 _errores.SetError(textoNombre, string.Empty); // sin icono
 etiquetaNombre.ForeColor = SystemColors.GrayText; // indicativo suave
 }
 else if (!EsNombreValido(txtNom))
 {
 _errores.SetError(textoNombre, "Solo letras y espacios. No se permiten números ni símbolos.");
 etiquetaNombre.ForeColor = Theme.Text; // color normal
 }
 else
 {
 _errores.SetError(textoNombre, string.Empty);
 etiquetaNombre.ForeColor = Theme.Text;
 }
 }
 else
 {
 _errores.SetError(textoNombre, string.Empty);
 etiquetaNombre.ForeColor = Theme.Text;
 }

 // Edad: sin X cuando está vacía; X solo si hay texto y es inválida
 var txtEd = textoEdad.Text ?? string.Empty;
 if (requiereEdad)
 {
 if (string.IsNullOrWhiteSpace(txtEd))
 {
 _errores.SetError(textoEdad, string.Empty); // sin icono
 etiquetaEdad.ForeColor = SystemColors.GrayText; // indicativo suave
 }
 else if (!EsEdadValida(txtEd))
 {
 _errores.SetError(textoEdad, "Edad inválida. Usa entero no negativo.");
 etiquetaEdad.ForeColor = Theme.Text;
 }
 else
 {
 _errores.SetError(textoEdad, string.Empty);
 etiquetaEdad.ForeColor = Theme.Text;
 }
 }
 else
 {
 _errores.SetError(textoEdad, string.Empty);
 etiquetaEdad.ForeColor = Theme.Text;
 }

 // El botón queda habilitado; cada caso valida al ejecutar
 botonEjecutar.Enabled = true;
 }

 private static bool AccionRequiereNombre(string accion)
 {
 switch (accion)
 {
 case "Agregar elemento (Add)":
 case "Insertar en índice (Insert)":
 // Modificar: visible pero opcional
 case "Eliminar por valor (Remove)":
 case "¿Contiene nombre? (Contains)":
 case "Índice de (IndexOf)":
 return true;
 default:
 return false;
 }
 }

 private static bool AccionRequiereEdad(string accion)
 {
 switch (accion)
 {
 case "Agregar elemento (Add)":
 case "Insertar en índice (Insert)":
 // Modificar: visible pero opcional
 case "Eliminar por valor (Remove)":
 case "Índice de (IndexOf)":
 return true;
 default:
 return false;
 }
 }

 private static bool EsNombreValido(string s)
 {
 foreach (var ch in s)
 {
 if (!(char.IsLetter(ch) || char.IsWhiteSpace(ch))) return false;
 }
 return s.Any(char.IsLetter);
 }

 private static bool EsEdadValida(string s)
 {
 return int.TryParse(s, out var edad) && edad >=0;
 }

 private void FormatearNombreTitleCase()
 {
 var original = textoNombre.Text ?? string.Empty;
 if (string.IsNullOrWhiteSpace(original)) return;
 var normalized = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(original.ToLower());
 if (!string.Equals(original, normalized, StringComparison.Ordinal))
 {
 textoNombre.Text = normalized;
 }
 }

 private void LstEditada_DrawItem(object sender, DrawItemEventArgs e)
 {
 e.DrawBackground();
 if (e.Index <0 || e.Index >= listaEditada.Items.Count)
 {
 return;
 }

 var item = listaEditada.Items[e.Index] as Miembro;
 bool esReciente = item != null && _recienAnadidos.Contains(item);

 Color back = (e.State & DrawItemState.Selected) == DrawItemState.Selected
 ? SystemColors.Highlight
 : esReciente ? Theme.Accent : Color.White;

 Color fore = (e.State & DrawItemState.Selected) == DrawItemState.Selected
 ? SystemColors.HighlightText
 : Theme.Text;

 using (var bg = new SolidBrush(back))
 using (var fg = new SolidBrush(fore))
 {
 e.Graphics.FillRectangle(bg, e.Bounds);
 var texto = item?.ToString() ?? string.Empty;
 var rect = e.Bounds;
 rect.Inflate(-4,0);
 TextRenderer.DrawText(e.Graphics, texto, listaEditada.Font, rect, fore, TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
 }

 e.DrawFocusRectangle();
 }

 private void CmbAccion_SelectedIndexChanged(object sender, EventArgs e)
 {
 UpdateInputsForAction();
 UpdateViewsForAction();
 ValidarCamposYActualizarUI();
 }

 private void UpdateInputsForAction()
 {
 var accion = comboAccion.SelectedItem?.ToString() ?? string.Empty;

 bool needNombre = false;
 bool needEdad = false;
 bool needIndice = false;

 switch (accion)
 {
 case "Agregar elemento (Add)":
 needNombre = true; needEdad = true; needIndice = false; break;
 case "Insertar en índice (Insert)":
 needNombre = true; needEdad = true; needIndice = true; break;
 case "Mostrar por índice":
 needNombre = false; needEdad = false; needIndice = true; break;
 case "Mostrar todos (foreach)":
 needNombre = false; needEdad = false; needIndice = false; break;
 case "Modificar":
 // visibles pero opcionales
 needNombre = true; needEdad = true; needIndice = true; break;
 case "Eliminar por valor (Remove)":
 needNombre = true; needEdad = true; needIndice = false; break;
 case "Eliminar en índice (RemoveAt)":
 needNombre = false; needEdad = false; needIndice = true; break;
 case "Limpiar lista (Clear)":
 needNombre = false; needEdad = false; needIndice = false; break;
 case "¿Contiene nombre? (Contains)":
 needNombre = true; needEdad = false; needIndice = false; break;
 case "Índice de (IndexOf)":
 needNombre = true; needEdad = true; needIndice = false; break;
 case "Contar elementos (Count)":
 needNombre = false; needEdad = false; needIndice = false; break;
 case "Generar vista ordenada (Sort snapshot)":
 needNombre = false; needEdad = false; needIndice = false; break;
 case "Invertir orden (Reverse)":
 needNombre = false; needEdad = false; needIndice = false; break;
 case "Copiar con ToList()":
 needNombre = false; needEdad = false; needIndice = false; break;
 case "Restaurar lista editada":
 needNombre = false; needEdad = false; needIndice = false; break;
 default:
 needNombre = false; needEdad = false; needIndice = false; break;
 }

 SetFieldEnabled(etiquetaNombre, textoNombre, needNombre);
 SetFieldEnabled(etiquetaEdad, textoEdad, needEdad);
 SetFieldEnabled(etiquetaIndice, textoIndice, needIndice);

 if (accion == "Modificar")
 {
 etiquetaNombre.Text = "Nombre (opcional)";
 etiquetaEdad.Text = "Edad (opcional)";
 }
 else
 {
 etiquetaNombre.Text = "Nombre";
 etiquetaEdad.Text = "Edad";
 }

 // Limpia y restablece estilos si no se requieren
 if (!needNombre)
 {
 _errores.SetError(textoNombre, string.Empty);
 etiquetaNombre.ForeColor = Theme.Text;
 textoNombre.Clear();
 }
 if (!needEdad)
 {
 _errores.SetError(textoEdad, string.Empty);
 etiquetaEdad.ForeColor = Theme.Text;
 textoEdad.Clear();
 }
 if (!needIndice) textoIndice.Clear();
 }

 private void UpdateViewsForAction()
 {
 var accion = comboAccion.SelectedItem?.ToString() ?? string.Empty;

 // Siempre mostrar Original + Editada
 panelOriginal.Visible = true;
 panelEditada.Visible = true;

 // Mostrar vistas auxiliares solo cuando aplique
 bool verOrdenada = accion == "Generar vista ordenada (Sort snapshot)";
 bool verCopia = accion == "Copiar con ToList()";
 panelOrdenada.Visible = verOrdenada;
 panelCopia.Visible = verCopia;

 // Ajustar columnas: col0=Original, col1=Editada, col2=Ordenada, col3=Copia
 if (tablaVistas.ColumnStyles.Count ==4)
 {
 SetColumnStyle(0, SizeType.Percent, (verOrdenada || verCopia) ?25 :50);
 SetColumnStyle(1, SizeType.Percent, (verOrdenada || verCopia) ?25 :50);
 SetColumnStyle(2, verOrdenada ? SizeType.Percent : SizeType.Absolute, verOrdenada ? (verCopia ?25 :50) :0);
 SetColumnStyle(3, verCopia ? SizeType.Percent : SizeType.Absolute, verCopia ? (verOrdenada ?25 :50) :0);
 }
 }

 private void SetColumnStyle(int index, SizeType sizeType, float width)
 {
 if (index <0 || index >= tablaVistas.ColumnStyles.Count) return;
 var cs = tablaVistas.ColumnStyles[index];
 cs.SizeType = sizeType;
 cs.Width = width;
 }

 private static void SetFieldEnabled(Label lbl, TextBox txt, bool enabled)
 {
 lbl.Enabled = enabled;
 txt.Enabled = enabled;
 }

 private void ApplyTheme()
 {
 Theme.StyleForm(this);

 Theme.StyleGroupBox(grupoDatos);
 Theme.StyleGroupBox(grupoAccion);
 Theme.StyleGroupBox(grupoVistas);

 Theme.StyleLabel(etiquetaNombre);
 Theme.StyleLabel(etiquetaEdad);
 Theme.StyleLabel(etiquetaIndice);
 Theme.StyleLabel(etiquetaTotalEditada, muted: true);
 Theme.StyleLabel(etiquetaOriginal);
 Theme.StyleLabel(etiquetaEditada);
 Theme.StyleLabel(etiquetaOrdenada);
 Theme.StyleLabel(etiquetaCopia);

 Theme.StyleTextBox(textoNombre);
 Theme.StyleTextBox(textoEdad);
 Theme.StyleTextBox(textoIndice);

 Theme.StyleButton(botonEjecutar, primary: true);
 Theme.StyleButton(botonAyuda, primary: false);

 Theme.StyleListBox(listaOriginal);
 Theme.StyleListBox(listaEditada);
 Theme.StyleListBox(listaOrdenada);
 Theme.StyleListBox(listaCopia);
 }

 private void CargarAcciones()
 {
 comboAccion.Items.Clear();
 comboAccion.Items.AddRange(new object[]
 {
 "Agregar elemento (Add)",
 "Insertar en índice (Insert)",
 "Mostrar por índice",
 "Mostrar todos (foreach)",
 "Modificar",
 "Eliminar por valor (Remove)",
 "Eliminar en índice (RemoveAt)",
 "Limpiar lista (Clear)",
 "¿Contiene nombre? (Contains)",
 "Índice de (IndexOf)",
 "Contar elementos (Count)",
 "Generar vista ordenada (Sort snapshot)",
 "Invertir orden (Reverse)",
 "Copiar con ToList()",
 "Restaurar lista editada"
 });
 comboAccion.SelectedIndex =0;
 }

 private void RefrescarVistas()
 {
 listaOriginal.Items.Clear();
 foreach (var m in _listaOriginal) listaOriginal.Items.Add(m);

 listaEditada.Items.Clear();
 foreach (var m in _listaEditada) listaEditada.Items.Add(m);

 listaOrdenada.Items.Clear();
 foreach (var m in _listaOrdenada) listaOrdenada.Items.Add(m);

 listaCopia.Items.Clear();
 foreach (var m in _listaCopia) listaCopia.Items.Add(m);

 etiquetaTotalEditada.Text = $"Elementos en lista editada: {_listaEditada.Count}";

 // actualizar visibilidad acorde a la acción actual
 UpdateViewsForAction();
 }

 // ---- Validaciones de entrada (para ejecutar) ----
 private bool TryLeerNombre(out string nombre)
 {
 nombre = (textoNombre.Text ?? string.Empty).Trim();
 if (string.IsNullOrWhiteSpace(nombre) || !EsNombreValido(nombre))
 {
 MessageBox.Show("Ingresa un nombre válido (solo letras y espacios).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
 textoNombre.Focus();
 return false;
 }

 // Formateo a TitleCase al confirmar lectura
 var normalizado = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(nombre.ToLower());
 if (!string.Equals(nombre, normalizado, StringComparison.Ordinal))
 {
 textoNombre.Text = normalizado;
 nombre = normalizado;
 }

 return true;
 }

 private bool TryLeerEdad(out int edad)
 {
 if (!int.TryParse(textoEdad.Text, out edad) || edad <0)
 {
 MessageBox.Show("Ingresa una edad válida (entero no negativo).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
 textoEdad.Focus();
 return false;
 }
 return true;
 }

 private bool TryLeerIndiceDentro(out int indice)
 {
 if (!int.TryParse(textoIndice.Text, out indice))
 {
 MessageBox.Show("Ingresa un índice válido (entero).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
 textoIndice.Focus();
 return false;
 }
 if (indice <0 || indice >= _listaEditada.Count)
 {
 MessageBox.Show($"Índice fuera de rango. Debe estar entre0 y {_listaEditada.Count -1}.", "Rango inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
 return false;
 }
 return true;
 }

 private bool TryLeerIndiceInsercion(out int indice)
 {
 if (!int.TryParse(textoIndice.Text, out indice))
 {
 MessageBox.Show("Para insertar, ingresa el índice de inserción (0..Count).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
 textoIndice.Focus();
 return false;
 }
 if (indice <0 || indice > _listaEditada.Count)
 {
 MessageBox.Show($"Índice de inserción fuera de rango. Debe estar entre0 y {_listaEditada.Count}.", "Rango inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
 return false;
 }
 return true;
 }

 // ---- Acciones ----
 private void btnEjecutar_Click(object sender, EventArgs e)
 {
 switch (comboAccion.SelectedItem?.ToString())
 {
 case "Agregar elemento (Add)":
 if (!TryLeerNombre(out var n1) || !TryLeerEdad(out var e1)) return;
 var nuevo = new Miembro(n1, e1);
 _listaEditada.Add(nuevo);
 RefrescarVistas();
 MarcarRecienAnadido(nuevo, _listaEditada.Count -1);
 LimpiarCamposEntrada();
 break;

 case "Insertar en índice (Insert)":
 if (!TryLeerNombre(out var n2) || !TryLeerEdad(out var e2)) return;
 if (!TryLeerIndiceInsercion(out var idxIns)) return;
 var nuevoIns = new Miembro(n2, e2);
 _listaEditada.Insert(idxIns, nuevoIns);
 RefrescarVistas();
 MarcarRecienAnadido(nuevoIns, idxIns);
 LimpiarCamposEntrada();
 break;

 case "Mostrar por índice":
 if (!TryLeerIndiceDentro(out var idxShow)) return;
 var txtOriginalIdx = idxShow >=0 && idxShow < _listaOriginal.Count
 ? _listaOriginal[idxShow].ToString()
 : "(fuera de rango)";
 var txtEditadaIdx = _listaEditada[idxShow].ToString();
 MessageBox.Show(
 $"Lista original[{idxShow}]: {txtOriginalIdx}{Environment.NewLine}Lista editada[{idxShow}]: {txtEditadaIdx}",
 "Mostrar por índice",
 MessageBoxButtons.OK, MessageBoxIcon.Information);
 LimpiarCamposEntrada();
 break;

 case "Mostrar todos (foreach)":
 var textoOriginal = _listaOriginal.Count ==0
 ? "(vacía)"
 : string.Join(Environment.NewLine, _listaOriginal.Select(m => m.ToString()));
 var textoEditada = _listaEditada.Count ==0
 ? "(vacía)"
 : string.Join(Environment.NewLine, _listaEditada.Select(m => m.ToString()));
 var textoAmbas =
 $"Lista original ({_listaOriginal.Count}):{Environment.NewLine}{textoOriginal}{Environment.NewLine}{Environment.NewLine}" +
 $"Lista editada ({_listaEditada.Count}):{Environment.NewLine}{textoEditada}";
 MessageBox.Show(textoAmbas, "Mostrar todos (foreach)", MessageBoxButtons.OK, MessageBoxIcon.Information);
 LimpiarCamposEntrada();
 break;

 case "Modificar":
 if (!TryLeerIndiceDentro(out var idxMod)) return;
 var actual = _listaEditada[idxMod];
 var nombreNuevoRaw = (textoNombre.Text ?? string.Empty).Trim();
 string nombreAplicado = string.IsNullOrWhiteSpace(nombreNuevoRaw)
 ? actual.Nombre
 : CultureInfo.CurrentCulture.TextInfo.ToTitleCase(nombreNuevoRaw.ToLower());
 if (!string.IsNullOrWhiteSpace(nombreNuevoRaw) && !EsNombreValido(nombreNuevoRaw))
 {
 MessageBox.Show("Ingresa un nombre válido (solo letras y espacios) o deja vacío para conservar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
 textoNombre.Focus();
 return;
 }
 var edadRaw = (textoEdad.Text ?? string.Empty).Trim();
 int edadAplicada;
 if (string.IsNullOrWhiteSpace(edadRaw))
 {
 edadAplicada = actual.Edad;
 }
 else if (!int.TryParse(edadRaw, out var edadNueva) || edadNueva <0)
 {
 MessageBox.Show("Ingresa una edad válida (entero no negativo) o deja vacío para conservar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
 textoEdad.Focus();
 return;
 }
 else
 {
 edadAplicada = edadNueva;
 }
 _listaEditada[idxMod] = new Miembro(nombreAplicado, edadAplicada);
 RefrescarVistas();
 LimpiarCamposEntrada();
 break;

 case "Eliminar por valor (Remove)":
 if (!TryLeerNombre(out var n4) || !TryLeerEdad(out var e4)) return;
 var candidato = new Miembro(n4, e4);
 int posEncontrado = _listaEditada.IndexOf(candidato);
 if (posEncontrado <0)
 {
 MessageBox.Show("No se encontró el elemento exacto.", "Remove",
 MessageBoxButtons.OK, MessageBoxIcon.Information);
 return;
 }
 var existente = _listaEditada[posEncontrado];
 if (MessageBox.Show($"¿Eliminar el elemento encontrado en el índice {posEncontrado}: {existente}?", "Confirmar eliminación",
 MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
 {
 return;
 }
 _listaEditada.RemoveAt(posEncontrado);
 RefrescarVistas();
 MessageBox.Show($"Se eliminó el elemento ({existente}).", "Eliminar por valor",
 MessageBoxButtons.OK, MessageBoxIcon.Information);
 LimpiarCamposEntrada();
 break;

 case "Eliminar en índice (RemoveAt)":
 if (!TryLeerIndiceDentro(out var idxRem)) return;
 var elementoAEliminar = _listaEditada[idxRem];
 if (MessageBox.Show($"¿Eliminar el elemento en el índice {idxRem}: {elementoAEliminar}?", "Confirmar eliminación",
 MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
 {
 return;
 }
 _listaEditada.RemoveAt(idxRem);
 RefrescarVistas();
 MessageBox.Show($"Se eliminó el elemento ({elementoAEliminar}) en el índice {idxRem}.",
 "Eliminar en índice", MessageBoxButtons.OK, MessageBoxIcon.Information);
 LimpiarCamposEntrada();
 break;

 case "Limpiar lista (Clear)":
 if (MessageBox.Show("¿Seguro que quieres limpiar la lista editada?", "Confirmar",
 MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
 {
 _listaEditada.Clear();
 RefrescarVistas();
 }
 LimpiarCamposEntrada();
 break;

 case "¿Contiene nombre? (Contains)":
 if (!TryLeerNombre(out var n5)) return;
 bool existe = _listaEditada.Any(m => m.Nombre.Equals(n5, StringComparison.OrdinalIgnoreCase));
 var msg = existe
 ? $"El nombre \"{n5}\" está en la lista."
 : $"El nombre \"{n5}\" no está en la lista.";
 MessageBox.Show(msg, "Contains", MessageBoxButtons.OK, MessageBoxIcon.Information);
 LimpiarCamposEntrada();
 break;

 case "Índice de (IndexOf)":
 if (!TryLeerNombre(out var n6) || !TryLeerEdad(out var e6)) return;
 int idx = _listaEditada.IndexOf(new Miembro(n6, e6));
 MessageBox.Show(idx >=0
 ? $"El elemento ({n6}, {e6}) se encuentra en el índice {idx}."
 : $"El elemento ({n6}, {e6}) no se encontró en la lista.",
 "IndexOf", MessageBoxButtons.OK, MessageBoxIcon.Information);
 LimpiarCamposEntrada();
 break;

 case "Contar elementos (Count)":
 MessageBox.Show($"Lista original: {_listaOriginal.Count}{Environment.NewLine}Lista editada: {_listaEditada.Count}",
 "Count", MessageBoxButtons.OK, MessageBoxIcon.Information);
 LimpiarCamposEntrada();
 break;

 case "Generar vista ordenada (Sort snapshot)":
 using (var dlg = new FormOrdenar())
 {
 Theme.StyleForm(dlg);
 if (dlg.ShowDialog(this) == DialogResult.OK)
 {
 switch (dlg.OpcionSeleccionada)
 {
 case CriterioOrden.NombreAsc:
 _listaOrdenada = _listaEditada.OrderBy(m => m.Nombre, StringComparer.OrdinalIgnoreCase).ThenBy(m => m.Edad).ToList();
 break;
 case CriterioOrden.NombreDesc:
 _listaOrdenada = _listaEditada.OrderByDescending(m => m.Nombre, StringComparer.OrdinalIgnoreCase).ThenBy(m => m.Edad).ToList();
 break;
 case CriterioOrden.EdadAsc:
 _listaOrdenada = _listaEditada.OrderBy(m => m.Edad).ThenBy(m => m.Nombre, StringComparer.OrdinalIgnoreCase).ToList();
 break;
 case CriterioOrden.EdadDesc:
 _listaOrdenada = _listaEditada.OrderByDescending(m => m.Edad).ThenBy(m => m.Nombre, StringComparer.OrdinalIgnoreCase).ToList();
 break;
 }

 if (dlg.AplicarEnEditada)
 {
 // aplica el orden en la lista editada
 _listaEditada.Clear();
 _listaEditada.AddRange(_listaOrdenada);
 }

 RefrescarVistas();
 MessageBox.Show(dlg.AplicarEnEditada
 ? "Se ordenó y se aplicó el cambio a la lista editada."
 : "Se generó la vista ORDENADA sin modificar la lista editada.",
 "Ordenar",
 MessageBoxButtons.OK, MessageBoxIcon.Information);
 }
 }
 LimpiarCamposEntrada();
 break;

 case "Invertir orden (Reverse)":
 _listaEditada.Reverse();
 RefrescarVistas();
 LimpiarCamposEntrada();
 break;

 case "Copiar con ToList()":
 using (var dlgCopiar = new FormCopiarDesde())
 {
 Theme.StyleForm(dlgCopiar);
 if (dlgCopiar.ShowDialog(this) == DialogResult.OK)
 {
 if (dlgCopiar.FuenteSeleccionada == FuenteCopia.ListaOriginal)
 {
 _listaCopia = _listaOriginal.ToList();
 }
 else
 {
 _listaCopia = _listaEditada.ToList();
 }
 RefrescarVistas();
 MessageBox.Show("Se creó una COPIA (nueva lista) desde la fuente seleccionada (ToList).", "ToList",
 MessageBoxButtons.OK, MessageBoxIcon.Information);
 }
 }
 LimpiarCamposEntrada();
 break;

 case "Restaurar lista editada":
 _listaEditada.Clear();
 _listaEditada.AddRange(_listaOriginal.Select(m => new Miembro(m.Nombre, m.Edad)));
 RefrescarVistas();
 LimpiarCamposEntrada();
 break;
 }
 }

 private void LimpiarCamposEntrada()
 {
 textoNombre.Clear();
 textoEdad.Clear();
 textoIndice.Clear();
 _errores.SetError(textoNombre, string.Empty);
 _errores.SetError(textoEdad, string.Empty);
 etiquetaNombre.ForeColor = Theme.Text;
 etiquetaEdad.ForeColor = Theme.Text;
 // Revalidar estado de UI tras limpiar
 ValidarCamposYActualizarUI();
 }

 private void MarcarRecienAnadido(Miembro item, int index)
 {
 _recienAnadidos.Add(item);
 _recentTimer.Stop();
 _recentTimer.Start();

 // Seleccionar y desplazar a la vista
 listaEditada.SelectedIndex = -1;
 if (index >=0 && index < listaEditada.Items.Count)
 {
 listaEditada.SelectedIndex = index;
 }
 listaEditada.TopIndex = Math.Max(0, index -2);
 listaEditada.Invalidate();
 }

 private void btnAyuda_Click(object sender, EventArgs e)
 {
 using var dlg = new FormAyuda();
 dlg.ShowDialog(this);
 }

 // Teclas rápidas: F11 pantalla completa; Esc salir de pantalla completa
 private void Form1_KeyDown(object sender, KeyEventArgs e)
 {
 if (e.KeyCode == Keys.F11)
 {
 ToggleFullscreen(true);
 e.Handled = true;
 }
 else if (e.KeyCode == Keys.Escape && _isFullscreen)
 {
 ToggleFullscreen(false);
 e.Handled = true;
 }
 }

 private void ToggleFullscreen(bool enable)
 {
 if (enable && !_isFullscreen)
 {
 _prevWindowState = this.WindowState;
 _prevBorderStyle = this.FormBorderStyle;
 _prevBounds = this.Bounds;

 this.FormBorderStyle = FormBorderStyle.None;
 this.WindowState = FormWindowState.Maximized;
 _isFullscreen = true;
 }
 else if (!enable && _isFullscreen)
 {
 this.FormBorderStyle = _prevBorderStyle;
 this.WindowState = _prevWindowState;
 this.Bounds = _prevBounds;
 _isFullscreen = false;
 }
 }

 // Comparador por referencia para HashSet
 private sealed class ReferenceEqualityComparer<T> : IEqualityComparer<T> where T : class
 {
 public static readonly ReferenceEqualityComparer<T> Instance = new ReferenceEqualityComparer<T>();
 public bool Equals(T x, T y) => ReferenceEquals(x, y);
 public int GetHashCode(T obj) => System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(obj);
 }

 // ---- Clase de dominio ----
 private sealed class Miembro : IEquatable<Miembro>
 {
 public string Nombre { get; }
 public int Edad { get; }

 public Miembro(string nombre, int edad)
 {
 Nombre = nombre;
 Edad = edad;
 }

 public override string ToString() => $"{Nombre} ({Edad})";

 public bool Equals(Miembro other)
 {
 if (other is null) return false;
 return Edad == other.Edad &&
 string.Equals(Nombre, other.Nombre, StringComparison.OrdinalIgnoreCase);
 }
 public override bool Equals(object obj) => Equals(obj as Miembro);

 public override int GetHashCode()
 {
 var h1 = StringComparer.OrdinalIgnoreCase.GetHashCode(Nombre ?? string.Empty);
 var h2 = Edad.GetHashCode();
 return HashCode.Combine(h1, h2);
 }
 }
 }
}
