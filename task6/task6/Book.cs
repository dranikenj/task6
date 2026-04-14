using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task6
{
    public class Book
    {
        public string title = "Неизвестно";
        public string author;
        public int year;

        public string DisplayInfo()
        {
            return $"Название: {title}, Автор: {author}, Год: {year}";
        }
    }
}
