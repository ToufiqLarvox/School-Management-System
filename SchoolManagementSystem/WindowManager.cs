using System.Windows.Forms;

namespace SchoolManagementSystem
{
    public static class WindowManager
    {
        public static void OpenForm(Form currentForm, Form newForm)
        {
            try
            {
                newForm.Show();
                currentForm.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening form: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static void ReturnToPreviousForm(Form currentForm, Form previousForm)
        {
            try
            {
                previousForm.Show();
                currentForm.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error returning to previous form: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static void LogOut(Form currentForm)
        {
            try
            {
                new Login().Show();
                currentForm.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error logging out: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
