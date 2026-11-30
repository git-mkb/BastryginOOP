using System;
using System.Text.RegularExpressions;

namespace PersonLib
{
    /// <summary>
    /// Класс, описывающий человека
    /// </summary>
    public class Person
    {
        /// <summary>
        /// Приватные поля для хранения данных
        /// </summary>
        private string _firstName;
        private string _lastName;
        private int _age;
        private Gender _gender;

        /// <summary>
        /// Имя
        /// </summary>
        public string FirstName
        {
            get
            {
                return _firstName;
            }
            set
            {
                _firstName = value;
            }
        }

        /// <summary>
        /// Фамилия
        /// </summary>
        public string LastName
        {
            get
            {
                return _lastName;
            }
            set
            {
                _lastName = value;
            }
        }

        /// <summary>
        /// Возраст
        /// </summary>
        public int Age
        {
            get
            {
                return _age;
            }
            set
            {
                _age = value;
            }
        }

        /// <summary>
        /// Пол
        /// </summary>
        public Gender Gender
        {
            get
            {
                return _gender;
            }
            set
            {
                _gender = value;
            }
        }

        /// <summary>
        /// Пол на русском
        /// </summary>
        public string GenderString
        {
            get
            {
                if (Gender == Gender.Male)
                {
                    return "Мужской";
                }
                return "Женский";
            }
        }

        /// <summary>
        /// Конструктор класса Person
        /// </summary>
        public Person(string firstName, string lastName,
            int age, Gender gender)
        {
            FirstName = firstName;
            LastName = lastName;
            Age = age;
            Gender = gender;
        }

        /// <summary>
        /// Считывание данных о человеке с клавиатуры
        /// </summary>
        public static Person ReadFromConsole()
        {
            Console.WriteLine("\nПользовательский ввод данных!");

            // Ввод имени с проверкой
            Console.Write("Введите имя: ");
            string firstName;
            while (true)
            {
                firstName = Console.ReadLine();
                if (Regex.IsMatch(firstName, @"^[А-Яа-яA-Za-z\-]+$"))
                {
                    firstName = Title(firstName);
                    break;
                }
                Console.WriteLine("Ошибка: имя должно содержать только" +
                    " русские или английские буквы. Попробуйте снова.");
            }

            // Ввод фамилии с проверкой
            Console.Write("Введите фамилию: ");
            string lastName;
            while (true)
            {
                lastName = Console.ReadLine();
                if (Regex.IsMatch(lastName, @"^[А-Яа-яA-Za-z\-]+$"))
                {
                    lastName = Title(lastName);
                    break;
                }
                Console.WriteLine("Ошибка: фамилия должна содержать только" +
                    " русские или английские буквы. Попробуйте снова.");
            }

            // Ввод возраста с проверкой
            Console.Write("Введите возраст: ");
            int age;
            while (true)
            {
                // Проверка отсутствия символов
                if (!int.TryParse(Console.ReadLine(), out age))
                {
                    Console.WriteLine("Ошибка: возраст должен быть" +
                        " числом. Попробуйте снова.");
                    continue;
                }

                // Проверка неотрицательного возраста
                if (age < 0)
                {
                    Console.WriteLine("Ошибка: возраст не может " +
                        "быть отрицательным. Попробуйте снова.");
                    continue;
                }
                break;
            }

            // Ввод пола
            Console.Write("Введите пол (1 - Мужской, 2 - Женский): ");
            Gender gender;
            string genderInput = Console.ReadLine();
            if (genderInput == "1")
            {
                gender = Gender.Male;
            }
            else
            {
                gender = Gender.Female;
            }
            return new Person(firstName, lastName, age, gender);
        }

        /// <summary>
        /// Вывод информации о человеке
        /// </summary>
        public void Print()
        {
            Console.WriteLine($"Имя: {FirstName}, Фамилия: {LastName}, " +
                $"Возраст: {Age}, Пол: {GenderString}");
        }

        /// <summary>
        /// Создание случайного человека
        /// </summary>
        public static Person GetRandomPerson()
        {
            Random rnd = new Random();
            // Массивы для случайного выбора
            string[] firstNames = { "Иван", "Петр", "Анна", "Мария", 
                "Алексей", "Елена", "Дмитрий", "Ольга" };
            string[] lastNames = { "Иванов", "Петров", "Сидорова", 
                "Кузнецова", "Смирнов", "Попова", "Волков", "Соколова" };

            // Выбираем случайные данные
            string firstName = firstNames[rnd.Next(firstNames.Length)];
            string lastName = lastNames[rnd.Next(lastNames.Length)];
            int age = rnd.Next(0, 1000);
            Gender gender = (Gender)rnd.Next(0, 2);
            return new Person(firstName, lastName, age, gender);
        }

        /// <summary>
        /// Преобразование первой буквы имени и фамилии в заглавную
        /// </summary>
        private static string Title(string input)
        {            
            // Разбиваем двойное имя/фамилию, сохраняя разделитель
            string[] parts = Regex.Split(input, @"([\-])");
            for (int i = 0; i < parts.Length; i++)
            {
                if (char.IsLetter(parts[i][0]))
                {
                    // Первая буква заглавная, остальные строчные
                    parts[i] = char.ToUpper(parts[i][0]) + parts[i].Substring(1).ToLower();
                }
            }
            return string.Concat(parts);
        }
    }
}
