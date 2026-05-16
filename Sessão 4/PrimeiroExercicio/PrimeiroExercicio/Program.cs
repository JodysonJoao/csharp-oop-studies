using System;

namespace PrimeiroExercicio
{
    class Program
    {
        public static void Main(string[] args)
        {
            Pessoa x = new();
            Pessoa y = new();

            Console.WriteLine("Dados da primeira pessoa");
            Console.Write("Digite o nome: ");
            x.Nome = Console.ReadLine();
            Console.Write("Digite a idade: ");
            x.Idade = int.Parse(Console.ReadLine());
            Console.Write("Digite o nome: ");
            y.Nome = Console.ReadLine();
            Console.Write("Digite a idade: ");
            y.Idade = int.Parse(Console.ReadLine());

            if (x.Idade > y.Idade)
            {   
                Console.WriteLine($"Pessoa mais velha: {x.Nome}");
            }
            else if (y.Idade > x.Idade)
            {
                Console.WriteLine($"Pessoa mais velha: {y.Nome}");
            }
            else
            {
                Console.WriteLine("As pessoas tem a mesma idade.");
            }

        }
    }
}