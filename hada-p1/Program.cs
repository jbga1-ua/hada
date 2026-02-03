using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hada_p1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string respuesta;
            do
            {
                Console.WriteLine("De que unidad parte? (s/m)");
                string unidad= Console.ReadLine();

                Console.WriteLine("Introduce la cantidad: ");
                double cantidad= double.Parse(Console.ReadLine());

                if(unidad== "s")
                {
                    double min = HadaP1.Seconds2Minutes(cantidad);
                    Console.WriteLine($"{cantidad} segundos son {min} minutos.");
                }
                else if(unidad == "m")
                {
                    double seg= HadaP1.Minutes2Seconds(cantidad);
                    Console.WriteLine($"{cantidad} minutos son {seg} segundos.");
                }

                Console.WriteLine("¿Quiere realizar otra converion? (s/n)");
                respuesta = Console.ReadLine(); ;
            } while(respuesta.ToLower()=="s");
        }
    }
}
