namespace HerenciaPolimorfismoApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Mascota> pacientes = new List<Mascota>();

            pacientes.Add(new Perro
            {
                Nombre = "Rex",
                EsEntrenado = true
            });

            pacientes.Add(new Gato
            {
                Nombre = "Mich"
            });

            Console.WriteLine("Turnos del día");

            foreach (Mascota paciente in pacientes)
            {
                Console.WriteLine($"\nAtendiendo a: {paciente.Nombre}");

                paciente.EmitirSonido();
                paciente.RealizarExamen();

                Console.WriteLine("");
            }

            Console.ReadKey();
        }
    }
}