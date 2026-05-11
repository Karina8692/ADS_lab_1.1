using System;
using System.Text;

namespace ADS_lab_1_1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            ArrayStack stack = new ArrayStack(5); 
            SinglyLinkedList list = new SinglyLinkedList();

            while (true)
            {
                Console.WriteLine("\n ГОЛОВНЕ МЕНЮ ");
                Console.WriteLine("1. Рівень 1: Векторний стек (Дійсні числа)");
                Console.WriteLine("2. Рівень 2: Односпрямований список (Рядки від -10 до 10)");
                Console.WriteLine("0. Вихід");
                Console.Write("Оберіть опцію: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        StackMenu(stack);
                        break;
                    case "2":
                        ListMenu(list);
                        break;
                    case "0":
                        Console.WriteLine("Завершення роботи програми.");
                        return;
                    default:
                        Console.WriteLine("Помилка: Невірний вибір. Спробуйте ще раз.");
                        break;
                }
            }
        }

        static void StackMenu(ArrayStack stack)
        {
            while (true)
            {
                Console.WriteLine("\n МЕНЮ СТЕКА ");
                Console.WriteLine("1. Додати елемент (Push)");
                Console.WriteLine("2. Видалити елемент (Pop)");
                Console.WriteLine("3. Вивести стек на екран (Print)");
                Console.WriteLine("0. Повернутися до головного меню");
                Console.Write("Оберіть опцію: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Введіть дійсне число (наприклад, 3,14): ");
                        if (double.TryParse(Console.ReadLine(), out double val))
                        {
                            bool added = stack.Push(val);
                            if (added)
                                Console.WriteLine($"Елемент {val} успішно додано до стека.");
                            else
                                Console.WriteLine("Помилка: Стек переповнений (IsFull).");
                        }
                        else
                        {
                            Console.WriteLine("Помилка: Введено некоректне дійсне число.");
                        }
                        break;
                    case "2":
                        try
                        {
                            double popped = stack.Pop();
                            Console.WriteLine($"Успішно видалено елемент: {popped}");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                        break;
                    case "3":
                        stack.Print();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Помилка: Невірний вибір.");
                        break;
                }
            }
        }

        static void ListMenu(SinglyLinkedList list)
        {
            while (true)
            {
                Console.WriteLine("\n МЕНЮ СПИСКУ ");
                Console.WriteLine("1. Додати елемент (Add)");
                Console.WriteLine("2. Видалити елемент (Remove)");
                Console.WriteLine("3. Вивести список на екран (Print)");
                Console.WriteLine("0. Повернутися до головного меню");
                Console.Write("Оберіть опцію: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Введіть ціле число від -10 до 10: ");
                        string input = Console.ReadLine();
                        bool added = list.Add(input);
                        if (added)
                            Console.WriteLine($"Елемент '{input}' успішно додано до списку.");                        
                        break;
                    case "2":
                        try
                        {
                            string removed = list.Remove();
                            Console.WriteLine($"Успішно видалено елемент: {removed}");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                        break;
                    case "3":
                        list.Print();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Помилка: Невірний вибір.");
                        break;
                }
            }
        }
    }
}