using System;

namespace ProgramaExercicios
{
    internal class Program
    {
        // VARIÁVEL PARTILHADA POR TODAS AS FUNÇÕES
        static string nome = "";

        static void Main(string[] args)
        {
            // Pedir o nome ao utilizador
            Console.WriteLine("Como te chamas?");
            nome = Console.ReadLine() ?? "";

            // MENU PRINCIPAL
            while (true)
            {
                Console.Clear();

                Console.WriteLine("Bem-vindo " + nome);
                Console.WriteLine("Programa de exercícios");
                Console.WriteLine("----------------------------------------");
                Console.WriteLine("1 - Calculadora de médias");
                Console.WriteLine("2 - Antecessor e sucessor");
                Console.WriteLine("3 - Desconto de 30%");
                Console.WriteLine("4 - Média ponderada");
                Console.WriteLine("0 - Sair");
                Console.WriteLine("----------------------------------------");

                Console.Write("Escolha uma opção: ");
                string opcao = Console.ReadLine() ?? "";

                // VÁRIAS OPÇÕES DO MENU
                switch (opcao)
                {
                    case "1":
                        CalculadoraMedia();
                        break;

                    case "2":
                        AntecessorSucessor();
                        break;

                    case "3":
                        Desconto30();
                        break;

                    case "4":
                        MediaPonderada();
                        break;

                   
                    case "0":
                        Console.WriteLine("Até à próxima " + nome);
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

        // FUNÇÕES AUXILIARES

        // FUNÇÃO PARA PEDIR E VALIDAR NÚMEROS REAIS
        static float PedirNumero(string mensagem)
        {
            float numero;

            Console.WriteLine(mensagem);

            while (!float.TryParse(Console.ReadLine(), out numero)
                   || float.IsNaN(numero)
                   || float.IsInfinity(numero))
            {
                Console.WriteLine("Número inválido! Tente novamente.");
            }

            return numero;
        }

        // FUNÇÃO PARA PEDIR E VALIDAR NÚMEROS INTEIROS
        static int PedirInteiro(string mensagem)
        {
            int numero;

            Console.WriteLine(mensagem);

            while (!int.TryParse(Console.ReadLine(), out numero))
            {
                Console.WriteLine("Número inválido! Tente novamente.");
            }

            return numero;
        }

        // FUNÇÃO PARA VALIDAR NÚMEROS POSITIVOS
        static float PedirPositivo(string mensagem)
        {
            float numero;

            numero = PedirNumero(mensagem);

            while (numero <= 0)
            {
                numero = PedirNumero("Introduza um número superior a zero.");
            }

            return numero;
        }

        // FUNÇÃO PARA PEDIR E VALIDAR NOTAS
        static float PedirNota(string disciplina)
        {
            float nota;

            nota = PedirNumero("Insira a nota de " + disciplina);

            while (nota < 0 || nota > 20)
            {
                nota = PedirNumero("Introduza uma nota entre 0 e 20.");
            }

            return nota;
        }

        // FUNÇÃO PARA PEDIR E VALIDAR PESOS
        static float PedirPeso(string disciplina)
        {
            float peso;

            peso = PedirPositivo("Insira o peso de " + disciplina);

            return peso;
        }

        /*
        1 – Média de Português, Inglês e Matemática

        Ler nota de Português
        Ler nota de Matemática
        Ler nota de Inglês
        Somar as três notas e dividir por 3
        Escrever o resultado da média
        */

        static void CalculadoraMedia()
        {
            Console.Clear();

            // Declaração de variáveis
            float portugues, ingles, matematica, media;

            // Pedir as notas
            portugues = PedirNota("Português");
            ingles = PedirNota("Inglês");
            matematica = PedirNota("Matemática");

            // Calcular a média
            media = (portugues + ingles + matematica) / 3;

            // Apresentar o resultado
            Console.WriteLine(nome + ", a sua média é "
                + media.ToString("F2"));
        }

        /*
        2 – Antecessor e sucessor

        Ler um número inteiro
        Calcular antecessor = número - 1
        Calcular sucessor = número + 1
        Escrever o antecessor e o sucessor
        */

        static void AntecessorSucessor()
        {
            Console.Clear();

            // Declaração de variáveis
            int numero;
            long antecessor, sucessor;

            // Pedir um número
            numero = PedirInteiro("Introduza um número inteiro");

            // Calcular o antecessor e o sucessor
            antecessor = numero - 1L;
            sucessor = numero + 1L;

            // Apresentar os resultados
            Console.WriteLine("O número inserido foi " + numero);
            Console.WriteLine("O antecessor é " + antecessor);
            Console.WriteLine("O sucessor é " + sucessor);
        }

        /*
        3 – Promoção de 30%

        Ler o preço da peça
        Calcular desconto = preço * 30 / 100
        Calcular novo preço = preço - desconto
        Escrever o novo preço
        */

        static void Desconto30()
        {
            Console.Clear();

            // Declaração de variáveis
            float preco, desconto, precoFinal;

            // Pedir o preço
            preco = PedirPositivo("Quanto custa a peça de vestuário?");

            // Calcular o desconto
            desconto = preco * 0.30f;

            // Calcular o preço final
            precoFinal = preco - desconto;

            // Apresentar os resultados
            Console.WriteLine("Preço inicial: "
                + preco.ToString("F2") + " euros");

            Console.WriteLine("Desconto de 30%: "
                + desconto.ToString("F2") + " euros");

            Console.WriteLine("Preço final: "
                + precoFinal.ToString("F2") + " euros");
        }

        /*
        4 – Média ponderada

        Ler as três notas
        Ler o peso de cada nota
        Multiplicar cada nota pelo seu peso
        Somar os resultados
        Dividir pela soma dos pesos
        Escrever a média ponderada
        */

        static void MediaPonderada()
        {
            Console.Clear();

            // Declaração de variáveis
            float portugues, ingles, matematica;
            float peso1, peso2, peso3;
            float media;

            // Pedir as notas e os pesos
            portugues = PedirNota("Português");
            peso1 = PedirPeso("Português");

            ingles = PedirNota("Inglês");
            peso2 = PedirPeso("Inglês");

            matematica = PedirNota("Matemática");
            peso3 = PedirPeso("Matemática");

            // Calcular a média ponderada
            media = (portugues * peso1 + ingles * peso2
                + matematica * peso3)
                / (peso1 + peso2 + peso3);

            // Apresentar o resultado
            Console.WriteLine(nome + ", a sua média ponderada é "
                + media.ToString("F2"));
        }

}
}