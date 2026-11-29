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

            /// <summary>
            /// Добавление нового человека
            /// </summary>
            list1.Add(new Person("Дмитрий", "Волков", 40, Gender.Male));
            UpdateLists(list1, list2);
        }

    /// <summary>
    /// Вывод содержимого обновленных списков
    /// </summary>   
    private static void UpdateLists(PersonList list1, PersonList list2)
        {
            Console.WriteLine("\nСписки были изменены, нажмите любую клавишу, " +
                "чтобы увидеть обновленные списки");
            Console.ReadKey();
            Console.Clear();
            Console.WriteLine("Обновленные списки:");
            list1.Print("Список 1:");
            list2.Print("Список 2:");
        }
    }
}