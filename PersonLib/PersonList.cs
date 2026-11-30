using System;

namespace PersonLib
{
    /// <summary>
    /// Работа со списком персон
    /// </summary>
    public static class PersonList
    {
        /// <summary>
        /// Вывод содержимого списка персон
        /// </summary>
        public static void Print(this List<Person> list, string title)
        {
            Console.WriteLine($"\n{title}");
            foreach (Person p in list)
            {
                p.Print();
            }
        }
    }
}