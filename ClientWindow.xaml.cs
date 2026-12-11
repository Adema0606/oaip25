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
        public partial class ClientWindow : Window
        {
            public ClientWindow(Client client)
            {
                InitializeComponent();
                // приветствие
                WelcomeText.Text = "Здравствуйте, " + client.Name + "!";
                LoadBooks();
            }

            // метод для загрузки списка книг
            private void LoadBooks()
            {
                BooksList.ItemsSource = null;
                BooksList.ItemsSource = BookRepository.Books; //книги из статического класса
            }

            // обработчик нажатия на кнопку
            private void Refresh_Click(object sender, RoutedEventArgs e)
            {
                LoadBooks(); // обновляем список
                MessageBox.Show("Ассортимент обновлен!");
            }
        }
    }
