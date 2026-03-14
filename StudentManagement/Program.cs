using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace StudentManagement
{
    class Program
    {
        static List<Model> students = new List<Model>();

        static void Main()
        {
            while (true)
            {
                Console.WriteLine("\nМеню управления студентами");
                Console.WriteLine("1. Считать\n2. Записать\n3. Вывести\n4. Сортировать\n5. Поиск");
                Console.WriteLine("6. Добавить\n7. Удалить\n8. Изменить\n0. Выход");
                Console.Write("Выбор: ");

                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1": Load(); break;
                    case "2": Save(); break;
                    case "3": Display(students); break;
                    case "4": Sort(); break;
                    case "5": Search(); break;
                    case "6": Add(); break;
                    case "7": Delete(); break;
                    case "8": Edit(); break;
                    case "0": return;
                    default: Console.WriteLine("Неверный ввод"); break;
                }
            }
        }

        #region Вспомогательные методы ввода
        static int ReadInt(string message, int min = int.MinValue, int max = int.MaxValue)
        {
            while (true)
            {
                Console.Write(message);
                if (int.TryParse(Console.ReadLine(), out int result) && result >= min && result <= max)
                    return result;
                Console.WriteLine($"Ошибка: введите целое число от {min} до {max}");
            }
        }

        static double ReadDouble(string message, double min = 0, double max = 5.0)
        {
            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine().Replace(',', '.');
                if (double.TryParse(input, out double result)
                    && result >= min && result <= max)
                    return result;
                Console.WriteLine($"Ошибка: введите число от {min} до {max} (используйте точку или запятую)");
            }
        }
        #endregion

        static void Display(List<Model> list)
        {
            if (list == null || list.Count == 0)
            {
                Console.WriteLine("Список пуст");
            }
            else
            {
                foreach (Model student in list)
                {
                    Console.WriteLine(student);
                }
            }
        }

        static void Load()
        {
            Console.Write("Введите имя файла (name.json/.xml/.csv/.yaml): ");
            string path = Console.ReadLine();

            // Проверка расширения
            string ext = Path.GetExtension(path).ToLower();
            if (ext != ".json" && ext != ".xml" && ext != ".csv" && ext != ".yaml" && ext != ".yml")
            {
                Console.WriteLine("Неподдерживаемый формат файла");
                return;
            }

            var result = FileService.LoadFromFile<Model>(path);
            if (result != null)
            {
                students = result;
                Console.WriteLine("Данные успешно загружены!");
            }
            // Если result == null, FileService уже вывел сообщение (например, "Файл не найден")
        }

        static void Save()
        {
            Console.Write("Введите имя файла для сохранения (name.json/.xml/.csv/.yaml): ");
            string path = Console.ReadLine();

            string ext = Path.GetExtension(path).ToLower();
            if (ext != ".json" && ext != ".xml" && ext != ".csv" && ext != ".yaml" && ext != ".yml")
            {
                Console.WriteLine("Неподдерживаемый формат файла. Сохранение отменено");
                return;
            }

            if (FileService.SaveToFile(students, path))
                Console.WriteLine("Файл успешно сохранен!");
        }

        static void Sort()
        {
            Console.WriteLine("Сортировать по:\n1. ID\n2. Имени\n3. Возрасту\n4. Среднему баллу");
            string c = Console.ReadLine();

            if (c != "1" && c != "2" && c != "3" && c != "4")
            {
                Console.WriteLine("Неверный выбор. Сортировка отменена");
                return;
            }

            for (int i = 0; i < students.Count; i++)
            {
                for (int j = i + 1; j < students.Count; j++)
                {
                    bool needSwap = false;
                    switch (c)
                    {
                        case "1": needSwap = students[i].Id > students[j].Id; break;
                        case "2": needSwap = string.Compare(students[i].Name, students[j].Name) > 0; break;
                        case "3": needSwap = students[i].Age > students[j].Age; break;
                        case "4": needSwap = students[i].AverageScore < students[j].AverageScore; break;
                    }

                    if (needSwap)
                    {
                        var temp = students[i];
                        students[i] = students[j];
                        students[j] = temp;
                    }
                }
            }
            Console.WriteLine("Сортировка завершена");
        }

        static void Search()
        {
            Console.Write("Поиск по строке (имени, специальности) или ID: ");
            string query = Console.ReadLine().Trim().ToLower(); ;

            // Проверяем, является ли запрос числом (ID)
            if (int.TryParse(query, out int id))
            {
                Model found = null;
                foreach (Model student in students)
                {
                    if (student.Id == id)
                    {
                        found = student;
                        break;
                    }
                }
                if (found != null)
                    Console.WriteLine(found);
                else
                    Console.WriteLine("Студент с таким ID не найден");
            }
            else
            {
                List<Model> results = new List<Model>();
                foreach (Model student in students)
                {
                    if (student.Name.ToLower().Contains(query) || student.Specialization.ToLower().Contains(query))
                    {
                        results.Add(student);
                    }
                }
                Display(results);
            }
        }

        static void Add()
        {
            int id;
            while (true)
            {
                id = ReadInt("Введите уникальный ID: ", 1);
                bool exists = false;
                foreach (Model student in students)
                {
                    if (student.Id == id)
                    {
                        exists = true;
                        break;
                    }
                }
                if (!exists) break;
                Console.WriteLine("Ошибка: студент с таким ID уже существует!");
            }

            Console.Write("Имя: ");
            string name = Console.ReadLine() ?? "Без имени";
            int age = ReadInt("Возраст: ", 16, 100);
            Console.Write("Специальность: ");
            string specialization = Console.ReadLine() ?? "Общая";
            double avgScore = ReadDouble("Средний балл (0-5): ", 0, 5);

            students.Add(new Model
            {
                Id = id,
                Name = name,
                Age = age,
                Specialization = specialization,
                AverageScore = avgScore
            });
            Console.WriteLine("Студент добавлен");
        }

        static void Delete()
        {
            int id = ReadInt("ID для удаления: ");
            int removedCount = 0;
            for (int i = students.Count - 1; i >= 0; i--)
            {
                if (students[i].Id == id)
                {
                    students.RemoveAt(i);
                    removedCount++;
                }
            }
            Console.WriteLine(removedCount > 0 ? "Удалено" : "ID не найден");
        }

        static void Edit()
        {
            int id = ReadInt("Введите ID для изменения: ");
            Model foundStudent = null;
            foreach (Model student in students)
            {
                if (student.Id == id)
                {
                    foundStudent = student;
                    break;
                }
            }
            if (foundStudent == null)
            {
                Console.WriteLine("Студент не найден");
                return;
            }

            Console.WriteLine("Введите новые данные (Enter, чтобы оставить без изменений):");

            Console.Write($"Имя ({foundStudent.Name}): ");
            string name = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(name)) foundStudent.Name = name;

            Console.Write($"Возраст ({foundStudent.Age}): ");
            string ageInput = Console.ReadLine();
            if (int.TryParse(ageInput, out int age)) foundStudent.Age = age;

            Console.Write($"Специальность ({foundStudent.Specialization}): ");
            string spec = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(spec)) foundStudent.Specialization = spec;

            Console.Write($"Балл ({foundStudent.AverageScore}): ");
            string scoreInput = Console.ReadLine()?.Replace(',', '.');
            if (double.TryParse(scoreInput, out double score)
                && score >= 0 && score <= 5) foundStudent.AverageScore = score;

            Console.WriteLine("Данные обновлены");
        }
    }
}
