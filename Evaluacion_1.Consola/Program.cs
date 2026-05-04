using Evaluacion_1.Back;
using Programacion_II_2026.Evaluaciones;
using Programacion_II_2026.EvaluacionesEmpleado;

Console.WriteLine("Programación II - 2026 - Evaluación 1");

Persona persona = new Persona { Id = 1, Nombre = "Juan" };
Alumno alumno = new Alumno { Id = 2, Nombre = "María", Materia = "Matemáticas" };
Empleado empleado = new Empleado { Id = 3, Nombre = "Carlos", CUIL = "20-12345678-9" };


Console.WriteLine("=== Persona ===");
persona.MostrarInformacion();

Console.WriteLine("\n=== Alumno ===");
alumno.MostrarInformacion();

Console.WriteLine("\n=== Empleado ===");
empleado.MostrarInformacion();

Console.ReadLine();
