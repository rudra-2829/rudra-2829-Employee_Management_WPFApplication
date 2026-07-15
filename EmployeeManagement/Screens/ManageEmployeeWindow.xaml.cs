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
using EmployeeManagement.Models;
using EmployeeManagement.Service;


namespace EmployeeManagement.Screens
{
    /// <summary>
    /// Interaction logic for ManageEmployeeWindow.xaml
    /// </summary>
    public partial class ManageEmployeeWindow : Window
    {
        public ManageEmployeeWindow()
        {
            InitializeComponent();
            LoadEmployees();
        }

        private void LoadEmployees()
        {
            EmployeeService employeeService = new EmployeeService();
            List<Employee> employees = employeeService.GetEmployees();
            employeeData.ItemsSource = employees;
        }
        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            DeshboardWindow deshboardWindow = new DeshboardWindow();
            deshboardWindow.Show();
            this.Close();
        }
        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            AddEmployeeWindow addEmployeeWindow = new AddEmployeeWindow();
            addEmployeeWindow.ShowDialog();
            LoadEmployees();
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            Employee selectedEmployee = employeeData.SelectedItem as Employee;
            if (selectedEmployee == null)
            {
                MessageBox.Show("Please select an employee to delete.");
                return;
            }

            MessageBoxResult result = MessageBox.Show("Are you sure you want to delete this employee?", "Delete Employee", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                EmployeeService employeeService = new EmployeeService();
                employeeService.DeleteEmployee(selectedEmployee.EmployeeId);
                LoadEmployees();
                MessageBox.Show("Employee deleted successfully.");
            }
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
           Employee selectedEmployee = employeeData.SelectedItem as Employee;
            if (selectedEmployee == null)
            {
                MessageBox.Show("Please select an employee to edit.");
                return;
            }
            EditEmployeeWindow window = new EditEmployeeWindow(selectedEmployee);

            window.ShowDialog();
            LoadEmployees();
        }
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            
        }
    }
}