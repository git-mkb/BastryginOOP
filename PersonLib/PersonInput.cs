using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace PersonLib
{
    /// <summary>
    /// Публичный класс ручного ввода персон
    /// </summary>
    public static class PersonInput
    {
        /// <summary>
        /// Считывание данных о человеке с клавиатуры
        /// </summary>
        public static Person ReadFromConsole()
        {
            Console.WriteLine("\nПользовательский ввод данных!");

            // Ввод имени            
            string firstName;
            while (true)
            {
                Console.Write("Введите имя: ");
                firstName = Console.ReadLine();
                if (Person.IsValidName(firstName) is true)
                {
                    break;
                }
                Console.WriteLine(Person.ErrorInvalidFirstName);
            }

            // Ввод фамилии            
            string lastName;
            while (true)
            {
                Console.Write("Введите фамилию: ");
                lastName = Console.ReadLine();
                if (Person.IsValidName(lastName) is false)
                {
                    Console.WriteLine(Person.ErrorInvalidLastName);
                    continue;
                }

                if (Person.IsSameLanguage(firstName, lastName) is true)
                {
                    break;
                }
                Console.WriteLine(Person.ErrorLanguageMismatch);
            }

            // Ввод возраста           
            int age;
            while (true)
            {
                Console.Write("Введите возраст: ");
                string input = Console.ReadLine();
                if (!int.TryParse(input, out age))
                {
                    Console.WriteLine("Ошибка: возраст должен быть" +
                        " числом. Попробуйте снова.");
                    continue;
                }

                if (Person.IsRightAge(age) is false)
                {
                    Console.WriteLine(Person.ErrorWrongAge);
                    continue;
                }
                break;
            }

            // Ввод пола            
            Gender gender;
            while (true)
            {
                Console.Write("Введите пол (1 - Мужской, 2 - Женский): ");
                string genderInput = Console.ReadLine();
                switch (genderInput)
                {
                    case "1":
                        gender = Gender.Male;
                        break;
                    case "2":
                        gender = Gender.Female;
                        break;
                    default:
                        Console.WriteLine("Ошибка: введите 1 или 2. Попробуйте снова.");
                        continue;
                }
                break;
            }

            // Новая персона
            return new Person(firstName, lastName, age, gender);
        }        
    }
}