using System; 
namespace newton
{
    class Program
    {
        static void Main(string[] args)
        {
            // Обчислення квадратного кореня з числа N (наприклад, N = 16)
            double N = 16.0;
            // Початкове припущення (старт ітерацій)
            double x_prev = N / 2.0; 
            // Нове значення
            double x_curr = 0.0;
            // Допустима похибка (критерій зупинки)
            const double tolerance = 0.00000001; 
            int iterations = 0;

            Console.WriteLine($"\nОбчислення кореня з {N} методом Ньютона:");
            Console.WriteLine($"Початкове припущення: {x_prev}");
            
            do
            {
                // Формула методу Ньютона: x_curr = 0.5 * (x_prev + N / x_prev)
                x_curr = 0.5 * (x_prev + N / x_prev);
                iterations++;

                Console.WriteLine($"Iтерацiя {iterations}: x = {x_curr}");
                
                // Перевірка критерію зупинки: |x_curr - x_prev| < tolerance
                if (Math.Abs(x_curr - x_prev) < tolerance)
                {
                    break;
                }
                
                x_prev = x_curr; // Оновлення для наступної ітерації

            } while (true); // Цикл продовжиться до досягнення похибки
            
            Console.WriteLine("-----------------------------");
            Console.WriteLine($"Результат (x): {x_curr}");
            Console.WriteLine($"Перевiрка (Math.Sqrt): {Math.Sqrt(N)}");
            Console.WriteLine($"Кiлькiсть iтерацiй: {iterations}");
            
            Console.WriteLine("\nНатиснiть <ENTER> для виходу.");
            Console.ReadLine();
        }
    }
}