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

        //TODO: XML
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
                //TODO: validation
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
                //TODO: validation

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
                //TODO: validation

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

        //TODO: refactor
        /// <summary>
        /// Считывание данных о человеке с клавиатуры
        /// </summary>
        public static Person ReadFromConsole()
        {
            Console.WriteLine("\nПользовательский ввод данных!");

            // Ввод имени с проверкой            
            string firstName;
            while (true)
            {
                Console.Write("Введите имя: ");
                firstName = Console.ReadLine();
                if (IsValidName(firstName) is true)
                {
                    firstName = Title(firstName);
                    break;
                }
                Console.WriteLine("Ошибка: Допустимы только русские " +
                    "и английские буквы, дефис. Попробуйте снова.");
            }

            // Ввод фамилии с проверкой            
            string lastName;
            while (true)
            {
                Console.Write("Введите фамилию: ");
                lastName = Console.ReadLine();
                if (IsValidName(lastName) is false)
                {
                    Console.WriteLine("Ошибка: Допустимы только русские " +
                    "и английские буквы, дефис. Попробуйте снова.");
                    continue;
                }

                if (IsSameLanguage(firstName, lastName) is true)
                {
                    lastName = Title(lastName);
                    break;
                }
                Console.WriteLine("Ошибка: Имя и фамилия должны " +
                    "быть на одном языке. Попробуйте снова.");
            }

            // Ввод возраста с проверкой            
            int age;
            while (true)
            {
                Console.Write("Введите возраст: ");
                string input = Console.ReadLine();
                if (!IsValidAge(input, out age))
                {
                    Console.WriteLine("Ошибка: возраст должен быть" +
                        " числом. Попробуйте снова.");
                    continue;
                }

                if (IsNonNegativeAge(age) is false)
                {
                    Console.WriteLine("Ошибка: возраст не может быть" +
                        " отрицательным. Попробуйте снова.");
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
        /// Проверка имени и фамилии на русские и английские буквы, дефис 
        /// </summary>
        private static bool
            IsValidName(string input)
        {
            // Только русские и английские буквы, дефис
            return Regex.IsMatch(input, @"^[А-Яа-яA-Za-z\-]+$");            
        }

        /// <summary>
        /// Проверка, что имя и фамилия на одном языке
        /// </summary>
        private static bool IsSameLanguage(string firstName, string lastName)
        {
            bool firstNameRussian = Regex.IsMatch(firstName, @"[А-Яа-я]");
            bool lastNameRussian = Regex.IsMatch(lastName, @"[А-Яа-я]");
            return firstNameRussian == lastNameRussian;            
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
                    parts[i] = char.ToUpper(parts[i][0]) +
                        parts[i].Substring(1).ToLower();
                }
            }
            return string.Concat(parts);
        }

        /// <summary>
        /// Проверка отсутствия строковых символов в возрасте
        /// </summary>
        private static bool IsValidAge(string input, out int age)
        {
            return int.TryParse(input, out age);
        }

        /// <summary>
        /// Проверка неотрицательности возраста
        /// </summary>
        private static bool IsNonNegativeAge(int age)
        {
            return age >= 0;
        }
    }
}
