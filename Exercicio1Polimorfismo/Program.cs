using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercicio1Polimorfismo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Polimorfismo: Exercício 1 (Overload) -> Multiplicação
            Calculo calc = new Calculo();
            calc.Somar(7, 3);
            calc.Somar(8, 4, 2);
            calc.Somar(2, 5, 9, 7);
        }
        public class Calculo
        {
            public void Somar(int a, int b)
            {
                Console.WriteLine(a * b);
            }
            public void Somar(int a, int b, int c)
            {
                Console.WriteLine(a * b * c);
            }
            public void Somar(int a, int b, int c, int d)
            {
                Console.WriteLine(a * b * c * d);
            }
        }
    }
}
