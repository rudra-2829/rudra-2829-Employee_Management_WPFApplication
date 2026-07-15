using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using System.Configuration;
using EmployeeManagement.Models;

namespace EmployeeManagement.Service
{
    public class DatabaseHelper
    {
        private static string connectionString = @"Server=(localdb)\MSSQLLocalDB;
                                                    Database=EmployeeDB;
                                                    Trusted_Connection=True;
                                                    TrustServerCertificate=True";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
