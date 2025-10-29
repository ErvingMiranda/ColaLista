using System; // Tipos base del lenguaje (DateTime, String, etc.)
using System.Collections.Generic; // Colecciones genéricas como Dictionary y Queue
using System.Linq; // Extensiones LINQ para consultas, proyecciones y agregaciones
using System.Windows.Forms; // Controles y funcionalidades de Windows Forms (UI de escritorio)
using System.Globalization; // Reglas culturales para mayúsculas/minúsculas

namespace ClinicaColas
{
    public partial class Form1 : Form
    {
        // Estructura de datos principal: una cola por especialidad
        private readonly Dictionary<string, Queue<Paciente>> _colasPorEspecialidad =
            new Dictionary<string, Queue<Paciente>>(StringComparer.OrdinalIgnoreCase);

        public Form1()
        {
            InitializeComponent();
            InicializarEspecialidades();
            RefrescarVista();
        }

        // Carga especialidades iniciales en el combo y crea su cola asociada
        private void InicializarEspecialidades()
        {
            var especialidades = new[]
            {
                "Medicina General",
                "Pediatría",
                "Ginecología",
                "Cardiología",
                "Dermatología",
                "Odontología"
            };

            // Agregar ítems al combo
            cboEspecialidad.Items.AddRange(especialidades);

            // Crear una cola vacía por cada especialidad ANTES de seleccionar elemento
            foreach (var especialidad in especialidades)
                _colasPorEspecialidad[especialidad] = new Queue<Paciente>();

            // Seleccionar el primero (esto dispara SelectedIndexChanged después de tener el diccionario listo)
            if (cboEspecialidad.Items.Count >0)
                cboEspecialidad.SelectedIndex =0;
        }

        // Encolar un nuevo paciente en la especialidad seleccionada
        private void btnEncolar_Click(object sender, EventArgs e)
        {
            var nombre = (txtNombre.Text ?? string.Empty).Trim();
            var identificacion = (txtId.Text ?? string.Empty).Trim();
            var especialidad = cboEspecialidad.SelectedItem?.ToString();

            // Validaciones básicas de entrada
            if (string.IsNullOrWhiteSpace(nombre))
            {
                MostrarEstado("Ingresa el nombre del paciente.", true);
                errorProvider?.SetError(txtNombre, "Ingresa el nombre del paciente.");
                txtNombre.Focus();
                return;
            }
            // Validar que el nombre solo contenga letras (permitimos espacios para nombres compuestos)
            if (!nombre.All(c => char.IsLetter(c) || char.IsWhiteSpace(c)))
            {
                MostrarEstado("El nombre solo debe contener letras.", true);
                errorProvider?.SetError(txtNombre, "El nombre solo debe contener letras.");
                txtNombre.Focus();
                txtNombre.SelectAll();
                return;
            }

            // Formateo automático: primera letra mayúscula, resto minúsculas
            nombre = FormatearNombre(nombre);
            txtNombre.Text = nombre; // reflejar en la UI

            // Validar que el ID tenga al menos un número
            if (string.IsNullOrWhiteSpace(identificacion))
            {
                MostrarEstado("Ingresa el ID del paciente (cédula).", true);
                errorProvider?.SetError(txtId, "Ingresa el ID del paciente.");
                txtId.Focus();
                return;
            }
            if (!identificacion.Any(char.IsDigit))
            {
                MostrarEstado("El ID debe contener al menos un número.", true);
                errorProvider?.SetError(txtId, "El ID debe contener al menos un número.");
                txtId.Focus();
                txtId.SelectAll();
                return;
            }
            if (string.IsNullOrWhiteSpace(especialidad))
            {
                MostrarEstado("Selecciona una especialidad.", true);
                cboEspecialidad.DroppedDown = true;
                return;
            }

            // Asegurar que la cola exista
            if (!_colasPorEspecialidad.TryGetValue(especialidad, out var cola))
            {
                cola = new Queue<Paciente>();
                _colasPorEspecialidad[especialidad] = cola;
            }

            var pacienteNuevo = new Paciente
            {
                Id = identificacion,
                Nombre = nombre,
                Especialidad = especialidad,
                HoraIngreso = DateTime.Now
            };

            cola.Enqueue(pacienteNuevo);

            // Limpiar inputs y errores para el siguiente registro
            txtNombre.Clear();
            txtId.Clear();
            errorProvider?.SetError(txtNombre, "");
            errorProvider?.SetError(txtId, "");
            txtNombre.Focus();

            MostrarEstado($"Paciente '{pacienteNuevo.Nombre}' encolado en {especialidad}.", false);
            RefrescarVista();
        }

        // Atender (Dequeue) al primer paciente de la cola de la especialidad seleccionada
        private void btnAtender_Click(object sender, EventArgs e)
        {
            var especialidad = cboEspecialidad.SelectedItem?.ToString();
            if (string.IsNullOrWhiteSpace(especialidad))
            {
                MostrarEstado("Selecciona una especialidad.", true);
                return;
            }

            if (!_colasPorEspecialidad.TryGetValue(especialidad, out var cola) || cola.Count ==0)
            {
                MostrarEstado($"La cola de {especialidad} está vacía.", true);
                return;
            }

            var pacienteAtendido = cola.Dequeue();
            MostrarEstado($"Atendido: {pacienteAtendido.Nombre} (ID: {pacienteAtendido.Id}) en {especialidad}.", false);
            RefrescarVista();
        }

        // Ver el siguiente (Peek) sin sacarlo de la cola
        private void btnVerSiguiente_Click(object sender, EventArgs e)
        {
            var especialidad = cboEspecialidad.SelectedItem?.ToString();
            if (string.IsNullOrWhiteSpace(especialidad))
            {
                MostrarEstado("Selecciona una especialidad.", true);
                return;
            }

            if (!_colasPorEspecialidad.TryGetValue(especialidad, out var cola) || cola.Count ==0)
            {
                MostrarEstado($"No hay pacientes en la cola de {especialidad}.", true);
                return;
            }

            var siguientePaciente = cola.Peek();
            MostrarEstado($"Siguiente en {especialidad}: {siguientePaciente.Nombre} (ID: {siguientePaciente.Id}).", false);
        }

        // Vaciar la cola de la especialidad actual
        private void btnVaciarEspecialidad_Click(object sender, EventArgs e)
        {
            var especialidad = cboEspecialidad.SelectedItem?.ToString();
            if (string.IsNullOrWhiteSpace(especialidad))
            {
                MostrarEstado("Selecciona una especialidad.", true);
                return;
            }

            if (!_colasPorEspecialidad.TryGetValue(especialidad, out var cola) || cola.Count ==0)
            {
                MostrarEstado($"La cola de {especialidad} ya está vacía.", true);
                return;
            }

            var confirmacion = MessageBox.Show($"¿Vaciar toda la cola de {especialidad}?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmacion == DialogResult.Yes)
            {
                // Mejor usar Clear() para no reemplazar la instancia referenciada
                cola.Clear();
                MostrarEstado($"Cola de {especialidad} vaciada.", false);
                RefrescarVista();
            }
        }

        // Ver un resumen con el total por especialidad
        private void btnVerTodas_Click(object sender, EventArgs e)
        {
            var totalPacientes = _colasPorEspecialidad.Sum(par => par.Value.Count);
            var lineasResumen = new List<string> { $"Resumen de colas (Total pacientes: {totalPacientes})" };
            foreach (var par in _colasPorEspecialidad)
            {
                lineasResumen.Add($"- {par.Key}: {par.Value.Count} paciente(s).");
            }
            MessageBox.Show(string.Join(Environment.NewLine, lineasResumen), "Resumen de todas las colas", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Muestra el enunciado de la asignación
        private void btnVerAsignacion_Click(object sender, EventArgs e)
        {
            string textoAsignacion =
                "Crear colas de atención en una clínica médica según la especialidad que se busca.\n" +
                "Según la especialidad, almacenar a cada paciente en una cola distinta.\n" +
                "El programa debe permitir encolar, atender (dequeue), ver el siguiente (peek),\n" +
                "y visualizar el estado de la cola por especialidad.\n\n" +
                "Este botón muestra de qué trata la asignación.";
            MessageBox.Show(textoAsignacion, "Asignación", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Cambia la especialidad seleccionada -> refrescar la tabla
        private void cboEspecialidad_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefrescarVista();
        }

        // Reconstruye la vista (DataGridView) para la especialidad actual
        private void RefrescarVista()
        {
            var especialidad = cboEspecialidad.SelectedItem?.ToString();
            if (string.IsNullOrWhiteSpace(especialidad))
            {
                dgvCola.DataSource = null;
                lblTituloCola.Text = "Cola de: (sin especialidad)";
                return;
            }

            lblTituloCola.Text = $"Cola de: {especialidad}";

            // Intentar obtener la cola de la especialidad
            if (!_colasPorEspecialidad.TryGetValue(especialidad, out var cola))
            {
                dgvCola.DataSource = null;
                return;
            }

            // Proyección a una lista anónima para mostrar en la grilla
            var datosCola = cola
                .Select((p, indice) => new
                {
                    Posicion = indice +1,
                    p.Id,
                    Nombre = p.Nombre,
                    Ingreso = p.HoraIngreso.ToString("yyyy-MM-dd HH:mm:ss")
                })
                .ToList();

            dgvCola.DataSource = datosCola;

            // Cambiar encabezado de columna "Id" a "Cédula"
            if (dgvCola.Columns.Contains("Id"))
            {
                dgvCola.Columns["Id"].HeaderText = "Cédula";
            }

            dgvCola.AutoResizeColumns();
        }

        // Muestra mensajes de estado en la UI (verde = ok, rojo = error)
        private void MostrarEstado(string mensaje, bool esError)
        {
            lblEstado.Text = mensaje;
            lblEstado.ForeColor = esError ? System.Drawing.Color.Firebrick : System.Drawing.Color.ForestGreen;
        }

        // Enter para encolar rápidamente desde los TextBox
        private void txtNombre_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; btnEncolar.PerformClick(); }
        }
        private void txtId_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; btnEncolar.PerformClick(); }
        }

        // Aviso cuando se ingresen caracteres inválidos en el nombre (no bloquea la escritura)
        private void txtNombre_TextChangedValidacionNombre(object sender, EventArgs e)
        {
            var texto = txtNombre.Text ?? string.Empty;
            if (!texto.All(c => char.IsLetter(c) || char.IsWhiteSpace(c)))
            {
                errorProvider?.SetError(txtNombre, "El nombre solo debe contener letras.");
                MostrarEstado("El nombre solo debe contener letras.", true);
            }
            else
            {
                errorProvider?.SetError(txtNombre, "");
            }
        }

        // Aviso cuando el ID no contenga al menos un número (no bloquea la escritura)
        private void txtId_TextChangedValidacionId(object sender, EventArgs e)
        {
            var texto = txtId.Text ?? string.Empty;
            if (!texto.Any(char.IsDigit))
            {
                errorProvider?.SetError(txtId, "El ID debe contener al menos un número.");
                MostrarEstado("El ID debe contener al menos un número.", true);
            }
            else
            {
                errorProvider?.SetError(txtId, "");
            }
        }

        // Dar formato automático cuando el foco salga del cuadro de nombre
        private void txtNombre_Leave(object sender, EventArgs e)
        {
            var valor = txtNombre.Text ?? string.Empty;
            if (valor.Length ==0) return;

            // Solo si es válido, aplicar formato
            if (valor.All(c => char.IsLetter(c) || char.IsWhiteSpace(c)))
            {
                txtNombre.Text = FormatearNombre(valor);
            }
        }

        // Convierte a Título: cada palabra con inicial mayúscula y resto minúsculas (respeta cultura)
        private static string FormatearNombre(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor)) return string.Empty;
            var trimmed = valor.Trim();
            var ti = CultureInfo.CurrentCulture.TextInfo;
            return ti.ToTitleCase(ti.ToLower(trimmed));
        }
    }

    // Modelo simple de paciente (datos mínimos)
    internal class Paciente
    {
        public string Id { get; set; } = ""; // Identificador/cédula del paciente
        public string Nombre { get; set; } = ""; // Nombre del paciente
        public string Especialidad { get; set; } = ""; // Especialidad de atención
        public DateTime HoraIngreso { get; set; } // Fecha/hora en que se encola
    }
}
