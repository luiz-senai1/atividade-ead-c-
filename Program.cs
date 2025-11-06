//Curso de C# - Aprenda o essencial em 5 HORAS - Victor Lima

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


class Program
{

    // static string meu_nome_completo = "Luiz Campos"; escopo global

    // enum cor { Azul, Verde, Amarelo, Vermelho}
    // enum Opcao { Criar = 1, Deletar, Editar, Listar, Atualizar}
    static void Main(string[] args)
    {
        // Console.WriteLine(meu_nome_completo);

        // int contador = 0;
        // while (contador < 10)
        // {
        //     Console.WriteLine($"Está rodando pela {contador+1} vez");
        //     contador++;
        // }

        // int contador = 0;
        // do
        // {
        //     Console.WriteLine("do while");
        //     contador++;
        // } while (contador < 10);

        // string[] nomes = { "Luiz", "Campos" };

        // foreach (string nome in nomes)
        // {
        //     Console.WriteLine(nome);
        // }

        // int[] numeros = new int[8];

        // for (int i = 0; i < numeros.Length; i++)
        // {
        //     Console.WriteLine("insira");
        //     numeros[i] = int.Parse(Console.ReadLine());
        // }

        // string[] nomes = { "Luiz", "Campos" };

        // for (int i = 1; i >= 0; i--)
        // {
        //     Console.WriteLine(nomes[i]);
        // }

        // Console.WriteLine("Selecione uma das opções abaixo: ");
        // Console.WriteLine("1 - Criar \n2 - Deletar\n3 - Editar\n4 - Listar\n5 - Atualizar");

        // int index = int.Parse(Console.ReadLine());

        // Opcao opcao_selecionada = (Opcao)index;

        // switch (opcao_selecionada)
        // {
        //     case Opcao.Criar:
        //         Console.WriteLine("Você vai criar!");
        //         break;

        //     case Opcao.Deletar:
        //         Console.WriteLine("Você vai deletar!");
        //         break;

        //     case Opcao.Editar:
        //         Console.WriteLine("Você vai editar!");
        //         break;
        //     default:
        //         Console.WriteLine("Não está no menu");
        //         break;
        // }

        // int - -156 como 32334
        // float - -15.6 como 232.132
        //bool - true ou false
        //string - "dasda dfsaasdas"
        //char - 'a'

        // A-Z
        // 0 - 9
        // @ $ .
        // _
        // nada que seja do c# - using, class, static...

        // int SegundaGuerraMundial = 1942;
        // string corFavorita = "Vermelho";
        // float velocidadeF1 = 294.48f; // colocar F no final de número com variável float
        // bool SegundaGuerraMundialAconteceu = true;

        // Console.WriteLine(SegundaGuerraMundial);
        // Console.WriteLine(corFavorita);
        // Console.WriteLine(velocidadeF1);
        // Console.WriteLine(SegundaGuerraMundialAconteceu);

        // velocidadeF1 = 348.29f;
        // corFavorita = "Roxo";

        // Console.WriteLine(velocidadeF1);
        // Console.WriteLine(corFavorita);

        // Console.WriteLine("Hello World!");
        // Console.WriteLine("Meu nome é Luiz");

        // var corFavorita = "Vermelho";
        // var modeloDoProduto = 2323;

        // dynamic corFavorita = "vermelho";

        // const é usada quando é um valor muito importante, não pode ser alterado!

        // const float PI = 3.14351234f;

        // Console.WriteLine("Escreva seu nome: ");
        // string nome = Console.ReadLine();

        // int numeroQualquer = 20 + 20 - 80;
        // int numeroMult = 10 * 9;

        // Console.WriteLine(numeroQualquer);
        // Console.WriteLine(numeroMult);

        // operadores

        // > - < - >= - <= - == - !=

        // int a = 20;
        // int b = 300;
        // int c = -9;

        // operador lógico

        // (E OU AND) && e (OU / OR) ||  

        // if (a > c && a < b)
        // {
        //     Console.WriteLine("É verdade");
        // }
        // else if (20 == 20)
        // {
        //     Console.WriteLine("Executou else if!");
        // }
        // else
        // {
        //     Console.WriteLine("Não é verdade");
        // }

        // Console.WriteLine("Insira sua idade: ");
        // int idade = int.Parse(Console.ReadLine());

        // if (idade >= 0 && idade <= 11)
        // {
        //     Console.WriteLine("Você é criança!");
        // }
        // else if (idade >= 12 && idade <= 18)
        // {
        //     Console.WriteLine("Você é adolescente!");
        // }
        // else if (idade >= 19 && idade <= 60)
        // {
        //     Console.WriteLine("Você é um aduto!");
        // }
        // else
        // {
        //     Console.WriteLine("Você é idoso!");
        // }

        // função:
        // GerarPreco(-40, "Curso de Node");

        // int soma1 = Somar(1, 2, 3);
        // int soma2 = Somar(47, 45, 56);
        // int soma3 = Somar(1, 2, 4);

        // Console.WriteLine(soma1);
        // Console.WriteLine(soma2);
        // Console.WriteLine(soma3);

        // string[] produtos = new string[5]{
        //     "cs",
        //     "fifa",
        //     "minecraft",
        //     "portal",
        //     "ufc-5"
        //     };

        // produtos[1] = "fifa 21";

        // int[] valores = { 1, 2, 3, 4 };

        // Console.WriteLine(produtos[1]);   
        // Console.WriteLine(valores[0]);   


        //switch é usado em múltiplas condições! mas não pode ser comparação (10 > 20)

        // string cor = "Azul";

        // switch (cor)
        // {
        //     case "Vermelho":
        //         Console.WriteLine("Sua cor favorita é vermelho!");
        //         break;
        //     case "Azul":
        //         Console.WriteLine("Sua cor favorita é Azul!");
        //         break;
        //     case "Amarelo":
        //         Console.WriteLine("Sua cor favorita é Amarelo!");
        //         break;
        //     default:
        //         Console.WriteLine("Sua cor favorita eu não sei");
        //         break;
        // }

        // cor cor_favorita = cor.Vermelho;
        // cor cor_favorita_carla = cor.Azul;

        // Console.WriteLine((cor)2);
        // Console.WriteLine(cor_favorita_carla);

    }

    //função

    // static void ExibirMsg()
    // {
    //     Console.WriteLine("Esse sistema é show de bola");
    //     Console.WriteLine("Estou usando funções");
    //     Console.WriteLine("Bem-vindo!");
    // }

    // static void GerarPreco(int preco, string nome)
    // {
    //     // Console.WriteLine($"Nome do produto {nome}");
    //     // Console.WriteLine(preco);
    //     int precoAbs = Math.Abs(preco);

    //     int valorFinal = precoAbs + (2 * precoAbs);
    //     Console.WriteLine($"Valor final é: {valorFinal}");
    // }

    // static int Somar(int a, int b, int c)
    // {
    //     int resultado_final = a + b + c;
    //     return resultado_final;
    // }
}