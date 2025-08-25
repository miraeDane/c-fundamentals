using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Giraffee
{
    class Book
    {
        public string title;
        public string author;
        public int pages;

        public Book(string title, string author, int pages) {
            Console.WriteLine($"{title}, {author}, {pages}");

        }
    }
}
