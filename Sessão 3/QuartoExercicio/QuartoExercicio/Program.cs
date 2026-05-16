namespace QuartoExercicio
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("INSIRA A SUA SENHA: ");
            string senha = Console.ReadLine();

            while (senha != "2002")
            {
                Console.WriteLine("SENHA INCORRETA, TENTE NOVAMENTE");
                Console.Write("INSIRA A SUA SENHA: ");
                senha = Console.ReadLine();
            }

            Console.WriteLine("ACESSO PERMITIDO");
        }
    }
}