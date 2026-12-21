class Program
{
    // 1) Один символ латиницей по таблице Alphabet (файл Alphabet.cs):
    //    - строчная буква из Alphabet.Cyrillic → строка Alphabet.Latin с тем же индексом: 'ж' → "zh";
    //    - заглавная буква → то же, но первая латинская буква заглавная: 'Ж' → "Zh", 'Щ' → "Shch";
    //      если латинская запись пустая ('Ъ', 'Ь') → "";
    //    - символа нет в таблице (пробел, дефис, цифра, латинская буква) → сам символ строкой: '-' → "-".
static string LatinLetter(char c)
    {
        char lower = char.ToLower(c);
        for (int i = 0; i < Alphabet.Cyrillic.Length; i++)
        {
            if (Alphabet.Cyrillic[i] == lower)
            {
                string lat = Alphabet.Latin[i];
                if (lat.Length == 0)
                    return "";

                if (char.IsUpper(c))
                    return char.ToUpper(lat[0]) + lat.Substring(1);

                return lat;
            }
        }

        return c.ToString();
    }

    static string ToLatin(string text)
    {
        if (string.IsNullOrEmpty(text))
            return "";

        var sb = new System.Text.StringBuilder();
        foreach (char c in text)
        {
            sb.Append(LatinLetter(c));
        }

        return sb.ToString();
    }

    static bool SameInLatin(string fullName1, string fullName2)
    {
        string[] words1 = fullName1.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        string[] words2 = fullName2.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (words1.Length == 0 || words2.Length == 0)
            return false;

        string surname1 = words1[0];
        string surname2 = words2[0];

        return surname1 != surname2 && ToLatin(surname1) == ToLatin(surname2);
    }

    static void PrintSameInLatin(string[] names)
    {
        for (int i = 0; i < names.Length; i++)
        {
            for (int j = i + 1; j < names.Length; j++)
            {
                if (SameInLatin(names[i], names[j]))
                {
                    string surname = names[i].Split(' ', StringSplitOptions.RemoveEmptyEntries)[0];
                    Console.WriteLine($"{names[i]} и {names[j]}: {ToLatin(surname)}");
                }
            }
        }
    }

    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // Запуск со своим ФИО: dotnet run -- "Фамилия Имя Отчество"
        if (args.Length > 0)
        {
            string mine = string.Join(" ", args);
            Console.WriteLine($"{mine} → {ToLatin(mine)}");
            return;
        }

        Check("LatinLetter('ж')", LatinLetter('ж'), "zh");
        Check("LatinLetter('Ж')", LatinLetter('Ж'), "Zh");
        Check("LatinLetter('Щ')", LatinLetter('Щ'), "Shch");
        Check("LatinLetter('ә')", LatinLetter('ә'), "a");
        Check("LatinLetter('Ү')", LatinLetter('Ү'), "U");
        Check("LatinLetter('ь')", LatinLetter('ь'), "");
        Check("LatinLetter('Ъ')", LatinLetter('Ъ'), "");
        Check("LatinLetter('-')", LatinLetter('-'), "-");
        Check("LatinLetter(' ')", LatinLetter(' '), " ");
        Check("LatinLetter('Q')", LatinLetter('Q'), "Q");

        Check("ToLatin(\"Ахметова Айгерим Болатқызы\")", ToLatin("Ахметова Айгерим Болатқызы"), "Akhmetova Aigerim Bolatkyzy");
        Check("ToLatin(\"Щербаков Фёдор Павлович\")", ToLatin("Щербаков Фёдор Павлович"), "Shcherbakov Fyodor Pavlovich");
        Check("ToLatin(\"Шевченко Юлия Андреевна\")", ToLatin("Шевченко Юлия Андреевна"), "Shevchenko Yuliya Andreevna");
        Check("ToLatin(\"Тоқтарова Гүлназ Ғаниқызы\")", ToLatin("Тоқтарова Гүлназ Ғаниқызы"), "Toktarova Gulnaz Ganikyzy");
        Check("ToLatin(\"Хасанов Ильяс\")", ToLatin("Хасанов Ильяс"), "Khasanov Ilyas");
        Check("ToLatin(\"Петрова-Сидорова\")", ToLatin("Петрова-Сидорова"), "Petrova-Sidorova");
        Check("ToLatin(\"\")", ToLatin(""), "");

        Check("SameInLatin(Әлиев Мұрат, Алиев Мирас)", SameInLatin("Әлиев Мұрат Серікұлы", "Алиев Мирас Ринатович"), true);
        Check("SameInLatin(Жұмабекова Әсел, Жумабекова Динара)", SameInLatin("Жұмабекова Әсел", "Жумабекова Динара Ивановна"), true);
        Check("SameInLatin(Ким Анна, Ким Алексей)", SameInLatin("Ким Анна Сергеевна", "Ким Алексей Викторович"), false);
        Check("SameInLatin(Ахметова Айгерим, Шевченко Юлия)", SameInLatin("Ахметова Айгерим Болатқызы", "Шевченко Юлия Андреевна"), false);
        Check("SameInLatin(Ли Ян, Лиева Ян)", SameInLatin("Ли Ян", "Лиева Ян"), false);

        Console.WriteLine();
        Console.WriteLine($"Группа {OurGroup.Name} латиницей:");
        for (int i = 0; i < OurGroup.Names.Length; i++)
            Console.WriteLine($"{i + 1}. {OurGroup.Names[i]} → {ToLatin(OurGroup.Names[i])}");

        Console.WriteLine();
        Console.WriteLine("Фамилии, одинаковые латиницей:");
        PrintSameInLatin(OurGroup.Names);
    }

    static void Check(string what, string result, string expected)
    {
        string status = result == expected ? "OK" : "ОШИБКА";
        Console.WriteLine($"{what}: получено \"{result}\", ожидалось \"{expected}\" - {status}");
    }

    static void Check(string what, bool result, bool expected)
    {
        string status = result == expected ? "OK" : "ОШИБКА";
        Console.WriteLine($"{what}: получено {(result ? "true" : "false")}, ожидалось {(expected ? "true" : "false")} - {status}");
    }
}
