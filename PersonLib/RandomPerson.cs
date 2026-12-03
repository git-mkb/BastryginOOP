using System;
using System.Collections.Generic;
using System.Text;

namespace PersonLib
{
    /// <summary>
    /// Публичный класс случайных персон
    /// </summary>
    public static class RandomPerson
    {
        /// <summary>
        /// Создание случайного человека
        /// </summary>
        public static Person GetRandomPerson()
        {
            Random rnd = new Random();
            // Массивы для случайного выбора мужского имени и фамилии
            string[] maleFirstNames = { "Иван", "Петр", "Дмитрий", "Егор",
                "Олег", "Игорь", "Владислав", "Данил", "Федор", "Глеб"};

            string[] maleLastNames = { "Иванов", "Петров", "Сидоров",
                "Кузнецов", "Смирнов", "Попов", "Волков", "Соколов" };

            // Массивы для случайного выбора женского имени и фамилии
            string[] femaleFirstNames = { "Анна", "Мария", "Елена", "Ольга",
                "Ксения", "Виктория", "Нина", "Любовь", "Анастасия" };

            string[] femaleLastNames = { "Иванова", "Петрова", "Сидорова",
                "Кузнецова", "Смирнова", "Попова", "Волкова", "Соколова" };

            // Выбираем случайные данные            
            string firstName;
            string lastName;

            Gender gender = (Gender)rnd.Next(0, 2);
            if (gender == Gender.Male)
            {
                firstName = maleFirstNames[rnd.Next(maleFirstNames.Length)];
                lastName = maleLastNames[rnd.Next(maleLastNames.Length)];
            }
            else
            {
                firstName = femaleFirstNames[rnd.Next(femaleFirstNames.Length)];
                lastName = femaleLastNames[rnd.Next(femaleLastNames.Length)];
            }        
            int age = rnd.Next(0, 120);
            return new Person(firstName, lastName, age, gender);
        }
    }
}
