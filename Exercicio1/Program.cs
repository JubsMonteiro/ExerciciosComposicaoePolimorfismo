using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercicio1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Computador computador = new Computador();
            computador.LigarComputador();
        }


        public class Computador
        {
            public Processador processador;

            public Computador()
            {
                processador = new Processador();
            }

            public void LigarComputador()
            {
                Console.WriteLine("O computador está ligado.");
                processador.Iniciar();
            }
        }

        public class Processador
        {
            public void Iniciar()
            {
                Console.WriteLine("Processador iniciado.");
            }
        }
    }
}

