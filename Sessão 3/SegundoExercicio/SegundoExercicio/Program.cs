using System.Globalization;

namespace SegundoExercicio 
{
    class Program 
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Entre com seu nome completo:");
            string NomeCompleto = Console.ReadLine();
            Console.WriteLine("Quantos quartos tem na sua casa?");
            int Quartos = int.Parse(Console.ReadLine());
            Console.WriteLine("Entre com o preço de um produto:");
            double Preco = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            Console.WriteLine("Entre com seu último nome, idade e altura (mesma linha)");
            string[] vet = Console.ReadLine().Split(" ");
            string Nome = vet[0];
            int Idade = int.Parse(vet[1]);
            double Altura = double.Parse(vet[2], CultureInfo.InvariantCulture);

            Console.WriteLine($"{NomeCompleto}");
            Console.WriteLine($"{Quartos}");
            Console.WriteLine($"{Preco.ToString("F2", CultureInfo.InvariantCulture)}");
            Console.WriteLine($"{Nome}");
            Console.WriteLine($"{Idade}");
            Console.WriteLine($"{Altura.ToString("F2", CultureInfo.InvariantCulture)}");
        }
    }
}