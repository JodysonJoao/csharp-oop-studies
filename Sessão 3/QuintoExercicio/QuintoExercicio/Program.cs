namespace QuintoExercicio
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Digite um valor: ");
            int N = int.Parse(Console.ReadLine());
            if (N < 1)
            {
                Console.WriteLine("Por favor, digite um número inteiro positivo.");
                return;
            }

            else if (N > 1000)
            {
                Console.WriteLine("Por favor, digite um número menor");
            }
            else
            {
                for (int i = 1; i < N; i = i + 2)
                {
                    Console.WriteLine(i);
                }
            }

        }
    }
}
