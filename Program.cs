using System;

class Program
{
    static void Main()
    {
        // Задание 1
        Console.WriteLine("Введите число:");
        int num1 = int.Parse(Console.ReadLine());
        if (num1 % 2 == 0)
            Console.WriteLine("число " + num1 + " чётное");
        else
            Console.WriteLine("число " + num1 + " нечётное");
        Console.WriteLine();

        // Задание 2
        Console.WriteLine("Введите пароль:");
        string password1 = Console.ReadLine();
        Console.WriteLine("Подтвердите пароль:");
        string password2 = Console.ReadLine();

        if (password1 == password2)
            Console.WriteLine("Пароль принят");
        else
            Console.WriteLine("Пароль не принят");
        Console.WriteLine();

        // Задание 3
        Console.WriteLine("Введите четырёхзначное число:");
        int number = int.Parse(Console.ReadLine());

        int first = number / 1000;
        int second = (number / 100) % 10;
        int third = (number / 10) % 10;
        int fourth = number % 10;

        if (first + fourth == second - third)
            Console.WriteLine("ДА");
        else
            Console.WriteLine("НЕТ");
        Console.WriteLine();

        // Задание 4
        Console.WriteLine("Введите ваш возраст:");
        int age = int.Parse(Console.ReadLine());

        if (age >= 18)
            Console.WriteLine("Доступ разрешен");
        else
            Console.WriteLine("Доступ запрещен");
        Console.WriteLine();

        // Задание 5
        Console.WriteLine("Введите первое число:");
        int a = int.Parse(Console.ReadLine());
        Console.WriteLine("Введите второе число:");
        int b = int.Parse(Console.ReadLine());

        if (a < b)
            Console.WriteLine("Наименьшее: " + a);
        else
            Console.WriteLine("Наименьшее: " + b);
        Console.WriteLine();

        // Задание 6
        Console.WriteLine("Введите первое число:");
        double x = double.Parse(Console.ReadLine());
        Console.WriteLine("Введите второе число:");
        double y = double.Parse(Console.ReadLine());
        Console.WriteLine("Введите операцию (+, -, *, /):");
        string op = Console.ReadLine();

        if (op == "+")
            Console.WriteLine(x + " + " + y + " = " + (x + y));
        else if (op == "-")
            Console.WriteLine(x + " - " + y + " = " + (x - y));
        else if (op == "*")
            Console.WriteLine(x + " * " + y + " = " + (x * y));
        else if (op == "/")
            Console.WriteLine(x + " / " + y + " = " + (x / y));
        else
            Console.WriteLine("Неизвестная операция");
        Console.WriteLine();

        // Задание 7
        Console.WriteLine("Введите номер дня недели (1-7):");
        int day = int.Parse(Console.ReadLine());

        switch (day)
        {
            case 1: Console.WriteLine("Понедельник"); break;
            case 2: Console.WriteLine("Вторник"); break;
            case 3: Console.WriteLine("Среда"); break;
            case 4: Console.WriteLine("Четверг"); break;
            case 5: Console.WriteLine("Пятница"); break;
            case 6: Console.WriteLine("Суббота"); break;
            case 7: Console.WriteLine("Воскресенье"); break;
            default: Console.WriteLine("Нет такого дня"); break;
        }
        Console.WriteLine();

        // Задание 8
        Console.WriteLine("Введите первое число:");
        double numA = double.Parse(Console.ReadLine());
        Console.WriteLine("Введите второе число:");
        double numB = double.Parse(Console.ReadLine());
        Console.WriteLine("Введите операцию (+, -, *, /):");
        string operation = Console.ReadLine();

        switch (operation)
        {
            case "+": Console.WriteLine(numA + " + " + numB + " = " + (numA + numB)); break;
            case "-": Console.WriteLine(numA + " - " + numB + " = " + (numA - numB)); break;
            case "*": Console.WriteLine(numA + " * " + numB + " = " + (numA * numB)); break;
            case "/": Console.WriteLine(numA + " / " + numB + " = " + (numA / numB)); break;
            default: Console.WriteLine("Неизвестная операция"); break;
        }
        Console.WriteLine();

        // Задание 9
        Console.WriteLine("Выберите уровень сложности (1-3):");
        int level = int.Parse(Console.ReadLine());

        switch (level)
        {
            case 1: Console.WriteLine("Легкий уровень: Много подсказок, враги слабые"); break;
            case 2: Console.WriteLine("Средний уровень: Немного подсказок, враги средние"); break;
            case 3: Console.WriteLine("Сложный уровень: Без подсказок, враги сильные"); break;
            default: Console.WriteLine("Нет такого уровня"); break;
        }
        Console.WriteLine();

        // Задание 10
        // Эта программа просто демонстрирует работу с переменными
        using System;

        class Program
        {
        static int health = 100;  // Создаем переменную здоровья и устанавливаем начальное значение 100

        static void Main()
        {
            Console.WriteLine($"Здоровье персонажа: {health}");  // Выводим начальное здоровье
            TakeDamage(30);  // Вызываем метод TakeDamage и передаем ему урон 30
        }

        static void TakeDamage(int damage)  // Метод для получения урона, принимает количество урона
        {
            health -= damage;  // Уменьшаем здоровье на полученный урон
            Console.WriteLine($"Персонаж получил {damage} урона. Текущее здоровье: {health}.");  // Выводим информацию об уроне и текущем здоровье
        }
    }

    // Задание 11
    Console.WriteLine("Выберите класс (воин, маг, разбойник, паладин, варвар, охотник, друид, жрец):");
        string characterClass = Console.ReadLine();

        if (characterClass == "воин" || characterClass == "разбойник" || characterClass == "паладин" || characterClass == "варвар")
            Console.WriteLine("Ближний боец");
        else if (characterClass == "маг" || characterClass == "охотник" || characterClass == "друид" || characterClass == "жрец")
            Console.WriteLine("Дальнобойщик");
        else
            Console.WriteLine("Неизвестный класс");
        Console.WriteLine();

        // Задание 12
        Console.WriteLine("Введите три числа:");
        int n1 = int.Parse(Console.ReadLine());
        int n2 = int.Parse(Console.ReadLine());
        int n3 = int.Parse(Console.ReadLine());

        int sum = 0;
        if (n1 > 0) sum += n1;
        if (n2 > 0) sum += n2;
        if (n3 > 0) sum += n3;

        Console.WriteLine("Сумма положительных: " + sum);
        Console.WriteLine();

        // Задание 13
        Console.WriteLine("Вы стоите перед первой дверью. Выберите путь (A или B):");
        string choice1 = Console.ReadLine();

        if (choice1.ToUpper() == "A")
        {
            Console.WriteLine("Дракон говорит: 'Кто не дышит, но живет; хоть не нужно — много пьет; и в жизни, и в смерти тело как лед.'");
            Console.WriteLine("Ваш ответ:");
            string answer = Console.ReadLine();

            if (answer.ToLower() == "рыба")
                Console.WriteLine("Дракон доволен! Вы прошли дальше.");
            else
                Console.WriteLine("Дракон съел вас! Игра окончена.");
        }
        else if (choice1.ToUpper() == "B")
        {
            Console.WriteLine("Вы в темной комнате с двумя дверями. Выберите дверь (1 или 2):");
            string choice2 = Console.ReadLine();

            if (choice2 == "1")
                Console.WriteLine("Поздравляем! Вы нашли сокровища Dungeon Master'а!");
            else if (choice2 == "2")
                Console.WriteLine("О нет! Вы попали в ловушку с ядовитыми шипами!");
            else
                Console.WriteLine("Неверный выбор!");
        }
        else
        {
            Console.WriteLine("Неверный выбор пути!");
        }
    }
}
