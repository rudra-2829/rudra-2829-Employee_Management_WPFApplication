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
    /// Interaction logic for EditEmployeeWindow.xaml
    /// </summary>
    public partial class EditEmployeeWindow : Window
    {
        private Employee employee;
        public EditEmployeeWindow(Employee employee)
        {
            InitializeComponent();
            this.employee = employee;

            txtFirstName.Text = employee.EmployeeFirstName;
            txtLastName.Text = employee.EmployeeLastName;
            txtDepartment.Text = employee.Department;
            txtSalary.Text = employee.Salary.ToString();
        }

        private void btnSaveEdit_Click(object sender, RoutedEventArgs e)
        {
            employee.EmployeeFirstName = txtFirstName.Text;
            employee.EmployeeLastName = txtLastName.Text;
            employee.Department = txtDepartment.Text;
            employee.Salary = decimal.Parse(txtSalary.Text);

            EmployeeService employeeService = new EmployeeService();
            employeeService.UpdateEmployee(employee);

            this.DialogResult = true;
            this.Close();
        }

        private void btnCancelEdit_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}
