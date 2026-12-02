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

           




            Console.WriteLine("Bem vindo ao Programa de calcular a media");


            Console.WriteLine("insira a nota de portugues");
            portugues=float.Parse(Console.ReadLine());


            Console.WriteLine("insira a nota de matematica");
            matematica = float.Parse(Console.ReadLine());
           
            
            Console.WriteLine("insira a nota de ingles");
            ingles = float.Parse(Console.ReadLine());

            media = (portugues + matematica + ingles) / 3;


            Console.WriteLine("a sua media é " + media );

            Console.WriteLine("Pressione uma tecla para sair...");
            Console.ReadKey();


        }
    }
}
