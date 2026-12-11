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
        public EmployeeWindow(Employee employee)
        {
            InitializeComponent();


            WelcomeText.Text = "Сотрудник: " + employee.Name + "  и Отдел: " + employee.Department.Title;


            BooksGrid.ItemsSource = BookRepository.Books;
        }
        private void ManageBooks_Click(object sender, RoutedEventArgs e)
        {
            BookEditorWindow editor = new BookEditorWindow();
            editor.ShowDialog(); // открываем окно редактирования
        }
    }
}



