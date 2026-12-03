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
    }
}
