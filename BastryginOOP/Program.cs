using PersonLib;
using System;
using System.Transactions;

namespace BastryginOOP
{
    /// <summary>
    /// Класс, описывающий действия с другими классами
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// Метод Main, описывающий логику работы программы
        /// </summary>
        private static void Main(string[] args)
        {
            // Создание 2 пустых списков (на массивах, через PersonList)
            PersonList list1 = new PersonList();
            PersonList list2 = new PersonList();

            // Заполнение первого списка
            list1.Add(new Person("Иван", "Иванов", 25, Gender.Male));
            list1.Add(new Person("Петр", "Петров", 30, Gender.Male));
            list1.Add(new Person("Анна", "Сидорова", 22, Gender.Female));

            // Заполнение второго списка
            list2.Add(new Person("Мария", "Кузнецова", 28, Gender.Female));
            list2.Add(new Person("Алексей", "Смирнов", 35, Gender.Male));
            list2.Add(new Person("Елена", "Попова", 27, Gender.Female));

            // Вывод содержимого списков (исправлен баг: для «Список 1» печатался list2)
            Console.WriteLine("Список 1:");
            PrintList(list1);
            Console.WriteLine("\nСписок 2:");
            PrintList(list2);

            // Добавление нового человека
            list1.Add(new Person("Дмитрий", "Волков", 40, Gender.Male));
            UpdateLists(list1, list2);
            Console.WriteLine("\nБыл добавлен новый человек в список 1!");

            // Добавление 2-го человека из списка 1 в конец списка 2
            Person secondPerson = list1[1];
            list2.Add(secondPerson);
            UpdateLists(list1, list2);
            Console.WriteLine("\n2-ой человек из списка 1 " +
                $"добавлен в конец списка 2!");
            Console.WriteLine("\nИндекс этого человека в списке 1:");
            Console.WriteLine(list1.IndexOf(secondPerson));
            Console.WriteLine("Индекс этого человека в списке 2:");
            Console.WriteLine(list2.IndexOf(secondPerson));
            Console.WriteLine("Это один и тот же объект?");
            if (list1[list1.IndexOf(secondPerson)] ==
                list2[list2.IndexOf(secondPerson)])
            {
                Console.WriteLine("Да");
            }

            // Удаление 2-го человека из списка 1
            list1.RemoveAt(1);
            UpdateLists(list1, list2);
            Console.WriteLine("\n2-ой человек из списка 1 был удален!");
            Console.WriteLine("\nИндекс этого человека в списке 1:");
            if (list1.IndexOf(secondPerson) < 0)
            {
                Console.WriteLine("Отсутствует");
            }
            else
            {
                Console.WriteLine(list1.IndexOf(secondPerson));
            }

            Console.WriteLine("Индекс этого человека в списке 2:");
            if (list2.IndexOf(secondPerson) < 0)
            {
                Console.WriteLine("Отсутствует");
            }
            else
            {
                Console.WriteLine(list2.IndexOf(secondPerson));
            }

            if (list1.IndexOf(secondPerson) < 0 &&
                list2.IndexOf(secondPerson) >= 0)
            {
                Console.WriteLine("Человек отсутствует в списке 1, " +
                    "но есть в списке 2");
            }

            // Очистка списка 2
            list2.Clear();
            UpdateLists(list1, list2);
            Console.WriteLine($"\nСписок 2 очищен. " +
                $"Количество элементов: {list2.Count}");
            Console.WriteLine($"Список 1 не изменился. " +
                $"Количество элементов: {list1.Count}");

            // Пользовательский ввод данных
            Console.WriteLine("\nДля пользовательского ввода нажмите " +
                "любую клавишу");
            Console.ReadKey();
            Console.Clear();
            Person newPerson = PersonInput.ReadFromConsole();
            list2.Add(newPerson);
            Console.WriteLine("\nУказан новый человек:");
            PrintPerson(newPerson);
            UpdateLists(list1, list2);
            Console.WriteLine("\nНовый человек добавлен в Список 2.");

            // Случайный ввод данных
            Console.WriteLine("\nДля случайного ввода нажмите " +
                "любую клавишу");
            Console.ReadKey();
            Console.Clear();
            Person randomPerson = RandomPerson.GetRandomPerson();
            list2.Add(randomPerson);
            Console.WriteLine("\nСгенерирован новый человек: ");
            PrintPerson(randomPerson);
            UpdateLists(list1, list2);
            Console.WriteLine("\nНовый человек добавлен в Список 2.");
        }

        /// <summary>
        /// Вывод информации о человеке
        /// </summary>
        private static void PrintPerson(Person person)
        {
            Console.WriteLine($"Имя: {person.FirstName}, " +
                $"Фамилия: {person.LastName}, " +
                $"Возраст: {person.Age}, " +
                $"Пол: {Translation.GenderString(person.Gender)}");
        }

        /// <summary>
        /// Вывод списка.
        /// PersonList не реализует IEnumerable, поэтому обходим по индексу.
        /// </summary>
        private static void PrintList(PersonList list)
        {
            for (int i = 0; i < list.Count; i++)
            {
                PrintPerson(list[i]);
            }
        }

        /// <summary>
        /// Вывод содержимого обновленных списков
        /// </summary>
        private static void UpdateLists(PersonList list1, PersonList list2)
        {
            Console.WriteLine("\nСписки были изменены, нажмите любую " +
                    "клавишу,чтобы увидеть обновленные списки!");
            Console.ReadKey();
            Console.Clear();
            Console.WriteLine("Обновленные списки:");
            Console.WriteLine("\nСписок 1:");
            PrintList(list1);
            Console.WriteLine("\nСписок 2:");
            PrintList(list2);
        }
    }
}