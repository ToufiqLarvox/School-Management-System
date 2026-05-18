using Microsoft.Data.SqlClient;
using System;
using System.Windows.Forms;

namespace SchoolManagementSystem
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private int GetTeacherId(int userId)
        {
            try
            {
                using (SqlConnection con = Database.GetConnection())
                {
                    if (con == null) return 0;
                    con.Open();

                    string query = "SELECT TeacherID FROM Teachers WHERE UserID=@uid";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@uid", userId);
                        object result = cmd.ExecuteScalar();

                        if (result == null)
                            return 0;

                        return Convert.ToInt32(result);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error retrieving teacher ID: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
        }

        private int GetStudentId(int userId)
        {
            try
            {
                using (SqlConnection con = Database.GetConnection())
                {
                    if (con == null) return 0;
                    con.Open();
                    string query = "SELECT StudentID FROM Students WHERE UserID=@uid";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@uid", userId);
                        object result = cmd.ExecuteScalar();
                        if (result == null)
                            return 0;
                        return Convert.ToInt32(result);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error retrieving student ID: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    MessageBox.Show("Please enter username and password!", "Validation Error");
                    return;
                }

                using (SqlConnection con = Database.GetConnection())
                {
                    if (con == null) return;
                    con.Open();

                    string hashedPassword = PasswordUtils.HashPassword(txtPassword.Text);
                    string query = @"
                    SELECT UserID, Role 
                    FROM Users 
                    WHERE Username=@u AND Password=@p";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@u", txtUsername.Text);
                        cmd.Parameters.AddWithValue("@p", hashedPassword);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int userId = Convert.ToInt32(reader["UserID"]);
                                string role = reader["Role"].ToString();

                                reader.Close();
                                
                                if (role == "Admin")
                                {
                                    new AdminDashboard().Show();
                                }
                                else if (role == "Teacher")
                                {
                                    int teacherId = GetTeacherId(userId);
                                    new TeacherDashboard(teacherId).Show();
                                }
                                else if (role == "Student")
                                {
                                    int studentId = GetStudentId(userId);
                                    new StudentDashboard(studentId).Show();
                                }

                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("Invalid Username or Password!", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Login error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lblTeacherRegistration_Click(object sender, EventArgs e)
        {
            try
            {
                TeacherRegistration teacherregistration = new TeacherRegistration();
                WindowManager.OpenForm(this, teacherregistration);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening registration form: {ex.Message}", "Error");
            }
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (chkShowPassword.Checked)
            {
                txtPassword.PasswordChar = '\0';
            }
            else
            {
                txtPassword.PasswordChar = '*';
            }
        }
    }
}