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
        /// Приватное поля для хранения имени
        /// </summary>
        private string _firstName;

        /// <summary>
        /// Приватное поля для хранения фамилии
        /// </summary>
        private string _lastName;

        /// <summary>
        /// Приватное поля для хранения возраста
        /// </summary>
        private int _age;

        /// <summary>
        /// Приватное поля для хранения пола
        /// </summary>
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
                //TODO: add validation for language
                if (!IsValidName(value))
                {
                    throw new ArgumentException("Некорректное имя.",
                        nameof(FirstName));
                }
                else
                {                    
                    _firstName = Title(value);
                }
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
                if (!IsValidName(value))
                {
                    throw new ArgumentException("Некорректная фамилия.",
                        nameof(LastName));
                }
                    
                if (_firstName != null && 
                    !IsSameLanguage(_firstName, value))
                {
                    throw new ArgumentException("Имя и фамилия должны быть" +
                        " на одном языке.", nameof(LastName));
                }
                else
                {
                    _lastName = Title(value);
                }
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
                if (!IsNonNegativeAge(value))
                {
                    throw new ArgumentException("Возраст не может быть" +
                        " отрицательным.", nameof(Age));                    
                }
                else
                {
                    _age = value;
                }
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
        /// Проверка имени и фамилии на русские и английские буквы, дефис 
        /// </summary>
        public static bool
            IsValidName(string input)
        {
            // Только русские и английские буквы, дефис
            return Regex.IsMatch(input, @"^[А-Яа-яA-Za-z\-]+$");
        }

        /// <summary>
        /// Проверка, что имя и фамилия на одном языке
        /// </summary>
        public static bool IsSameLanguage(string firstName, string lastName)
        {
            bool firstNameRussian = Regex.IsMatch(firstName, @"[А-Яа-я]");
            bool lastNameRussian = Regex.IsMatch(lastName, @"[А-Яа-я]");
            return firstNameRussian == lastNameRussian;
        }

        /// <summary>
        /// Преобразование первой буквы имени и фамилии в заглавную
        /// </summary>
        public static string Title(string input)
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

        //TODO: remove
        /// <summary>
        /// Проверка отсутствия строковых символов в возрасте
        /// </summary>
        public static bool IsValidAge(string input, out int age)
        {
            return int.TryParse(input, out age);
        }

        /// <summary>
        /// Проверка неотрицательности возраста
        /// </summary>
        public static bool IsNonNegativeAge(int age)
        {
            return age >= 0;
        }
    }
}
