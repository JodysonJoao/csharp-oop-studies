using System;

namespace SegundoExercicio
{
    class Program 
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Entre respectivamente com os valores da altura e largura do retângulo");
            Retangulo retangulo = new();

            retangulo.Altura = double.Parse(Console.ReadLine());
            retangulo.Largura = double.Parse(Console.ReadLine());
            Console.WriteLine(retangulo.CalcArea);
            Console.WriteLine(retangulo.CalcPerimetro);
            Console.WriteLine(retangulo.CalcDiagonal);

        }
    }
}

