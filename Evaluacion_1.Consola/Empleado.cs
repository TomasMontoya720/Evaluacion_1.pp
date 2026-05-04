using Evaluacion_1.Back;
using System;
using System.Collections.Generic;
using System.Text;

namespace Programacion_II_2026.EvaluacionesEmpleado
{
    public class Empleado : Persona
    {
        public string CUIL { get; set; }
        public int Id { get; set; }
        public string DNI { get; set; }
        public string Nombre { get; set; }
        

        
        public override void MostrarInformacion()
        {
            Console.WriteLine($"ID: {Id}, CUIL: {CUIL}, Nombre: {Nombre}");
        }
    }
}
