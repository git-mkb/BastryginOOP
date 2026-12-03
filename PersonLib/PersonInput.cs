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
                //TODO: duplication
                Console.WriteLine("Ошибка: Допустимы только русские " +
                    "и английские буквы, дефис. Попробуйте снова.");
            }

            // Ввод фамилии            
            string lastName;
            while (true)
            {
                Console.Write("Введите фамилию: ");
                lastName = Console.ReadLine();
                if (Person.IsValidName(lastName) is false)
                {
                    //TODO: duplication
                    Console.WriteLine("Ошибка: Допустимы только русские " +
                        "и английские буквы, дефис. Попробуйте снова.");
                    continue;
                }

                if (Person.IsSameLanguage(firstName, lastName) is true)
                {
                    break;
                }
                //TODO: duplication
                Console.WriteLine("Ошибка: Имя и фамилия должны " +
                    "быть на одном языке. Попробуйте снова.");
            }

            // Ввод возраста           
            int age;
            while (true)
            {
                Console.Write("Введите возраст: ");
                string input = Console.ReadLine();
                if (!Person.IsValidAge(input, out age))
                {
                    Console.WriteLine("Ошибка: возраст должен быть" +
                        " числом. Попробуйте снова.");
                    continue;
                }

                if (Person.IsNonNegativeAge(age) is false)
                {
                    Console.WriteLine("Ошибка: возраст не может быть" +
                        " отрицательным. Попробуйте снова.");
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
                //TODO: switch-case
                if (genderInput == "1")
                {
                    gender = Gender.Male;
                    break;
                }
                else if (genderInput == "2")
                {
                    gender = Gender.Female;
                    break;
                }
                else
                {
                    Console.WriteLine("Ошибка: введите 1 или 2. " +
                        "Попробуйте снова.");
                }
            }

            return new Person(firstName, lastName, age, gender);
        }        
    }
}