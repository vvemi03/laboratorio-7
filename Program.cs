using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semana5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n;
            int s = 0;

            Console.Write("Ingresar el numero: ");
            n=int.Parse(Console.ReadLine());

            while (n > 0)
            {
                n = n /10;
                s++;
            }

            Console.WriteLine("Cantidad de digitos: {0}",s);;
        }
    }
}
