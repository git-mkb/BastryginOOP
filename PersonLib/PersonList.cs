using System;
using System.Collections.Generic;
using System.Text;

namespace PersonLib
{
    //TODO: XML
    public class PersonList
    {
        /// <summary>
        /// Приватное поле для хранения списка (массива) персон
        /// </summary>        
        private Person[] _items;

        /// <summary>
        /// Приватное поле для хранения текущего кол-ва элементов списка
        /// </summary>          
        private int _count;

        /// <summary>
        /// Конструктор класса PersonList
        /// </summary>
        public PersonList()
        {
            _items = new Person[5];
            _count = 0;
        }

        /// <summary>
        /// Получение кол-ва элементов в списке
        /// </summary>
        public int Count
        {
            get
            {
                return _count;
            }
        }

        /// <summary>
        /// Добавление элемента в список
        /// </summary>
        public void Add(Person person)
        {
            _items[_count] = person;
            _count++;
        }

        /// <summary>
        /// Удаление элемента списка
        /// </summary>
        public bool Remove(Person person)
        {
            int index = IndexOf(person);
            if (index >= 0)
            {
                RemoveAt(index);
                return true;
            }
            return false;
        }

        /// <summary>
        /// Удаление элемента списка по индексу
        /// </summary>
        public void RemoveAt(int index)
        {
            for (int i = index; i < _count - 1; i++)
            {
                _items[i] = _items[i + 1];
            }
            _items[_count - 1] = null;
            _count--;
        }

        /// <summary>
        /// Получение элемента по индексу
        /// </summary>
        public Person this[int index]
        {
            get
            {
                return _items[index];
            }
        }

        /// <summary>
        /// Поиск индекса элемента в списке
        /// </summary>
        public int IndexOf(Person person)
        {
            for (int i = 0; i < _count; i++)
            {
                //TODO: comments
                if (_items[i] == person) // Сравнение ссылок
                {
                    return i;
                }
            }
            return -1;
        }

        /// <summary>
        /// Очистка списка
        /// </summary>
        public void Clear()
        {
            _count = 0;

        }

        //TODO: remove
        /// <summary>
        /// Вывод содержимого списка
        /// </summary>
        public void Print(string title)
        {
            Console.WriteLine($"\n{title}");
            for (int i = 0; i < Count; i++)
            {
                _items[i].Print();
            }
        }
    }
}