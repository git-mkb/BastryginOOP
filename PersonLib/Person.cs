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
                if (!IsValidName(value))
                {
                    throw new ArgumentException(ErrorInvalidFirstName,
                        nameof(FirstName));
                }
                if (_lastName != null &&
                    !IsSameLanguage(_lastName, value))
                {
                    throw new ArgumentException(ErrorLanguageMismatch, 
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
                    throw new ArgumentException(ErrorInvalidLastName,
                        nameof(LastName));
                }
                    
                if (_firstName != null && 
                    !IsSameLanguage(_firstName, value))
                {
                    throw new ArgumentException(ErrorLanguageMismatch,
                        nameof(LastName));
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
                if (!IsRightAge(value))
                {
                    throw new ArgumentException(ErrorWrongAge,
                        nameof(Age));                    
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

        /// <summary>
        /// Проверка допустимости возраста
        /// </summary>
        public static bool IsRightAge(int age)
        {
            return age >= 0 && age <= 120;
        }

        /// <summary>
        /// Ошибка корректности символов в имени
        /// </summary>
        public const string ErrorInvalidFirstName = "Ошибка: Некорректное" +
            " имя. Допустимы только русские или английские буквы.";

        /// <summary>
        /// Ошибка корректности символов в фамилии
        /// </summary>
        public const string ErrorInvalidLastName = "Ошибка: Некорректная" +
            " фамилия. Допустимы только русские или английские буквы.";

        /// <summary>
        /// Ошибка корректности языка имени и фамилии
        /// </summary>
        public const string ErrorLanguageMismatch = "Ошибка: Имя и фамилия" +
            " должны быть на одном языке.";

        /// <summary>
        /// Ошибка возраста
        /// </summary>
        public const string ErrorWrongAge = "Ошибка: Возраст не может быть" +
            " больше 120 лет или отрицательным.";
    }
}