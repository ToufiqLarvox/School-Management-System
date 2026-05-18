using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace SchoolManagementSystem
{
    public partial class ManageTeachers : Form
    {
        int selectedTeacherId = -1;
        bool hasClass = false;

        public ManageTeachers()
        {
            InitializeComponent();

            dataGridViewTeachers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewTeachers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewTeachers.ReadOnly = true;
            dataGridViewTeachers.AllowUserToAddRows = false;

            dataGridViewTeachers.CellClick += dataGridViewTeachers_CellClick;

            LoadTeachers();

            btnAdd.Enabled = false;
            btnUpdate.Enabled = false;
        }

        private void LoadTeachers()
        {
            using (SqlConnection con = Database.GetConnection())
            {
                con.Open();

                string query = @"
                SELECT TeacherID, UserID, FullName, Email, Phone, Gender, DateOfBirth, Subject, Degree, Experience
                FROM Teachers";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridViewTeachers.DataSource = dt;

                dataGridViewTeachers.ClearSelection();
                selectedTeacherId = -1;
                hasClass = false;

                btnAdd.Enabled = false;
                btnUpdate.Enabled = false;
            }
        }

        private void dataGridViewTeachers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dataGridViewTeachers.Rows[e.RowIndex];

            selectedTeacherId = Convert.ToInt32(row.Cells["TeacherID"].Value);

            txtFullName.Text = row.Cells["FullName"].Value.ToString();
            txtEmail.Text = row.Cells["Email"].Value.ToString();
            txtPhone.Text = row.Cells["Phone"].Value.ToString();
            cmbGender.Text = row.Cells["Gender"].Value.ToString();
            dtpDateOfBirth.Value = Convert.ToDateTime(row.Cells["DateOfBirth"].Value);
            cmbSubject.Text = row.Cells["Subject"].Value.ToString();
            cmbDegree.Text = row.Cells["Degree"].Value.ToString();
            cmbExperience.Text = row.Cells["Experience"].Value.ToString();

            LoadTeacherClasses();
        }

        private void LoadTeacherClasses()
        {
            using (SqlConnection con = Database.GetConnection())
            {
                con.Open();

                string query = "SELECT ClassName FROM TeacherClassAssignments WHERE TeacherID=@id";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", selectedTeacherId);

                SqlDataReader reader = cmd.ExecuteReader();

                for (int i = 0; i < chkAssignedClass.Items.Count; i++)
                    chkAssignedClass.SetItemChecked(i, false);

                hasClass = false;

                while (reader.Read())
                {
                    hasClass = true;

                    string cls = reader["ClassName"].ToString();

                    for (int i = 0; i < chkAssignedClass.Items.Count; i++)
                    {
                        if (chkAssignedClass.Items[i].ToString() == cls)
                            chkAssignedClass.SetItemChecked(i, true);
                    }
                }

                UpdateButtons();
            }
        }

        private void UpdateButtons()
        {
            if (selectedTeacherId == -1)
            {
                btnAdd.Enabled = false;
                btnUpdate.Enabled = false;
                return;
            }

            if (hasClass)
            {
                btnAdd.Enabled = false;
                btnUpdate.Enabled = true;
            }
            else
            {
                btnAdd.Enabled = true;
                btnUpdate.Enabled = false;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (selectedTeacherId == -1) return;

            using (SqlConnection con = Database.GetConnection())
            {
                con.Open();

                foreach (var item in chkAssignedClass.CheckedItems)
                {
                    string cls = item.ToString();

                    string check = "SELECT COUNT(*) FROM TeacherClassAssignments WHERE TeacherID=@id AND ClassName=@c";
                    SqlCommand c = new SqlCommand(check, con);
                    c.Parameters.AddWithValue("@id", selectedTeacherId);
                    c.Parameters.AddWithValue("@c", cls);

                    if (Convert.ToInt32(c.ExecuteScalar()) == 0)
                    {
                        string insert = "INSERT INTO TeacherClassAssignments VALUES (@id,@c)";
                        SqlCommand cmd = new SqlCommand(insert, con);
                        cmd.Parameters.AddWithValue("@id", selectedTeacherId);
                        cmd.Parameters.AddWithValue("@c", cls);
                        cmd.ExecuteNonQuery();
                    }
                }
            }

            MessageBox.Show("Classes assigned!");
            LoadTeacherClasses();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedTeacherId == -1) return;

            using (SqlConnection con = Database.GetConnection())
            {
                con.Open();

                string query = @"
                UPDATE Teachers SET 
                FullName=@n, Email=@e, Phone=@p, Gender=@g, DateOfBirth=@d,
                Subject=@s, Degree=@dg, Experience=@ex
                WHERE TeacherID=@id";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@n", txtFullName.Text);
                cmd.Parameters.AddWithValue("@e", txtEmail.Text);
                cmd.Parameters.AddWithValue("@p", txtPhone.Text);
                cmd.Parameters.AddWithValue("@g", cmbGender.Text);
                cmd.Parameters.AddWithValue("@d", dtpDateOfBirth.Value);
                cmd.Parameters.AddWithValue("@s", cmbSubject.Text);
                cmd.Parameters.AddWithValue("@dg", cmbDegree.Text);
                cmd.Parameters.AddWithValue("@ex", cmbExperience.Text);
                cmd.Parameters.AddWithValue("@id", selectedTeacherId);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Updated!");
            LoadTeachers();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedTeacherId == -1) return;

            using (SqlConnection con = Database.GetConnection())
            {
                con.Open();
                SqlTransaction tr = con.BeginTransaction();

                try
                {
                    SqlCommand c1 = new SqlCommand("DELETE FROM TeacherClassAssignments WHERE TeacherID=@id", con, tr);
                    c1.Parameters.AddWithValue("@id", selectedTeacherId);
                    c1.ExecuteNonQuery();

                    SqlCommand c2 = new SqlCommand("DELETE FROM Teachers WHERE TeacherID=@id", con, tr);
                    c2.Parameters.AddWithValue("@id", selectedTeacherId);
                    c2.ExecuteNonQuery();

                    tr.Commit();
                }
                catch
                {
                    tr.Rollback();
                }
            }

            MessageBox.Show("Deleted!");
            LoadTeachers();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            selectedTeacherId = -1;
            hasClass = false;

            txtFullName.Clear();
            txtEmail.Clear();
            txtPhone.Clear();

            cmbGender.SelectedIndex = -1;
            cmbSubject.SelectedIndex = -1;
            cmbDegree.SelectedIndex = -1;
            cmbExperience.SelectedIndex = -1;

            for (int i = 0; i < chkAssignedClass.Items.Count; i++)
                chkAssignedClass.SetItemChecked(i, false);

            btnAdd.Enabled = false;
            btnUpdate.Enabled = false;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            new AdminDashboard().Show();
            this.Hide();
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to logout?", "Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                new Login().Show();
                this.Hide();
            }
        }
        private void Search_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = Database.GetConnection())
            {
                con.Open();

                string query = @"
        SELECT TeacherID, UserID, FullName, Email, Phone, Gender, DateOfBirth, Subject, Degree, Experience
        FROM Teachers
        WHERE FullName LIKE @name OR Subject LIKE @name";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.SelectCommand.Parameters.AddWithValue("@name", "%" + txtSearch.Text.Trim() + "%");

                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridViewTeachers.DataSource = dt;
            }
        }
    }
}