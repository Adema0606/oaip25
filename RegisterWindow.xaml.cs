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
using oaip24.Models;

namespace oaip24
{
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginBox.Text;
            string password = PasswordBox.Password;
            string name = NameBox.Text;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Заполните логин и пароль!");
                return;
            }

            foreach (Account acc in AccountRepository.Accounts)
            {
                if (acc.Login == login)
                {
                    MessageBox.Show("Такой логин уже занят!");
                    return;
                }
            }

            Client newClient = new Client();
            newClient.Login = login;
            newClient.Password = password;
            newClient.Name = name;

            AccountRepository.Accounts.Add(newClient);
            AccountRepository.SaveToFile();

            MessageBox.Show("Регистрация прошла успешно!");
            this.Close();
        }
    }
}