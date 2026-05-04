using Evaluacion_1.Back;
using System;
using System.Collections.Generic;
using System.Text;

namespace Programacion_II_2026.Evaluaciones
{
    public class Alumno : Persona
    {
        public string Materia { get; set; }

        
        public override void MostrarInformacion()
        {
            base.MostrarInformacion();
            Console.WriteLine($"Materia: {Materia}");
        }
    }

}

