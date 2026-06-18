using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HerenciaPolimorfismoApp
{
    public class Perro : Mascota
    {
        public bool EsEntrenado { get; set; }

        public override void EmitirSonido()
        {
            Console.WriteLine("Guau");
        }

        public override void RealizarExamen()
        {
            Console.WriteLine($"Revisando articulaciones y vacunas de {Nombre}.");

            if (EsEntrenado)
            {
                Console.WriteLine($"{Nombre} es un perro entrenado.");
            }
            else
            {
                Console.WriteLine($"{Nombre} no está entrenado.");
            }
        }
    }
}
