using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oaip24.Models
{
    //cтатический класс для хранения книг
    public static class BookRepository
    {
        //список книг для всего приложения
        public static List<Book> Books = new List<Book>();
    }
}
