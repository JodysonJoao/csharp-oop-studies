using System;

namespace TerceiroExercicio
{
    class Program
    {
        static void Main(string[] args)
        {
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine("INSIRA O HORARIO DO COMEÇO DO JOGO");
                int horarioInicio = int.Parse(Console.ReadLine());

                Console.WriteLine("INSIRA O HORARIO DO FINAL DO JOGO");
                int horarioFim = int.Parse(Console.ReadLine());

                if (horarioInicio > horarioFim)
                {
                    int horas = 24 - horarioInicio + horarioFim;
                    Console.WriteLine($"Seu jogo durou {horas}h");
                }
                else if (horarioInicio < horarioFim)
                {
                    int horas = horarioFim - horarioInicio;
                    Console.WriteLine($"Seu jogo durou{horas}h");
                }
                else
                {
                    Console.WriteLine("O JOGO DUROU 24h");
                }
            }
        }
    }
}