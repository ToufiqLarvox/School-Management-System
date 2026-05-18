using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace SchoolManagementSystem
{
    public partial class StudentDashboard : Form
    {
        int studentId;

        public StudentDashboard(int loggedStudentId)
        {
            InitializeComponent();
            studentId = loggedStudentId;

            LoadDashboard();
        }

        private void LoadDashboard()
        {
            using (SqlConnection con = Database.GetConnection())
            {
                con.Open();

                string query = @"
                SELECT 
                    s.FullName,
                    s.Class,
                    m.Subject,
                    m.Mid,
                    m.Final,
                    m.Overall
                FROM Students s
                INNER JOIN Marks m 
                    ON s.StudentID = m.StudentID
                WHERE s.StudentID = @id";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", studentId);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridViewStudent.DataSource = dt;

                dataGridViewStudent.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridViewStudent.ReadOnly = true;
                dataGridViewStudent.AllowUserToAddRows = false;
                dataGridViewStudent.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            }
        }
    }
}