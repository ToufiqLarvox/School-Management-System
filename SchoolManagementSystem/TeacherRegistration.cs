using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace SchoolManagementSystem
{
    public partial class TeacherRegistration : Form
    {
        public TeacherRegistration()
        {
            InitializeComponent();
        }

        private bool IsValidName(string name)
        {
            return System.Text.RegularExpressions.Regex.IsMatch(name, @"^[a-zA-Z\s]+$");
        }

        private bool IsValidPhone(string phone)
        {
            return System.Text.RegularExpressions.Regex.IsMatch(phone, @"^\d{11}$");
        }

        private bool IsValidEmail(string email)
        {
            return System.Text.RegularExpressions.Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }
        private void btnSignUp_Click(object sender, EventArgs e)
        {
            try
            {
                // Empty validation
                if (txtFullName.Text == "" ||
                    txtUsername.Text == "" ||
                    txtPassword.Text == "" ||
                    txtConfirmPassword.Text == "")
                {
                    MessageBox.Show("Please fill all fields!");
                    return;
                }

                // ComboBox validation
                if (cmbGender.SelectedIndex == -1 ||
                    cmbSubject.SelectedIndex == -1 ||
                    cmbDegree.SelectedIndex == -1 ||
                    cmbExperience.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select all dropdown fields!");
                    return;
                }

                // Name validation
                if (!IsValidName(txtFullName.Text))
                {
                    MessageBox.Show("Name must contain only letters!");
                    return;
                }

                // Phone validation
                if (!IsValidPhone(txtPhone.Text))
                {
                    MessageBox.Show("Phone must be number and exactly 11 digits!");
                    return;
                }

                // Email validation
                if (!IsValidEmail(txtEmail.Text))
                {
                    MessageBox.Show("Invalid email format!");
                    return;
                }

                // Password match
                if (txtPassword.Text != txtConfirmPassword.Text)
                {
                    MessageBox.Show("Passwords do not match!");
                    return;
                }

                using (SqlConnection con = Database.GetConnection())
                {
                    if (con == null) return;
                    con.Open();

                    // Check username exists
                    string checkQuery = "SELECT COUNT(*) FROM Users WHERE Username=@u";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                    {
                        checkCmd.Parameters.AddWithValue("@u", txtUsername.Text);
                        int exists = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (exists > 0)
                        {
                            MessageBox.Show("Username already taken!");
                            return;
                        }
                    }

                    // Hash password
                    string hashedPassword = PasswordUtils.HashPassword(txtPassword.Text);

                    // Insert into Users
                    string userQuery = @"
                    INSERT INTO Users (Username, Password, Role)
                    VALUES (@u, @p, 'Teacher');
                    SELECT SCOPE_IDENTITY();";

                    int newUserID = 0;
                    using (SqlCommand userCmd = new SqlCommand(userQuery, con))
                    {
                        userCmd.Parameters.AddWithValue("@u", txtUsername.Text);
                        userCmd.Parameters.AddWithValue("@p", hashedPassword);
                        newUserID = Convert.ToInt32(userCmd.ExecuteScalar());
                    }

                    // Insert into Teachers
                    string teacherQuery = @"
                    INSERT INTO Teachers
                    (FullName, Email, Phone, Gender, DateOfBirth,
                     Subject, Designation, Experience, UserID)
                    VALUES
                    (@name, @email, @phone, @gender, @dob,
                     @subject, @designation, @experience, @uid)";

                    using (SqlCommand teacherCmd = new SqlCommand(teacherQuery, con))
                    {
                        teacherCmd.Parameters.AddWithValue("@name", txtFullName.Text);
                        teacherCmd.Parameters.AddWithValue("@email", txtEmail.Text);
                        teacherCmd.Parameters.AddWithValue("@phone", txtPhone.Text);
                        teacherCmd.Parameters.AddWithValue("@gender", cmbGender.Text);
                        teacherCmd.Parameters.AddWithValue("@dob", dtpDateOfBirth.Value);
                        teacherCmd.Parameters.AddWithValue("@subject", cmbSubject.Text);
                        teacherCmd.Parameters.AddWithValue("@designation", cmbDegree.Text);
                        teacherCmd.Parameters.AddWithValue("@experience", cmbExperience.Text);
                        teacherCmd.Parameters.AddWithValue("@uid", newUserID);

                        teacherCmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Teacher Registered Successfully!");
                    WindowManager.OpenForm(this, new Login());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during registration: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            try
            {
                WindowManager.OpenForm(this, new Login());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error");
            }
        }
    }
}