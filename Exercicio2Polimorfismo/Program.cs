using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercicio2Polimorfismo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Funcionario professor = new Professor();
            Funcionario engenheiro = new Engenheiro();
           
            professor.Trabalhar();
            engenheiro.Trabalhar();
        }
        class Funcionario
        {
            public virtual void Trabalhar()
            {
                Console.WriteLine("O funcionário está trabalhando.");
            }
        }
        class Professor : Funcionario
        {
            public override void Trabalhar()
            {
                Console.WriteLine("O professor está dando aula.");
            }
        }

        class Engenheiro : Funcionario
        {
            public override void Trabalhar()
            {
                Console.WriteLine("O engenheiro está projetando um novo sistema.");
            }
        }
    }
}
