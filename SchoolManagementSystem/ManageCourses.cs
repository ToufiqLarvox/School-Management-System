using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace SchoolManagementSystem
{
    public partial class ManageCourses : Form
    {
        int selectedCourseID = 0;
        bool isLoading = false;

        public ManageCourses()
        {
            InitializeComponent();

            LoadClasses();
            LoadSubjects();
            LoadCourses();

            dataGridViewCourses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCourses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewCourses.ReadOnly = true;
            dataGridViewCourses.AllowUserToAddRows = false;

            cmbClass.SelectedIndexChanged += cmbClass_SelectedIndexChanged;
            cmbSubject.SelectedIndexChanged += cmbSubject_SelectedIndexChanged;
            dataGridViewCourses.CellClick += dataGridViewCourses_CellClick;

            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
        }

        private void LoadClasses()
        {
            cmbClass.Items.Clear();
            cmbClass.Items.AddRange(new string[]
            {
                "Class 1","Class 2","Class 3","Class 4","Class 5",
                "Class 6","Class 7","Class 8","Class 9","Class 10"
            });
        }

        private void LoadSubjects()
        {
            using (SqlConnection con = Database.GetConnection())
            {
                con.Open();

                string query = "SELECT DISTINCT Subject FROM Teachers";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbSubject.DataSource = dt;
                cmbSubject.DisplayMember = "Subject";
                cmbSubject.ValueMember = "Subject";
            }
        }

        private void LoadTeachers()
        {
            if (isLoading) return;

            if (cmbClass.Text == "" || cmbSubject.Text == "")
                return;

            using (SqlConnection con = Database.GetConnection())
            {
                con.Open();

                string query = @"
                SELECT DISTINCT t.TeacherID, t.FullName
                FROM Teachers t
                JOIN TeacherClassAssignments a ON t.TeacherID = a.TeacherID
                WHERE a.ClassName = @class
                AND t.Subject = @subject";

                SqlDataAdapter da = new SqlDataAdapter(query, con);

                da.SelectCommand.Parameters.AddWithValue("@class", cmbClass.Text);
                da.SelectCommand.Parameters.AddWithValue("@subject", cmbSubject.Text);

                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbTeacher.DataSource = dt;
                cmbTeacher.DisplayMember = "FullName";
                cmbTeacher.ValueMember = "TeacherID";
            }
        }

        private void LoadCourses()
        {
            using (SqlConnection con = Database.GetConnection())
            {
                con.Open();

                string query = @"
                SELECT 
                    c.CourseID,
                    c.Class,
                    c.Subject,
                    t.FullName AS Teacher,
                    c.TimeSlot
                FROM Courses c
                JOIN Teachers t ON c.TeacherID = t.TeacherID";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridViewCourses.DataSource = dt;

                if (dataGridViewCourses.Columns["CourseID"] != null)
                    dataGridViewCourses.Columns["CourseID"].Visible = false;
            }
        }

        private void cmbClass_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadTeachers();
        }

        private void cmbSubject_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadTeachers();
        }

        private void dataGridViewCourses_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            isLoading = true;

            DataGridViewRow row = dataGridViewCourses.Rows[e.RowIndex];

            selectedCourseID = Convert.ToInt32(row.Cells["CourseID"].Value);
            cmbClass.Text = row.Cells["Class"].Value.ToString();
            cmbSubject.Text = row.Cells["Subject"].Value.ToString();
            cmbTime.Text = row.Cells["TimeSlot"].Value.ToString();

            isLoading = false;

            LoadTeachers();
            cmbTeacher.Text = row.Cells["Teacher"].Value.ToString();

            btnAdd.Enabled = false;
            btnUpdate.Enabled = true;
            btnDelete.Enabled = true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (selectedCourseID != 0)
            {
                MessageBox.Show("Course already selected. Use Update.");
                return;
            }

            if (cmbClass.Text == "" ||
                cmbSubject.Text == "" ||
                cmbTeacher.Text == "" ||
                cmbTime.Text == "")
            {
                MessageBox.Show("Please fill all fields!");
                return;
            }

            using (SqlConnection con = Database.GetConnection())
            {
                con.Open();

                string query = @"
                INSERT INTO Courses (Class, Subject, TeacherID, TimeSlot)
                VALUES (@class, @subject, @teacher, @time)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@class", cmbClass.Text);
                cmd.Parameters.AddWithValue("@subject", cmbSubject.Text);
                cmd.Parameters.AddWithValue("@teacher", cmbTeacher.SelectedValue);
                cmd.Parameters.AddWithValue("@time", cmbTime.Text);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Course Added Successfully!");
            LoadCourses();
            ClearFields();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedCourseID == 0)
            {
                MessageBox.Show("Please select a course!");
                return;
            }

            using (SqlConnection con = Database.GetConnection())
            {
                con.Open();

                string query = @"
                UPDATE Courses
                SET Class=@class, Subject=@subject, TeacherID=@teacher, TimeSlot=@time
                WHERE CourseID=@id";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@class", cmbClass.Text);
                cmd.Parameters.AddWithValue("@subject", cmbSubject.Text);
                cmd.Parameters.AddWithValue("@teacher", cmbTeacher.SelectedValue);
                cmd.Parameters.AddWithValue("@time", cmbTime.Text);
                cmd.Parameters.AddWithValue("@id", selectedCourseID);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Course Updated Successfully!");
            LoadCourses();
            ClearFields();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedCourseID == 0)
            {
                MessageBox.Show("Please select a course!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete?",
                "Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result != DialogResult.Yes) return;

            using (SqlConnection con = Database.GetConnection())
            {
                con.Open();

                string query = "DELETE FROM Courses WHERE CourseID=@id";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", selectedCourseID);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Course Deleted Successfully!");
            LoadCourses();
            ClearFields();
        }

        private void ClearFields()
        {
            cmbClass.SelectedIndex = -1;
            cmbSubject.SelectedIndex = -1;
            cmbTeacher.DataSource = null;
            cmbTime.SelectedIndex = -1;
            selectedCourseID = 0;
            btnAdd.Enabled = true;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            new AdminDashboard().Show();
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

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
    }
}