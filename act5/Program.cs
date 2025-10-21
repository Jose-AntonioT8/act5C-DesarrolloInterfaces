using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace act5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Introduce un numero para calcular su potencia: ");
            double numero = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Introduce la potencia a la que quieres elevar el numero: ");
            double potencia = Convert.ToDouble(Console.ReadLine());
            double resultado = 1;
            for (int i = 1; i <= potencia; i++)
            {
                resultado = resultado * numero;
            }
            Console.WriteLine("El resultado es: " + resultado);
        }
    }
}
