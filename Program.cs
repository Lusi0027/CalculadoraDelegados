
namespace SistemaDeCálculoDinámico
{
    internal class Program
    {
        public delegate int Operaciones(int a, int b);

        static int Sumar(int a, int b)
        {
            return a + b;
        }

        static int Restar(int a, int b)
        {
            return a - b;
        }

        static int Multiplicar(int a, int b)
        {
            return a * b;
        }

        static int Dividir(int a, int b)
        {
            return a / b;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Sistema de cálculo dinámico");
            Console.WriteLine();

            Dictionary<string, Operaciones> op = new()
            {
              { "1", Sumar },
              { "2", Restar },
              { "3", Multiplicar },
              { "4", Dividir }
            };

            Console.WriteLine("1. Sumar, 2. Restar, 3. Multiplicar, 4. Dividir");
            Console.Write("Seleccione la operacion que desee realizar: ");
            string opcion = Console.ReadLine();

            Console.Write("Ingrese el primer digito: ");
            int a = int.Parse(Console.ReadLine());

            Console.Write("Ingrese el segundo digito: ");
            int b = int.Parse(Console.ReadLine());

            int resultado = op[opcion](a, b);
            Console.WriteLine($"El resultado es: {resultado}");
        }

    }
        
}

