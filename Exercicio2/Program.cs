using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercicio2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Casa casa = new Casa();
            casa.EntrarNaCasa();
        }


        public class Casa
        {
            public Porta porta;

            public Casa()
            {
                porta = new Porta();
            }

            public void EntrarNaCasa()
            {
                Console.WriteLine("");
                porta.Abrir();
            }
        }

        public class Porta
        {
            public void Abrir()
            {
                Console.WriteLine("A porta foi aberta!");
            }
        }
    }
}
