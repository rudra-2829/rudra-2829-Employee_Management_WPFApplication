using EmployeeManagement.Models;
using EmployeeManagement.Service;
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
using Microsoft.Data.SqlClient;

namespace EmployeeManagement.Screens
{
    /// <summary>
    /// Interaction logic for DeshboardWindow.xaml
    /// </summary>
    public partial class DeshboardWindow : Window
    {
        public DeshboardWindow()
        {
            InitializeComponent();
            LoadEmployees();
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }

        private void btnManageEmployee_Click(object sender, RoutedEventArgs e)
        {
            ManageEmployeeWindow manageEmployeeWindow = new ManageEmployeeWindow();
            manageEmployeeWindow.Show();
            this.Close();
        }

        private void LoadEmployees()
        {
            EmployeeService employeeService = new EmployeeService();

            List<Employee> employees = employeeService.GetEmployees();
            employeeData.ItemsSource = employees;
        }
    }
}