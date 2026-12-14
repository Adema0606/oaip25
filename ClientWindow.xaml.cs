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
        private Client currentClient;

        public ClientWindow(Client client)
        {
            InitializeComponent();
            currentClient = client;
            WelcomeText.Text = "Здравствуйте, " + client.Name + "!";
            LoadBooks();
        }

        private void LoadBooks()
        {
            BooksList.ItemsSource = null;
            BooksList.ItemsSource = BookRepository.Books;
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            LoadBooks();
            MessageBox.Show("Ассортимент обновлен!");
        }

        private void ChangePassword_Click(object sender, RoutedEventArgs e)
        {
            string newPassword = Microsoft.VisualBasic.Interaction.InputBox("Введите новый пароль:", "Смена пароля", "");

            if (!string.IsNullOrWhiteSpace(newPassword))
            {
                currentClient.Password = newPassword;
                AccountRepository.SaveToFile();
                MessageBox.Show("Пароль успешно изменен!");
            }
        }
    }
}