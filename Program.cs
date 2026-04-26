// using System;

// Console.Write("Введите текущую температуру (°C): ");
// int temperature = int.Parse(Console.ReadLine()); 

// if (temperature < 0)
// {
//     Console.WriteLine("Холодно, надень куртку.");
// }
// else
// {
//     Console.WriteLine("Тепло, можно гулять.");
// }


// Console.Write("Введите температуру: ");
// int temp = int.Parse(Console.ReadLine());

// if (temp < -20)
//     Console.WriteLine("Экстремально холодно, останься дома");
// else if (temp <= 0)
//     Console.WriteLine("Холодно");
// else if (temp <= 15)
//     Console.WriteLine("Прохладно");
// else if (temp <= 25)
//     Console.WriteLine("Тепло");
// else
//     Console.WriteLine("Жарко");

// Console.Write("Введите число: ");
// int number = int.Parse(Console.ReadLine());

// // Тернарный оператор для четности
// string result = (number % 2 == 0) ? "четное" : "нечетное";
// Console.WriteLine($"Число {number} — {result}.");

// // Самостоятельная работа: температура через тернарный оператор
// string message = (number < 0) ? "Холодно, надень куртку" : "Тепло, можно гулять";
// Console.WriteLine(message);


// Console.Write("Введите номер дня недели (1-7): ");
// int dayNumber = int.Parse(Console.ReadLine());
// string dayName;

// switch (dayNumber)
// {
//     case 1: dayName = "Понедельник"; break;
//     case 2: dayName = "Вторник"; break;
//     case 3: dayName = "Среда"; break;
//     case 4: dayName = "Четверг"; break;
//     case 5: dayName = "Пятница"; break;
//     case 6: dayName = "Суббота"; break;
//     case 7: dayName = "Воскресенье"; break;
//     default: dayName = "Неизвестный день"; break;
// }
// Console.WriteLine(dayName);


// using System;

// object[] testData = { 42, "Hello, World!", 3.14, true, null, new DateTime(2025, 2, 23) };

// foreach (var data in testData)
// {
//     ProcessInput(data);
// }

// void ProcessInput(object input)
// {
//     if (input is int intValue)
//     {
//         Console.WriteLine($"Получено целое число: {intValue}, квадрат = {intValue * intValue}");
//     }
//     else if (input is string strValue)
//     {
//         // 2. Если string - вывести длину строки и её первый символ
//         Console.WriteLine($"Текст: \"{strValue}\", длина: {strValue.Length}, первый символ: {strValue[0]}");
//     }
//     else if (input is double doubleValue)
//     {
//         // 3. Если double - вывести число с двумя знаками после запятой
//         Console.WriteLine($"Вещественное число: {doubleValue:F2}");
//     }
//     else if (input is bool boolValue)
//     {
//         // 4. Если bool - вывести "Истина" или "Ложь" на русском
//         Console.WriteLine(boolValue ? "Истина" : "Ложь");
//     }
//     else if (input is null)
//     {
//         // 5. Если null - вывести "Получен null"
//         Console.WriteLine("Получен null");
//     }
//     else
//     {
//         // 6. Для остальных типов - вывести имя типа
//         Console.WriteLine($"Неизвестный тип: {input.GetType().Name}");
//     }
// }


// using System;

// object[] testData = { 42, 150, "C# 14", 3.14, false, null, DateTime.Now };

// foreach (var data in testData)
// {
//     // switch как выражение (результат сразу кладется в переменную description)
//     string description = data switch
//     {
//         // 1. Паттерн с условием (when) для чисел > 100
//         int i when i > 100 => $"Большое число {i}",
//         // 2. Обычное целое число
//         int i => $"Число {i}, квадрат = {i * i}",
//         // 3. Строка
//         string s => $"Текст: \"{s}\", длина: {s.Length}",
//         // 4. Вещественное число
//         double d => $"Дробь: {d:F2}",
//         // 5. Булево значение
//         bool b => b ? "Истина" : "Ложь",
//         // 6. Обработка null
//         null => "Пусто (null)",
//         // 7. Все остальное (аналог default)
//         _ => $"Другой тип: {data?.GetType().Name}"
//     };

//     Console.WriteLine(description);
// }


// using System;
// using System.Collections.Generic;

// // 1. Сначала идет исполняемый код
// var people = new List<Person>
// {
//     new Person { Name = "Коля", Age = 10 },
//     new Person { Name = "Артем", Age = 15 },
//     new Person { Name = "Иван", Age = 30 },
//     new Person { Name = "Петрович", Age = 70 }
// };

// foreach (var person in people)
// {
//     string greeting = person switch
//     {
//         { Age: < 12 } => $"Привет, малыш {person.Name}!",
//         { Age: >= 12 and < 18 } => $"Здорово, подросток {person.Name}!",
//         { Age: >= 18 and < 65 } => $"Добрый день, {person.Name}.",
//         { Age: >= 65 } => $"Здравствуйте, уважаемый {person.Name}!",
//         _ => $"Привет, {person.Name}!"
//     };

//     Console.WriteLine(greeting);
// }

// // 2. Описание класса ВСЕГДА в самом конце файла
// public class Person
// {
//     public string Name { get; set; } = ""; // Исправлено (добавлено ="")
//     public int Age { get; set; }
// }


// using System;

// Console.WriteLine("--- Игра: Камень, Ножницы, Бумага ---");
// Console.Write("Ход первого игрока: ");
// string player1 = Console.ReadLine()?.ToLower() ?? "";

// Console.Write("Ход второго игрока: ");
// string player2 = Console.ReadLine()?.ToLower() ?? "";

// // TODO: кортеж (player1, player2) и паттерны для определения победителя
// string result = (player1, player2) switch
// {
//     ("камень", "ножницы") or ("ножницы", "бумага") or ("бумага", "камень") => "Победил Игрок 1!",
//     ("ножницы", "камень") or ("бумага", "ножницы") or ("камень", "бумага") => "Победил Игрок 2!",
//     (var p1, var p2) when p1 == p2 => "Ничья!",
//     _ => "Ошибка: введено неверное слово (используйте: камень, ножницы или бумага)"
// };

// Console.WriteLine(result);


// using System;
// using System.Collections.Generic;

// // Список фигур для расчета
// var shapes = new List<object>
// {
//     new Circle { Radius = 5 },
//     new Rectangle { Width = 10, Height = 5 },
//     new Triangle { Base = 4, Height = 3 },
//     null!
// };

// foreach (var shape in shapes)
// {
//     // TODO: Используйте switch expression для расчета площади
//     double area = shape switch
//     {
//         Circle c => Math.PI * c.Radius * c.Radius,
//         Rectangle r => r.Width * r.Height,
//         Triangle t => 0.5 * t.Base * t.Height,
//         null => 0,
//         _ => throw new ArgumentException("Неизвестная фигура")
//     };

//     string shapeName = shape?.GetType().Name ?? "Пустая фигура";
//     Console.WriteLine($"Фигура: {shapeName,-12} | Площадь: {area:F2}");
// }

// // Описание классов фигур (в конце файла)
// public class Circle { public double Radius { get; set; } }
// public class Rectangle { public double Width { get; set; } public double Height { get; set; } }
// public class Triangle { public double Base { get; set; } public double Height { get; set; } }


// using System;

// Console.WriteLine("--- Задание 1: Четные числа ---");
// for (int i = 0; i <= 20; i++)
// {
//     if (i % 2 == 0) Console.Write(i + " ");
// }
// Console.WriteLine("\n");

// Console.WriteLine("--- Задание 2: Обратный отсчет ---");
// for (int i = 10; i >= 1; i--)
// {
//     Console.Write(i + " ");
// }
// Console.WriteLine("Пуск!");


// Console.WriteLine("\n--- Задание 3: Факториал ---");
// Console.Write("Введите число: ");
// int n = int.Parse(Console.ReadLine() ?? "0");
// long factorial = 1;
// int counter = 1;

// while (counter <= n)
// {
//     factorial *= counter;
//     counter++;
// }
// Console.WriteLine($"Факториал числа {n} равен {factorial}");


// Console.WriteLine("\n--- Задание 4: Меню ---");
// int choice;
// do
// {
//     Console.WriteLine("1. Сказать Привет");
//     Console.WriteLine("2. Сказать Пока");
//     Console.WriteLine("3. Выйти");
//     Console.Write("Ваш выбор: ");
//     choice = int.Parse(Console.ReadLine() ?? "0");

//     if (choice == 1) Console.WriteLine(">>> Привет!");
//     else if (choice == 2) Console.WriteLine(">>> Пока!");
// } while (choice != 3);

// Console.WriteLine("Программа завершена.");


// using System;

// Console.WriteLine("--- Задание 5 и 6: Массивы и фрукты ---");
// string[] fruits = { "Яблоко", "Банан", "Апельсин", "Мандарин", "Груша" };

// string longestFruit = "";

// Console.WriteLine("Список фруктов:");
// foreach (string fruit in fruits)
// {
//     Console.WriteLine("- " + fruit);
    
//     // Поиск самого длинного названия
//     if (fruit.Length > longestFruit.Length)
//     {
//         longestFruit = fruit;
//     }
// }

// Console.WriteLine($"\nСамое длинное название: {longestFruit}");


// Console.WriteLine("\n--- Задание 7: Min и Max ---");
// int[] numbers = { 15, 3, 9, 24, 1, 18, 32, 7 };

// int min = numbers[0];
// int max = numbers[0];

// foreach (int num in numbers)
// {
//     if (num < min) min = num;
//     if (num > max) max = num;
// }

// Console.WriteLine($"Массив: {string.Join(", ", numbers)}");
// Console.WriteLine($"Минимум: {min}");
// Console.WriteLine($"Максимум: {max}");


// Console.WriteLine("\n--- Задание 8: Матрица 3x3 ---");
// int[,] matrix = {
//     { 1, 2, 3 },
//     { 4, 5, 6 },
//     { 7, 8, 9 }
// };

// for (int i = 0; i < matrix.GetLength(0); i++) // Строки
// {
//     for (int j = 0; j < matrix.GetLength(1); j++) // Столбцы
//     {
//         Console.Write(matrix[i, j] + "\t"); // \t - это ровный отступ (табуляция)
//     }
//     Console.WriteLine(); // Переход на новую строку
// }


// using System;

// Console.WriteLine("--- Задание 9: Зубчатый массив ---");
// // Массив массивов: у каждого пользователя разное количество друзей
// string[][] friends = new string[3][];
// friends[0] = new string[] { "Иван", "Мария" };
// friends[1] = new string[] { "Алексей", "Дмитрий", "Елена" };
// friends[2] = new string[] { "Ольга" };

// for (int i = 0; i < friends.Length; i++)
// {
//     Console.Write($"Пользователь {i + 1}: ");
//     foreach (string name in friends[i])
//     {
//         Console.Write(name + " ");
//     }
//     Console.WriteLine();
// }


// Console.WriteLine("\n--- Задание 10: Поле Сапера ---");
// int[,] minefield = new int[5, 5];
// Random rnd = new Random();

// // Расставляем 5 мин в случайных местах
// for (int i = 0; i < 5; i++)
// {
//     int row = rnd.Next(0, 5);
//     int col = rnd.Next(0, 5);
//     minefield[row, col] = -1; // -1 означает мину
// }

// // Отрисовка поля
// for (int i = 0; i < 5; i++)
// {
//     for (int j = 0; j < 5; j++)
//     {
//         if (minefield[i, j] == -1)
//             Console.Write("[*] "); // Мина
//         else
//             Console.Write("[.] "); // Пусто
//     }
//     Console.WriteLine();
// }


Console.WriteLine("\n--- Задание 11: Анализ текста ---");
string text = "C# — это мощный и гибкий язык программирования.";

string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
Console.WriteLine($"Предложение: {text}");
Console.WriteLine($"Количество слов: {words.Length}");
Console.WriteLine($"Верхний регистр: {text.ToUpper()}");
