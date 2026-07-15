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
    /// Interaction logic for AddEmployeeWindow.xaml
    /// </summary>
    public partial class AddEmployeeWindow : Window
    {
        public AddEmployeeWindow()
        {
            InitializeComponent();
        }

        private void btnSaveAdd_Click(object sender, RoutedEventArgs e)
        {
            Employee employee = new Employee();
            employee.EmployeeFirstName = txtFirstName.Text;
            employee.EmployeeLastName = txtLastName.Text;
            employee.Department = txtDepartment.Text;
            employee.Salary = decimal.Parse(txtSalary.Text);

            EmployeeService employeeService = new EmployeeService();
            employeeService.AddEmployee(employee);

            this.DialogResult = true;
            this.Close();
        }

        private void btnCancelAdd_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}
