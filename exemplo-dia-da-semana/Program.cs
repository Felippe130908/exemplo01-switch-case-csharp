using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exemplo_dia_da_semana
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //01º passo - decarar as variaveis
            int DiaDaSemana;

            //02º passo - entradas
            Console.Write("Digite um número de 1 a 7: ");
            DiaDaSemana = int.Parse(Console.ReadLine());

            //03 º passo - saida
            switch (DiaDaSemana)
            {
                case 1:
                    Console.WriteLine("hoje é Domingo");
                    break;

                case 2:
                    Console.WriteLine("Hoje é Segunda-Feira");
                    break;

                case 3:
                    Console.WriteLine("Hoje é Terça-Feira");
                    break;

                case 4:
                    Console.WriteLine("Hoje é Quarta-Feira");
                    break;

                case 5:
                    Console.WriteLine("Hoje é Quinta-Feira");
                    break;

                case 6:
                    Console.WriteLine("Hoje é Sexta-Feira");
                    break;

                case 7:
                    Console.WriteLine("Hoje é Sábado");
                    break;

                default:
                    Console.WriteLine("Você deve digitar um número de 1 a 7!");
                    break;
            }

            Console.ReadKey();
        }
    }
}
