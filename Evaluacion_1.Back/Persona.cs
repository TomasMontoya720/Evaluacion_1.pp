namespace Evaluacion_1.Back
{
    public class Persona
    {
        public int Id { get; set; }
        public string DNI { get; set; }
        public string Nombre { get; set; }

        public virtual void MostrarInformacion()
        {
            Console.WriteLine($"ID: {Id}, DNI: {DNI}, Nombre: {Nombre}");
        }
        public interface IPersona
        {
            int ID { get; set; }
            string Nombre { get; set; }
            void MostrarInformacion();

        }
    }
}
