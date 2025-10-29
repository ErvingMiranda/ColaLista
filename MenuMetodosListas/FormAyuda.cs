using System.Windows.Forms;

namespace ListasWinFormsDemo
{
    public partial class FormAyuda : Form
    {
        public FormAyuda()
        {
            InitializeComponent();
            ApplyTheme();
            CargarTextos();
        }

        private void ApplyTheme()
        {
            Theme.StyleForm(this);
            // Básico: estilizamos las RichTextBox a juego
            txtAsignacion.BackColor = Theme.Card;
            txtAsignacion.ForeColor = Theme.Text;
            txtAsignacion.BorderStyle = BorderStyle.FixedSingle;

            txtGlosario.BackColor = Theme.Card;
            txtGlosario.ForeColor = Theme.Text;
            txtGlosario.BorderStyle = BorderStyle.FixedSingle;

            Theme.StyleButton(btnCerrar, primary: false);
        }

        private void CargarTextos()
        {
            txtAsignacion.Text =
@"Enunciado de la asignación
Crear un programa en Windows Forms que ejemplifique el uso de listas (List<T>) realizando las operaciones mencionadas en el glosario. La lista original debe contener los miembros del equipo:
• Erving: 17
• Fernando: 17
• Osman: 17
• Mery: 17

Requisitos clave:
1) Demostrar: agregar (Add), insertar en índice (Insert), mostrar por índice, mostrar todos con foreach, modificar por índice, eliminar por valor (Remove), eliminar en índice (RemoveAt), limpiar (Clear), contiene (Contains), índice de (IndexOf), contar (Count), ordenar (Sort), invertir (Reverse) y copiar (ToList).
2) Al ordenar, debe conservarse la lista anterior para poder mostrar ambas: la original y la ordenada (sin modificar la lista de trabajo).
3) La interfaz debe permitir visualizar en paralelo la lista original, la lista de trabajo, la vista ordenada y la copia (ToList).
4) Debe poder alternarse a pantalla completa con F11 y salir con Esc.";

            txtGlosario.Text =
@"Glosario (List<T>)
• Add: Agrega un elemento al final de la lista.
• Insert: Inserta un elemento en una posición específica (0..Count).
• Indexer [i]: Accede/modifica el elemento en el índice i.
• foreach: Recorre los elementos de una colección para mostrarlos/procesarlos.
• Remove: Elimina la primera coincidencia de un elemento (usa igualdad).
• RemoveAt: Elimina el elemento en el índice indicado.
• Clear: Vacía por completo la lista.
• Contains: Verifica si existe un elemento que cumpla la condición; aquí, si el nombre está.
• IndexOf: Devuelve el índice de la primera coincidencia del elemento.
• Count: Cantidad de elementos en la lista.
• Sort: Ordena la lista; en esta app se muestra una 'vista' ordenada sin alterar la de trabajo.
• Reverse: Invierte el orden de los elementos.
• ToList: Crea una nueva lista a partir de otra (copia superficial).

Nota: Para que Remove/IndexOf funcionen por (Nombre, Edad), la clase Miembro implementa IEquatable<Miembro> y GetHashCode().";
        }
    }
}
