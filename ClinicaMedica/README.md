# ClinicaMedica

Aplicación Windows Forms (.NET) para gestionar colas de pacientes por especialidad en una clínica.

Características principales:
- Encolar pacientes por especialidad
- Atender (dequeue)
- Ver el siguiente (peek)
- Vaciar cola de una especialidad
- Resumen de todas las colas

Requisitos:
- .NET SDK8 o superior

Cómo ejecutar:
1. Restaurar y compilar
 - dotnet restore
 - dotnet build
2. Ejecutar
 - dotnet run

Estructura:
- Program.cs: punto de entrada
- Form1.cs / Form1.Designer.cs: lógica y diseño del formulario
- ClinicaMedica.csproj: configuración del proyecto

Notas:
- Los nombres de variables y comentarios están en español y se mantuvieron concisos para facilitar la lectura.
