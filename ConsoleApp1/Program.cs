using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;



namespace ProgramaExercicios
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // MENU PRINCIPAL
            while (true)
            {
                Console.Clear();

                Console.WriteLine("Bem vindo ao programa de exercicios");
                Console.WriteLine("Escolha uma das seguintes funções");
                Console.WriteLine("--------------------------------");
                Console.WriteLine("1 - Calculadora de medias");
                Console.WriteLine("2 - Antecessor e sucessor");
                Console.WriteLine("0 - Sair");
                Console.WriteLine("--------------------------------");

                Console.Write("Escolha uma opção: ");
                string opcao = Console.ReadLine() ?? "";

                // VARIAS OPCOES DO MENU
                switch (opcao)
                {
                    case "1":
                        CalculadoraMedia();
                        break;

                    case "2":
                        AntecessorSucessor();
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Opção inválida!");
                        break;
                }

                Console.WriteLine();
                Console.WriteLine("Carregue numa tecla para voltar ao menu");
                Console.ReadKey();
            }
        }

        // FUNÇÃO 1 - CALCULADORA DE MEDIA
        static void CalculadoraMedia()
        {
            Console.Clear();

            // Variáveis
            string nome;
            float portugues;
            float ingles;
            float matematica;
            float media;

            // Pedir o nome
            Console.WriteLine("Como te chamas?");
            nome = Console.ReadLine() ?? "";

            // Pedir as notas
            portugues = PedirNota("Português");
            ingles = PedirNota("Inglês");
            matematica = PedirNota("Matemática");

            // Calcular a média
            media = (portugues + ingles + matematica) / 3;

            // Apresentar o resultado
            Console.WriteLine(nome + ", a sua média é " + media.ToString("F2"));
        }

        // FUNÇÃO 2 - ANTECESSOR E SUCESSOR
        static void AntecessorSucessor()
        {
            Console.Clear();

            Console.WriteLine("Antecessor e sucessor");

            // Colocar aqui o código do segundo exercício
        }

        // FUNÇÃO AUXILIAR - VALIDAR NOTAS
        static float PedirNota(string disciplina)
        {
            float nota;

            Console.WriteLine("Insira a nota de " + disciplina);

            while (!float.TryParse(Console.ReadLine(), out nota))
            {
                Console.WriteLine("Nota inválida! Tente novamente.");
            }

            return nota;
        }
    }
}
