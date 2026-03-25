namespace zad3
{
    internal class Program
    {
        static void Main(string[] args)
        {
                Console.WriteLine("=== КАЛКУЛАТОР ===");

                Console.Write("Въведете първо число: ");
                double a = double.Parse(Console.ReadLine());

                Console.Write("Въведете второ число: ");
                double b = double.Parse(Console.ReadLine());

                Console.WriteLine("\nИзберете операция:");
                Console.WriteLine("1 - Събиране");
                Console.WriteLine("2 - Изваждане");
                Console.WriteLine("3 - Умножение");
                Console.WriteLine("4 - Деление");
                Console.WriteLine("5 - Степенуване (a^n)");
                Console.WriteLine("6 - Коренуване (√a)");

                int choice = int.Parse(Console.ReadLine());

                double result = 0;

                switch (choice)
                {
                    case 1:
                        result = Calculator.Add(a, b);
                        break;
                    case 2:
                        result = Calculator.Subtract(a, b);
                        break;
                    case 3:
                        result = Calculator.Multiply(a, b);
                        break;
                    case 4:
                        result = Calculator.Divide(a, b);
                        break;
                    case 5:
                        Console.Write("Въведете степен (цяло число): ");
                        int n = int.Parse(Console.ReadLine());
                        result = Calculator.Power(a, n);
                        break;
                    case 6:
                        result = Calculator.Sqrt(a);
                        break;
                    default:
                        Console.WriteLine("Невалиден избор!");
                        return;
                }

                Console.WriteLine($"Резултат: {result:F2}");
            }
        }
    }
    

