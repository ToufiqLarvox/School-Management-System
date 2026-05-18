using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;

namespace SchoolManagementSystem
{
    internal class Database
    {
        public static string ConnString =
           @"Data Source=(localdb)\MSSQLLocalDB;
              Initial Catalog=SchoolManagementSystem;
              Integrated Security=True";

        public static SqlConnection GetConnection()
        {
            try
            {
                SqlConnection connection = new SqlConnection(ConnString);
                return connection;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database connection error: {ex.Message}", "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public static bool TestConnection()
        {
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    if (con == null) return false;
                    con.Open();
                    con.Close();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
