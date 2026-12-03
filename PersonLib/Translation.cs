using System;
using System.Collections.Generic;
using System.Text;

namespace PersonLib
{
    /// <summary>
    /// Класс, переводчика
    /// </summary>
    public static class Translation
    {
        /// <summary>
        /// Перевод пола на русский язык
        /// </summary>
        public static string GenderString(Gender gender)
        {
            if (gender == Gender.Male)
            {
                return "Мужской";
            }
            return "Женский";
        }
    }
}
