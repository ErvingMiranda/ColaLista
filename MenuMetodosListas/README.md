# MenuMetodosListas

Aplicación Windows Forms (.NET8) para practicar operaciones con `List<T>`:

- Agregar, Insertar, Mostrar por índice, Recorrer con foreach
- Modificar por índice, Eliminar por valor, Eliminar por índice, Limpiar
- Contains, IndexOf, Count
- Vista ordenada (Sort sin modificar la lista de trabajo)
- Reverse, ToList (copia)

Atajos:
- F11: Pantalla completa
- Esc: Salir de pantalla completa

Requisitos
- .NET8 SDK

Cómo ejecutar
1. Restaurar/compilar: `dotnet build`
2. Ejecutar: `dotnet run`

Estructura
- `Form1`: interfaz principal y lógica de operaciones
- `FormAyuda`: enunciado y glosario
- `Theme`: estilos visuales

Notas de UI
- Se reemplazó el layout absoluto por `TableLayoutPanel` y `FlowLayoutPanel` para evitar solapamientos y mejorar el redimensionamiento.
