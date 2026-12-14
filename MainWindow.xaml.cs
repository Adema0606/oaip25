using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Collections.Generic;
using oaip24.Models;

namespace oaip24
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            FillTestData();
        }

        private void FillTestData()
        {
            AccountRepository.LoadFromFile();

            if (AccountRepository.Accounts.Count == 0)
            {
                Client client = new Client();
                client.Login = "client";
                client.Password = "123";
                client.Name = "Полина Чельцова";
                AccountRepository.Accounts.Add(client);

                Employee employee = new Employee();
                employee.Login = "admin";
                employee.Password = "123";
                employee.Name = "Тажбалеева Адема";
                employee.Department = new Department();
                employee.Department.Title = "Библиотека";
                employee.Position = "Библиотекарь";
                AccountRepository.Accounts.Add(employee);

                AccountRepository.SaveToFile();
            }

            BookRepository.LoadFromFile();

            if (BookRepository.Books.Count == 0)
            {
                Book b1 = new Book { Title = "Война и мир", Author = "Л. Толстой", Year = 1869, Genre = "Роман" };
                Book b2 = new Book { Title = "Преступление и наказание", Author = "Ф. Достоевский", Year = 1866, Genre = "Роман" };
                Book b3 = new Book { Title = "Мастер и Маргарита", Author = "М. Булгаков", Year = 1967, Genre = "Роман" };

                BookRepository.Books.Add(b1);
                BookRepository.Books.Add(b2);
                BookRepository.Books.Add(b3);
                BookRepository.SaveToFile();
            }
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginBox.Text;
            string password = PasswordBox.Password;

            foreach (Account acc in AccountRepository.Accounts)
            {
                if (acc.Login == login && acc.Password == password)
                {
                    if (acc is Client)
                    {
                        ClientWindow cw = new ClientWindow((Client)acc);
                        cw.Show();
                        this.Close();
                        return;
                    }
                    if (acc is Employee)
                    {
                        EmployeeWindow ew = new EmployeeWindow((Employee)acc);
                        ew.Show();
                        this.Close();
                        return;
                    }
                }
            }
            MessageBox.Show("Неверный логин или пароль!");
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            RegisterWindow rw = new RegisterWindow();
            rw.ShowDialog();
        }
    }
}