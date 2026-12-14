using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oaip24.Models
{   public static class BookRepository
    {
        public static List<Book> Books = new List<Book>();
        private static FileService fileService = new FileService();

        public static void SaveToFile()
        {
            fileService.SaveBooks(Books);
        }

        public static void LoadFromFile()
        {
            Books = fileService.LoadBooks();
        }
    }
}

