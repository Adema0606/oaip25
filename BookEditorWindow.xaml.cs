using oaip24.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace oaip24
{
    public partial class BookEditorWindow : Window
    {
        public BookEditorWindow()
        {
            InitializeComponent();
            RefreshGrid();
        }

        private void RefreshGrid() // метод для обновления таблицы на экране
        {
            BooksGrid.ItemsSource = null;
            BooksGrid.ItemsSource = BookRepository.Books;
        }

        private void AddButton_Click(object sender, RoutedEventArgs e) // добавление новой книги
        {
            if (string.IsNullOrWhiteSpace(TitleBox.Text) || string.IsNullOrWhiteSpace(AuthorBox.Text)) // проверяем, что поля не пустые
            {
                MessageBox.Show("Заполните название и автора!");
                return;
            }
            int year = 0;
            int.TryParse(YearBox.Text, out year); // переводим текст в число
            Book newBook = new Book
            {
                Title = TitleBox.Text,
                Author = AuthorBox.Text,
                Year = year,
                Genre = GenreBox.Text
            };

            BookRepository.Books.Add(newBook); // добавляем в общий список
            RefreshGrid(); // обновляем таблицу
            ClearFields(); // очищаем поля
            BookRepository.SaveToFile(); // сохраняем изменения в файл
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e) // сохранение изменений выбранной книги
        {
            // получаем книгу, которую выбрали в таблице
            Book selectedBook = BooksGrid.SelectedItem as Book;
            if (selectedBook == null)
            {
                MessageBox.Show("Выберите книгу из таблицы для изменения!");
                return;
            }
            int year = 0;
            int.TryParse(YearBox.Text, out year);
            // меняем данные книги
            selectedBook.Title = TitleBox.Text;
            selectedBook.Author = AuthorBox.Text;
            selectedBook.Year = year;
            selectedBook.Genre = GenreBox.Text;

            RefreshGrid();
            BookRepository.SaveToFile(); // сохраняем изменения в файл
            MessageBox.Show("Книга обновлена!");
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e) // удаление выбранной книги
        {
            Book selectedBook = BooksGrid.SelectedItem as Book;
            if (selectedBook == null)
            {
                MessageBox.Show("Выберите книгу для удаления!");
                return;
            }
            BookRepository.Books.Remove(selectedBook); // удаляем из списка
            RefreshGrid();
            BookRepository.SaveToFile(); // сохраняем изменения в файл
        }

        private void ClearFields() // очистка текстовых полей
        {
            TitleBox.Clear();
            AuthorBox.Clear();
            YearBox.Clear();
            GenreBox.Clear();
        }
    }
}