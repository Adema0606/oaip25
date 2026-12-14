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
    public partial class EmployeeWindow : Window
    {
        private Employee currentEmployee;

        public EmployeeWindow(Employee employee)
        {
            InitializeComponent();
            currentEmployee = employee;
            WelcomeText.Text = "Сотрудник: " + employee.Name + " | Отдел: " + employee.Department.Title;
            BooksGrid.ItemsSource = BookRepository.Books;
        }

        private void ManageBooks_Click(object sender, RoutedEventArgs e)
        {
            BookEditorWindow editor = new BookEditorWindow();
            editor.ShowDialog();
            BooksGrid.ItemsSource = null;
            BooksGrid.ItemsSource = BookRepository.Books;
        }

        private void ChangePassword_Click(object sender, RoutedEventArgs e)
        {
            string newPassword = Microsoft.VisualBasic.Interaction.InputBox("Введите новый пароль:", "Смена пароля", "");

            if (!string.IsNullOrWhiteSpace(newPassword))
            {
                currentEmployee.Password = newPassword;
                AccountRepository.SaveToFile();
                MessageBox.Show("Пароль успешно изменен!");
            }
        }
    }
}