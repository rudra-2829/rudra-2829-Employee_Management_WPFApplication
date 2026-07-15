using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmployeeManagement.Models;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;

namespace EmployeeManagement.Service
{
    public class EmployeeService
    {
        public List<Employee> GetEmployees()
        {
            List<Employee> employees = new List<Employee>();

            string query = "SELECT * FROM Employees";

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                SqlCommand command = new SqlCommand(query, connection);

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    Employee employee = new Employee();

                    employee.EmployeeId = Convert.ToInt32(reader["EmployeeId"]);
                    employee.EmployeeFirstName = reader["EmployeeFirstName"].ToString();
                    employee.EmployeeLastName = reader["EmployeeLastName"].ToString();
                    employee.Department = reader["Department"].ToString();
                    employee.Salary = Convert.ToDecimal(reader["Salary"]);

                    employees.Add(employee);
                }
            }

            return employees;
        }
        public void DeleteEmployee(int employeeId)
        {
            string query = "DELETE FROM Employees WHERE EmployeeId = @EmployeeId";
            using (SqlConnection connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@EmployeeId", employeeId);
                command.ExecuteNonQuery();
            }
        }
        public void UpdateEmployee(Employee employee)
        {
            string query =
                @"UPDATE Employees
          SET Department = @Department,
              Salary = @Salary
          WHERE EmployeeId = @EmployeeId";

            using (SqlConnection connection =
                   DatabaseHelper.GetConnection())
            {
                connection.Open();

                SqlCommand command =
                    new SqlCommand(query, connection);

                command.Parameters.AddWithValue(
                    "@Department",
                    employee.Department);

                command.Parameters.AddWithValue(
                    "@Salary",
                    employee.Salary);

                command.ExecuteNonQuery();
            }
        }
        public void AddEmployee(Employee employee)
        {
            string query =
                @"INSERT INTO Employees (EmployeeFirstName, EmployeeLastName, Department, Salary)
          VALUES (@EmployeeFirstName, @EmployeeLastName, @Department, @Salary)";
            using (SqlConnection connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@EmployeeFirstName", employee.EmployeeFirstName);
                command.Parameters.AddWithValue("@EmployeeLastName", employee.EmployeeLastName);
                command.Parameters.AddWithValue("@Department", employee.Department);
                command.Parameters.AddWithValue("@Salary", employee.Salary);
                command.ExecuteNonQuery();
            }
        }
    }
}
