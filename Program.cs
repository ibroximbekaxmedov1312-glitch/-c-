using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // 1. 
        int[] numbers = { 1, 4, 7, 8, 10, 13, 16, 19, 20, 23 };

        // а) 
        Console.WriteLine("1.a) Четные элементы:");

        foreach (int num in numbers)
        {
            if (num % 2 == 0)
                Console.WriteLine(num);
        }

        // б) 
        Console.WriteLine("1.б) Значения нечетных индексов:");

        for (int i = 0; i < numbers.Length; i++)
        {
            if (i % 2 != 0)
                Console.WriteLine(numbers[i]);
        }


        // 2. 
        int[] nums = { 4, 8, 3, 12, 5, 16, 7, 20, 9, 24 };

        int product = 1;

        foreach (int num in nums)
        {
            if (num % 4 == 0)
                product *= num;
        }

        Console.WriteLine("\n2. Произведение чисел, кратных 4: " + product);


        // 3.
        Dictionary<string, string> countries = new Dictionary<string, string>()
        {
            {"Uzbekistan", "Tashkent"},
            {"France", "Paris"},
            {"Germany", "Berlin"},
            {"Italy", "Rome"},
            {"Spain", "Malaga"},
            {"Japan", "Tokyo"},
            {"Canada", "Ottawa"},
            {"Australia", "Canberra"},
            {"Brazil", "Brasilia"},
            {"Egypt", "Cairo"}
        };

        bool found = false;

        foreach (var item in countries)
        {
            string city = item.Value;

            if (city.StartsWith("A", StringComparison.OrdinalIgnoreCase) &&
                city.EndsWith("A", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("\n3. Найден город: " + city);
                found = true;
            }
        }

        if (!found)
            Console.WriteLine("\n3. Город отсутствует");


        // 4.
        Dictionary<string, int> films = new Dictionary<string, int>()
        {
            {"Avatar", 9},
            {"Titanic", 8},
            {"Joker", 5},
            {"Inception", 9},
            {"Cars", 6},
            {"Shrek", 7},
            {"Venom", 4},
            {"Interstellar", 10},
            {"Frozen", 5},
            {"Up", 8}
        };

        List<string> remove = new List<string>();

        foreach (var film in films)
        {
            if (film.Value >= 4 && film.Value <= 6)
                remove.Add(film.Key);
        }

        foreach (string film in remove)
        {
            films.Remove(film);
        }

        Console.WriteLine("\n4. Оставшиеся фильмы:");

        foreach (var film in films)
        {
            Console.WriteLine(film.Key + " - " + film.Value);
        }
    }
}
// 1.В списке из 10 чисел: а)вывести четные элементы;б) вывести значения нечетных индексов.
// 2.В списке из 10 элементов, найти произведение чисел кратных 4.
// 3.Создать словарь Страна-Столица(10 элементов), если в словаре есть город начинающийся и заканчивающийся на букву «A», вывести соответствующее сообщение на экран, иначе вывести сообщение «Город отсутствует».
// 4.Создать словарь Фильм-Рейтинг(10 элементов), удалить из списка элементы, где рейтинг находится в диапазоне от 4 до 6.