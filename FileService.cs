using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace oaip24.Models
{
    public class FileService
    {
        private string filePath = "books.txt";

        public void SaveBooks(List<Book> books)
        {
            List<string> lines = new List<string>();
            foreach (Book b in books)
            {
                lines.Add(b.Title + ";" + b.Author + ";" + b.Year + ";" + b.Genre);
            }
            File.WriteAllLines(filePath, lines);
        }

        public List<Book> LoadBooks()
        {
            List<Book> loadedBooks = new List<Book>();
            if (!File.Exists(filePath))
            {
                return loadedBooks;
            }

            string[] lines = File.ReadAllLines(filePath);
            foreach (string line in lines)
            {
                string[] parts = line.Split(';');
                if (parts.Length == 4)
                {
                    Book b = new Book();
                    b.Title = parts[0];
                    b.Author = parts[1];
                    b.Year = int.Parse(parts[2]);
                    b.Genre = parts[3];
                    loadedBooks.Add(b);
                }
            }
            return loadedBooks;
        }
    }
}
