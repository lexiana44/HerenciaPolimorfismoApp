using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HerenciaPolimorfismoApp
{
    public class Gato : Mascota
    {
        public override void EmitirSonido()
        {
            Console.WriteLine("Miau");
        }

        public override void RealizarExamen()
        {
            Console.WriteLine($"Revisando reflejos y pelaje de {Nombre}.");
        }
    }
}
