using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace average_calculator_for_3_subjects
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //variaveis
            float portugues ;
            float ingles;
            float matematica;
            float media;
            string nome;

            Console.WriteLine("Bem vindo ao Programa de calcular a media");
            Console.WriteLine("como te chamas?");
            nome=Console.ReadLine();


            Console.WriteLine("insira a nota de portugues");
            portugues=float.Parse(Console.ReadLine());


            Console.WriteLine("insira a nota de matematica");
            matematica = float.Parse(Console.ReadLine());
           
            
            Console.WriteLine("insira a nota de ingles");
            ingles = float.Parse(Console.ReadLine());

            media = (portugues + matematica + ingles) / 3;
            //.tostring("F2")) Limita a 2 casas decimais.


            Console.WriteLine( nome + " a sua media é " + media.ToString("F2"));

            Console.WriteLine("Pressione uma tecla para sair...");
            Console.ReadKey();


        }
    }
}
