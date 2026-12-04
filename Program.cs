using System;

namespace Lab_04_1_5
{
    internal class Program
    {
        private const string TextFile = "text.txt";
        private const string EmployeesFile = "employees.txt";

        static void Main()
        {
            bool exit = false;
            while (!exit)
            {
                Console.Clear();
                Console.WriteLine("   ЛАБОРАТОРНАЯ РАБОТА №4 (Задания 1-5)");
                Console.WriteLine("   Вариант 5");
                Console.WriteLine("1. Задание 1 (List) - удалить все элементы E");
                Console.WriteLine("2. Задание 2 (LinkedList) - развернуть между E");
                Console.WriteLine("3. Задание 3 (HashSet) - фильмы зрителей");
                Console.WriteLine("4. Задание 4 (HashSet) - звонкие согласные (из файла)");
                Console.WriteLine("5. Задание 5 (Dictionary) - телефоны сотрудников (из файла)");
                Console.WriteLine("6. Заполнить файл для задания 4 (text.txt)");
                Console.WriteLine("7. Заполнить файл для задания 5 (employees.txt)");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите пункт меню: ");

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Lab4Tasks.Task1();
                        break;
                    case "2":
                        Lab4Tasks.Task2();
                        break;
                    case "3":
                        Lab4Tasks.Task3();
                        break;
                    case "4":
                        Lab4Tasks.Task4(TextFile);
                        break;
                    case "5":
                        Lab4Tasks.Task5(EmployeesFile);
                        break;
                    case "6":
                        Lab4Tasks.FillTextFile(TextFile);
                        break;
                    case "7":
                        Lab4Tasks.FillEmployeesFile(EmployeesFile);
                        break;
                    case "0":
                        exit = true;
                        Console.WriteLine("Выход из программы...");
                        break;
                    default:
                        Console.WriteLine("Неверный выбор.");
                        break;
                }

                if (!exit)
                {
                    Console.WriteLine("\nНажмите любую клавишу для возврата в меню...");
                    Console.ReadKey();
                }
            }
        }
    }
}