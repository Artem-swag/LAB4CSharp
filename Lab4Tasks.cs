using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using pract;

namespace Lab_04_1_5
{
    public static class Lab4Tasks
    {
        private static readonly Checker s_checker = new Checker();

        
        public static void Task1()
        {
            Console.WriteLine("\n Задание 1 (List) - удалить все элементы E ");

            List<char> list = new List<char>();
            string input = s_checker.ReadString(
                "Введите элементы списка через пробел (например: a b c a d): ");

            if (input.Length == 0)
            {
                Console.WriteLine("Ошибка: список пуст.");
                return;
            }

            string[] parts = input.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string p in parts)
            {
                if (p.Length > 0) list.Add(p[0]);
            }

            Console.WriteLine("Текущий список: " + string.Join(", ", list));

            char e = s_checker.ReadChar("Введите символ E, который нужно удалить: ");

            for (int i = list.Count - 1; i >= 0; i--)
            {
                if (list[i] == e) list.RemoveAt(i);
            }

            Console.WriteLine("Список после удаления: " + string.Join(", ", list));
        }

        
        public static void Task2()
        {
            Console.WriteLine("\n Задание 2 (LinkedList) - развернуть между E ");

            LinkedList<char> linked = new LinkedList<char>();
            string input = s_checker.ReadString(
                "Введите элементы списка через пробел (например: a x b c x d): ");

            if (input.Length == 0)
            {
                Console.WriteLine("Ошибка: список пуст.");
                return;
            }

            string[] parts = input.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string p in parts)
            {
                if (p.Length > 0) linked.AddLast(p[0]);
            }

            Console.WriteLine("Текущий список: " + string.Join(", ", linked));

            char e = s_checker.ReadChar("Введите символ E (границы разворота): ");

            LinkedListNode<char>? first = null;
            LinkedListNode<char>? last = null;
            LinkedListNode<char>? current = linked.First;

            while (current != null)
            {
                if (current.Value == e)
                {
                    if (first == null) first = current;
                    last = current;
                }
                current = current.Next;
            }

            if (first == null || last == null || ReferenceEquals(first, last))
            {
                Console.WriteLine("Элемент E входит менее двух раз — разворот не выполняется.");
                Console.WriteLine("Список не изменён: " + string.Join(", ", linked));
                return;
            }

            List<char> between = new List<char>();
            current = first.Next;
            while (current != null && current != last)
            {
                between.Add(current.Value);
                current = current.Next;
            }

            current = first.Next;
            for (int i = between.Count - 1; i >= 0; i--)
            {
                if (current == null) break;   
                current.Value = between[i];
                current = current.Next;
            }

            Console.WriteLine("Список после разворота: " + string.Join(", ", linked));
        }

        
        public static void Task3()
        {
            Console.WriteLine("\n Задание 3 (HashSet) - фильмы зрителей ");

            HashSet<string> allFilms = new HashSet<string>
            { "Матрица", "Начало", "Интерстеллар", "Титаник", "Аватар" };

            Console.WriteLine("Доступные фильмы: " + string.Join(", ", allFilms));

            int n = s_checker.ReadInt("Введите количество зрителей: ", 1, 100);
            List<HashSet<string>> viewers = new List<HashSet<string>>();

            for (int i = 0; i < n; i++)
            {
                HashSet<string> userFilms = new HashSet<string>();
                Console.WriteLine($"\nЗритель {i + 1}. Введите название фильма (Enter на пустой строке — конец).");

                while (true)
                {
                    string input = s_checker.ReadString("Фильм: ");
                    if (input.Length == 0) break;

                    string? foundFilm = null;
                    foreach (string film in allFilms)
                    {
                        if (string.Equals(film, input, StringComparison.OrdinalIgnoreCase))
                        {
                            foundFilm = film;
                            break;
                        }
                    }

                    if (foundFilm != null)
                    {
                        userFilms.Add(foundFilm);
                        Console.WriteLine($"  -> Добавлен: {foundFilm}");
                    }
                    else
                    {
                        Console.WriteLine("  -> Ошибка: такого фильма нет в перечне.");
                    }
                }
                viewers.Add(userFilms);
            }

            HashSet<string> all = new HashSet<string>(allFilms);
            HashSet<string> some = new HashSet<string>();

            foreach (HashSet<string> v in viewers)
            {
                all.IntersectWith(v);
                some.UnionWith(v);
            }

            HashSet<string> none = new HashSet<string>(allFilms);
            none.ExceptWith(some);

            Console.WriteLine("\n РЕЗУЛЬТАТЫ ");
            Console.Write("Смотрели ВСЕ зрители: ");
            Console.WriteLine(all.Count > 0 ? string.Join(", ", all) : "нет таких фильмов");

            Console.Write("Смотрел ХОТЯ БЫ ОДИН зритель: ");
            Console.WriteLine(some.Count > 0 ? string.Join(", ", some) : "нет таких фильмов");

            Console.Write("Не смотрел НИКТО: ");
            Console.WriteLine(none.Count > 0 ? string.Join(", ", none) : "нет таких фильмов");
        }

        
        public static void FillTextFile(string path)
        {
            Console.WriteLine("\nВведите текст для записи в файл (пустая строка — конец):");
            StringBuilder sb = new StringBuilder();
            while (true)
            {
                string line = s_checker.ReadString("");
                if (line.Length == 0) break;
                sb.AppendLine(line);
            }
            File.WriteAllText(path, sb.ToString());
            Console.WriteLine($"Файл {path} заполнен.");
        }

        public static void Task4(string path)
        {
            Console.WriteLine("\n Задание 4 (HashSet) - звонкие согласные ");

            if (!File.Exists(path))
            {
                Console.WriteLine($"Файл {path} не найден. Сначала заполните файл (пункт 6 меню).");
                return;
            }

            string text = File.ReadAllText(path);
            if (text.Length == 0)
            {
                Console.WriteLine("Файл пуст.");
                return;
            }

            HashSet<char> sonorant = new HashSet<char> { 'б', 'в', 'г', 'д', 'ж', 'з', 'л', 'м', 'н', 'р' };

            HashSet<char> seenOnce = new HashSet<char>();          
            HashSet<char> seenTwiceOrMore = new HashSet<char>();   

            List<string> words = new List<string>();
            StringBuilder sb = new StringBuilder();
            foreach (char c in text)
            {
                if (char.IsLetter(c)) sb.Append(char.ToLower(c));
                else if (sb.Length > 0) { words.Add(sb.ToString()); sb.Clear(); }
            }
            if (sb.Length > 0) words.Add(sb.ToString());

            foreach (string word in words)
            {
                HashSet<char> currentWordLetters = new HashSet<char>();
                foreach (char c in word)
                {
                    if (sonorant.Contains(c)) currentWordLetters.Add(c);
                }

                foreach (char c in currentWordLetters)
                {
                    if (seenOnce.Contains(c))
                    {
                        seenOnce.Remove(c);
                        seenTwiceOrMore.Add(c);
                    }
                    else if (!seenTwiceOrMore.Contains(c))
                    {
                        seenOnce.Add(c);
                    }
                }
            }

            List<char> result = new List<char>(seenTwiceOrMore);
            result.Sort();

            Console.WriteLine("Звонкие согласные, входящие более чем в одно слово:");
            if (result.Count == 0) Console.WriteLine("нет таких букв");
            else
            {
                foreach (char c in result) Console.Write(c + " ");
                Console.WriteLine();
            }
        }

        
        public static void FillEmployeesFile(string path)
        {
            Console.WriteLine("\n Заполнение файла сотрудников ");

            int n = s_checker.ReadInt("Введите количество сотрудников N: ", 1, 10000);

            using (StreamWriter sw = new StreamWriter(path, false))
            {
                sw.WriteLine(n);
                for (int i = 0; i < n; i++)
                {
                    while (true)
                    {
                        Console.WriteLine($"Сотрудник {i + 1}. Формат: Фамилия И.О. XXX-XX-XX");
                        string line = s_checker.ReadString("> ");

                        if (IsValidEmployeeLine(line))
                        {
                            sw.WriteLine(line);
                            break;
                        }

                        Console.WriteLine("Ошибка формата. Повторите ввод.");
                    }
                }
            }
            Console.WriteLine($"Файл {path} заполнен ({n} записей).");
        }

        private static bool IsValidEmployeeLine(string? line)
        {
            if (string.IsNullOrWhiteSpace(line)) return false;

            string[] parts = line.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 3) return false;

            if (parts[0].Length == 0 || parts[0].Length > 20) return false;

            string ini = parts[1];
            if (ini.Length != 4) return false;
            if (!char.IsLetter(ini[0]) || ini[1] != '.' ||
                !char.IsLetter(ini[2]) || ini[3] != '.') return false;

            string phone = parts[2];
            if (phone.Length != 9) return false;
            if (phone[3] != '-' || phone[6] != '-') return false;
            for (int i = 0; i < phone.Length; i++)
            {
                if (i == 3 || i == 6) continue;
                if (!char.IsDigit(phone[i])) return false;
            }
            return true;
        }

        public static void Task5(string path)
        {
            Console.WriteLine("\n Задание 5 (SortedList) - среднее число сотрудников ");

            if (!File.Exists(path))
            {
                Console.WriteLine($"Файл {path} не найден. Сначала заполните файл (пункт 7 меню).");
                return;
            }

            string[] lines = File.ReadAllLines(path);
            if (lines.Length == 0)
            {
                Console.WriteLine("Файл пуст.");
                return;
            }

            int n;
            if (!int.TryParse(lines[0].Trim(), out n) || n <= 0 || lines.Length - 1 < n)
            {
                Console.WriteLine("Некорректное содержимое файла: неверное N.");
                return;
            }

            SortedList<string, int> departments = new SortedList<string, int>();

            for (int i = 1; i <= n; i++)
            {
                string line = lines[i];
                if (!IsValidEmployeeLine(line))
                {
                    Console.WriteLine($"Ошибка в строке {i + 1}: неверный формат.");
                    return;
                }

                string[] parts = line.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                string digits = parts[2].Replace("-", "");   
                string key = digits.Substring(0, 5);         

                if (departments.ContainsKey(key))
                    departments[key]++;
                else
                    departments[key] = 1;
            }

            double average = (double)n / departments.Count;

            Console.WriteLine($"Всего сотрудников: {n}");
            Console.WriteLine($"Количество подразделений: {departments.Count}");
            Console.WriteLine($"Среднее количество сотрудников в подразделении: {average:F2}");

            Console.WriteLine("\nРазбивка по подразделениям:");
            foreach (KeyValuePair<string, int> kvp in departments)
            {
                Console.WriteLine($"  {kvp.Key}: {kvp.Value} сотрудник(ов)");
            }
        }
    }
}