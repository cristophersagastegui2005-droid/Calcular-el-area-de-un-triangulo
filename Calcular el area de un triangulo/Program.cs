using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calcular_el_area_de_un_triangulo
{
    class Program
    {
        static void Main(string[] args)
        {
            int Base1, Altura2, Area;
            Console.WriteLine("Ingrese primero la base del triangulo luego la altura del triangulo: ");
            Base1 = int.Parse(Console.ReadLine());
            Altura2 = int.Parse(Console.ReadLine());

            Area = (Base1 * Altura2) / 2;

            Console.WriteLine("El resultado del area del triangulo es: " + Area);

        }
    }
}
