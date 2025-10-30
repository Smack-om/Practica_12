using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Book
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Book book = new Book(6055427);
            book.Title = "Вредные советы";
            book.Author = "Григорий Остер";
            book.ShowInfo();
            Console.ReadKey();
        }
    }
}
