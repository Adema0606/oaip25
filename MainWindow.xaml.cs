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
        private List<Account> accounts = new List<Account>(); //список всех аккаунтов те клиенты и сотрудники
        //public static List<Book> Books = new List<Book>();  // список книг общий  те доступен и другим окнам
        public MainWindow()
        {
            InitializeComponent();
            FillTestData();
        }
        private void FillTestData() // ??
        {
            //клиент
            Client client = new Client();
            client.Login = "client";
            client.Password = "123";
            client.Name = "Полина Чельцова";
            accounts.Add(client);
            //сотрудник
            Employee employee = new Employee();
            employee.Login = "admin";
            employee.Password = "123";
            employee.Name = "Тажбалеева Адема";
            employee.Department = new Department();
            employee.Department.Title = "Библиотека";
            employee.Position = "Библиотекарь";
            accounts.Add(employee);

            //книги
            Book b1 = new Book();
            b1.Title = "Война и мир";
            b1.Author = "Л. Толстой";
            b1.Year = 1869;
            b1.Genre = "Роман";
            BookRepository.Books.Add(b1);
            Book b2 = new Book();
            b2.Title = "Преступление и наказание";
            b2.Author = "Ф. Достоевский";
            b2.Year = 1866;
            b2.Genre = "Роман";
            BookRepository.Books.Add(b2);
            Book b3 = new Book();
            b3.Title = "Мастер и Маргорита";
            b3.Author = "M. Булгаков";
            b3.Year = 1967;
            b3.Genre = "Роман";
            BookRepository.Books.Add(b3);

        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            // берем текст 
            string login = LoginBox.Text;
            string password = PasswordBox.Password; 

            // перебираем всех пользователей
            foreach (Account acc in accounts)
            {
                // если логин и пароль совпали
                if (acc.Login == login && acc.Password == password)
                {
                    // если это клиент то открываем окно клиента
                    if (acc is Client)
                    {
                        ClientWindow cw = new ClientWindow((Client)acc);
                        cw.Show();
                        this.Close();
                        return;
                    }
                    // если это сотрудник то открываем окно сотрудника
                    if (acc is Employee)
                    {
                        EmployeeWindow ew = new EmployeeWindow((Employee)acc);
                        ew.Show();
                        this.Close();
                        return;
                    }
                }
            }

            // если не нашли то  показываем ошибку
            MessageBox.Show("Неверный логин или пароль!");
        }
    }


}