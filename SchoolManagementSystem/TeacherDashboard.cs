using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SchoolManagementSystem
{
    public partial class TeacherDashboard : Form
    {
        int teacherId;
        public TeacherDashboard(int loggedTeacherId)
        {
            InitializeComponent();

            teacherId = loggedTeacherId;
            LoadDashboardCounts();
        }
        private void LoadDashboardCounts()
        {
            using (SqlConnection con = Database.GetConnection())
            {
                con.Open();

                SqlCommand classCmd = new SqlCommand(
                    "SELECT COUNT(*) FROM TeacherClassAssignments WHERE TeacherID=@id", con);
                classCmd.Parameters.AddWithValue("@id", teacherId);

                int totalClasses = (int)classCmd.ExecuteScalar();
                lblTotalClasses.Text = totalClasses.ToString();

                SqlCommand studentCmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Students", con);

                int totalStudents = (int)studentCmd.ExecuteScalar();
                lblTotalStudents.Text = totalStudents.ToString();

                SqlCommand courseCmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Courses", con);

                int totalCourses = (int)courseCmd.ExecuteScalar();
                lblTotalCourses.Text = totalCourses.ToString();
            }
        }
        private void btnAllStudents_Click(object sender, EventArgs e)
        {
            AllStudents allstudents = new AllStudents(teacherId);
            allstudents.Show();
            this.Hide();
        }
        private void btnAllStudent_Click(object sender, EventArgs e)
        {
            AllStudents allstudents = new AllStudents(teacherId);
            allstudents.Show();
            this.Hide();
        }
        private void btnMarksManagement_Click(object sender, EventArgs e)
        {
            MarksManagement marksmanagement = new MarksManagement(teacherId);
            marksmanagement.Show();
            this.Hide();
        }
        private void btnMarksManagements_Click(object sender, EventArgs e)
        {
            MarksManagement marksmanagement = new MarksManagement(teacherId);
            marksmanagement.Show();
            this.Hide();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Login login = new Login();

            login.Show();

            this.Hide();
        }
        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
               "Are you sure you want to logout?",
               "Logout",
               MessageBoxButtons.YesNo,
               MessageBoxIcon.Question
           );

            if (result == DialogResult.Yes)
            {
                Login login = new Login();

                login.Show();

                this.Hide();
            }
        }

        private void btnClassSchedule_Click(object sender, EventArgs e)
        {
            ClassSchedule classschedule = new ClassSchedule(teacherId);
            classschedule.Show();
            this.Hide();
        }
    }
}