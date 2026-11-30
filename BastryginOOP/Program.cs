using PersonLib;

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
            Console.WriteLine("\nБыл добавлен новый человек в спиок 1!");

            /// <summary>
            /// Добавление 2-го человека из списка 1 в конец списка 2
            /// </summary>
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

            /// <summary>
            /// Удаление 2-го человека из списка 1
            /// </summary>
            list1.RemoveAt(1);
            UpdateLists(list1, list2);            
            Console.WriteLine("\n2-ой человек из списка 1 был удален!");
            Console.WriteLine("\nИндекс этого человека в списке 1:");
            if (list1.IndexOf(secondPerson) < 0)
            {
                Console.WriteLine("Отстутствует");
            }
            else
            {
                Console.WriteLine(list1.IndexOf(secondPerson));
            }
            
            Console.WriteLine("Индекс этого человека в списке 2:");
            if (list2.IndexOf(secondPerson) < 0)
            {
                Console.WriteLine("Отстутствует");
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

            /// <summary>
            /// Очистка списка 2
            /// </summary>
            list2.Clear();
            UpdateLists(list1, list2);
            Console.WriteLine($"\nСписок 2 очищен. " +
                $"Количество элементов: {list2.Count}");
            Console.WriteLine($"Список 1 не изменился. " +
                $"Количество элементов: {list1.Count}");

            /// <summary>
            /// Пользовательский ввод данных
            /// </summary>
            Console.WriteLine("\nДля пользовательского ввода нажмите " +
                "любую клавишу");
            Console.ReadKey();
            Console.Clear();
            Person newPerson = Person.ReadFromConsole();
            Console.WriteLine("\nДобавлен новый человек:");
            newPerson.Print();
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
            list1.Print("Список 1:");
            list2.Print("Список 2:");
        }
    }
}