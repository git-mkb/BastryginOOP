using System;

namespace BastryginOOP
{
    /// <summary>
    /// Класс, описывающий действия с другими классами
    /// </summary>
    internal class Program
    {
        private static void Main(string[] args)
        {

            /// <summary>
            /// Создание 2 пустых списков (массивов)
            /// </summary>
            PersonList list1 = new PersonList();
            PersonList list2 = new PersonList();

            /// <summary>
            /// Заполнение первого списка
            /// </summary>             
            list1.Add(new Person("Иван", "Иванов", 25, Gender.Male));
            list1.Add(new Person("Петр", "Петров", 30, Gender.Male));
            list1.Add(new Person("Анна", "Сидорова", 22, Gender.Female));
            list1.Add(new Person("Дмитрий", "Волков", 40, Gender.Male));

            /// <summary>
            /// Заполнение второго списка
            /// </summary> 
            list2.Add(new Person("Мария", "Кузнецова", 28, Gender.Female));
            list2.Add(new Person("Алексей", "Смирнов", 35, Gender.Male));
            list2.Add(new Person("Елена", "Попова", 27, Gender.Female));

            /// <summary>
            /// Вывод содержимого списков
            /// </summary>
            list1.Print("Список 1:");
            list2.Print("Список 2:");

        }
    }
}