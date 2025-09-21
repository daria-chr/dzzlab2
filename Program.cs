using System;
namespace dzlab2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите число");
            int a = int.Parse(Console.ReadLine());
            if (a % 2 == 0) { Console.WriteLine("Чётное"); }
            else { Console.WriteLine("Нечётное"); }
            Console.WriteLine();

            Console.WriteLine("Введите пароль");
            int par = int.Parse(Console.ReadLine());
            Console.WriteLine("Подтвердите");
            int par2 = int.Parse(Console.ReadLine());
            if (par == par2) { Console.WriteLine("Пароль принят"); }
            else { Console.WriteLine("Пароль не принят"); }
            Console.WriteLine();

            Console.WriteLine("Введите число:");
            int n = int.Parse(Console.ReadLine());
            int n1 = n / 1000;
            int n2 = (n / 100) % 10;
            int n3 = (n / 10) % 10;
            int n4 = n % 10;
            if ((n1 + n4) == (n2 - n3)) { Console.WriteLine("Да"); }
            else { Console.WriteLine("Нет"); }
            Console.WriteLine();

            Console.WriteLine("Введите возраст:");
            int age = int.Parse(Console.ReadLine());
            if (age >= 18) { Console.WriteLine("Доступ разрешен"); }
            else { Console.WriteLine("Доступ запрещен"); }
            Console.WriteLine();

            Console.WriteLine("Введите первое число");
            int num1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Введите второе число");
            int num2 = int.Parse(Console.ReadLine());
            if (num1 < num2) { Console.WriteLine($"Наименьшее число- {num1}"); }
            else { Console.WriteLine($"Наименьшее число- {num2}"); }
            Console.WriteLine();

            Console.WriteLine("Введите первое число");
            int k1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Введите второе число");
            int k2 = int.Parse(Console.ReadLine());
            Console.WriteLine("Введите знак операции");
            string k3 = (Console.ReadLine());
            if (k3 == "+") { Console.WriteLine(k1 + k2); }
            else if (k3 == "-") { Console.WriteLine(k1 - k2); }
            else if (k3 == "*") { Console.WriteLine(k1 * k2); }
            else if (k3 == ":") { Console.WriteLine(k1 / k2); }
            Console.WriteLine();

            Console.WriteLine("Введите номер дня недели");
            int day = int.Parse(Console.ReadLine());
            switch (day)
            {
                case 1:
                    Console.WriteLine("Понедельник");
                    break;
                case 2:
                    Console.WriteLine("Вторник");
                    break;
                case 3:
                    Console.WriteLine("Среда");
                    break;
                case 4:
                    Console.WriteLine("Четверг");
                    break;
                case 5:
                    Console.WriteLine("Пятница");
                    break;
                case 6:
                    Console.WriteLine("Суббота");
                    break;
                case 7:
                    Console.WriteLine("Воскресенье");
                    break;
                default:
                    Console.WriteLine("Введите число от 1 до 7");
                    break;
            }
            Console.WriteLine();

            Console.WriteLine("Введите первое число");
            int w1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Введите второе число");
            int w2 = int.Parse(Console.ReadLine());
            Console.WriteLine("Введите знак операции");
            string w3 = (Console.ReadLine());
            int w4 = 0;
            switch (w3)
            {
                case "+":
                    w4 = w1 + w2;
                    Console.WriteLine($"{w1} + {w2} = {w4}");
                    break;
                case "-":
                    w4 = w1 - w2;
                    Console.WriteLine($"{w1} - {w2} = {w4}");
                    break;
                case "*":
                    w4 = w1 * w2;
                    Console.WriteLine($"{w1} * {w2} = {w4}");
                    break;
                case "/":
                    w4 = w1 / w2;
                    Console.WriteLine($"{w1} / {w2} = {w4}");
                    break;

            }
            Console.WriteLine();

            Console.WriteLine("Выберите уровень сложности");
            Console.WriteLine("1-Легкий");
            Console.WriteLine("2-Средний");
            Console.WriteLine("3-Сложный");
            Console.Write("Введите число");
            int level = int.Parse(Console.ReadLine());
            switch (level)
            {
                case 1:
                    Console.WriteLine("Выбран легкий уровень");
                    Console.WriteLine("-Медленные противники");
                    Console.WriteLine("-Много бонусов и здоровья");
                    Console.WriteLine("-Простые задания");
                    break;
                case 2:
                    Console.WriteLine("Выбран средний уровень");
                    Console.WriteLine("-Средняя скорость противников");
                    Console.WriteLine("-Умеренное количество бонусов");
                    Console.WriteLine("-Задания средней сложности");
                    break;
                case 3:
                    Console.WriteLine("Выбран сложный уровень");
                    Console.WriteLine("-Быстрые и умные противники");
                    Console.WriteLine("-Мало бонусов и здоровья");
                    Console.WriteLine("-Сложные задания");
                    break;
            }
            Console.WriteLine();

            //            // Объявление внутреннего класса Program (основной класс программы)
            //internal class Program
            //        {
            //            // Объявление переменной health со значением 100
            //            static int health = 100;

            //            // Главный метод программы
            //            static void Main(string[] args)
            //            {
            //                // Вывод текущего здоровья персонажа в консоль
            //                Console.WriteLine($"Здоровье персонажа: {health}");

            //                // Вызов функции TakeDamage с параметром 30 (персонаж получает 30 единиц урона)
            //                TakeDamage(30);
            //            }
            //        }

            //        // Метод для обработки получения урона персонажем
            //        static void TakeDamage(int damage)
            //        {
            //            // Уменьшение здоровья на величину полученного урона
            //            health -= damage;

            //            // Вывод информации о полученном уроне и текущем уровне здоровья
            //            Console.WriteLine($"Персонаж получил {damage} урона. Текущее здоровье: {health}.");
            //        }

            Console.WriteLine();
            Console.Write("Введите класс персонажа ");
            string pers = Console.ReadLine().ToLower();
            switch (pers)
            {
                case "воин":
                case "разбойник":
                case "паладин":
                case "варвар":
                case "друид":
                    Console.WriteLine("Ближний боец");
                    break;
                case "маг":
                case "охотник":
                case "жрец":
                    Console.WriteLine("Дальнобойщик");
                    break;

            }
            Console.WriteLine();

            Console.Write("Первое число ");
            int numm1 = int.Parse(Console.ReadLine());
            Console.Write("Второе число: ");
            int numm2 = int.Parse(Console.ReadLine());
            Console.Write("Третье число: ");
            int numm3 = int.Parse(Console.ReadLine());
            int sum = 0;
            if (numm1 > 0) sum += numm1;
            if (numm2 > 0) sum += numm2;
            if (numm3 > 0) sum += numm3;
            Console.WriteLine(sum);

            Console.WriteLine();
            Console.Write("Вы стоите перед первой дверью. Перед вами два пути:");
            Console.WriteLine("Путь А: Войти в комнату с огромным драконом.");
            Console.WriteLine("Путь B: Пойти по темному коридору.");
            string choice = Console.ReadLine().ToLower();
            if (choice == "A")
            {
                Console.WriteLine("Вам нужно ответить на загадку дракона:");
                Console.WriteLine("Дракон говорит: \"Кто не дышит, но живет; хоть не нужно — много пьет; и в\r\nжизни, и в смерти тело как лед.\"");
                Console.WriteLine("Ответ:");
                string answer = Console.ReadLine().ToLower();
                if (answer == "рыба")
                {
                    Console.WriteLine("дракон открывает дверь в следующую\r\nкомнату");
                }
                else
                {
                    Console.WriteLine("дракон вас съел");
                }
            }
            else if (choice == "B")
            {
                Console.WriteLine("Выберите дверь");
                Console.WriteLine("Дверь 1");
                Console.WriteLine("Дверь 2");
                int door = int.Parse(Console.ReadLine());
                if (door == 1)
                {
                    Console.WriteLine("Вы нашли сокровища Dungeon Master’а ");
                    Console.WriteLine("Вы выиграли");
                }
                else
                {
                    Console.WriteLine("Вы наткнулись на ядовитые шипы");
                    Console.WriteLine("Вы проиграли");
                }



            }
        }
    }
}

