using System;

namespace BastryginOOP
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
        /// Вывод информации о человеке
        /// </summary>
        public void Print()
        {
            Console.WriteLine($"Имя:{LastName}, Фамилия: {FirstName}, " +
                $"Возраст: {Age}, Пол: {GenderString}");
        }
    }

    /// <summary>
    /// Перечисление для выбора пола
    /// </summary>
    public enum Gender
    {
        Male,
        Female
    }
}