using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace PersonLib
{
    /// <summary>
    /// Пуьличный класс ручного ввода персон
    /// </summary>
    public static class PersonInput
    {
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
