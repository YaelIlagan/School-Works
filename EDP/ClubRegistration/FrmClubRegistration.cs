namespace ClubRegistration
{
    public partial class FrmClubRegistration : Form
    {

        private ClubRegistrationQuery clubRegistrationQuery;
        private int ID, Age, count;
        private string FirstName, MiddleName, LastName, Gender, Program;
        private long StudentId;

        public FrmClubRegistration()
        {
            InitializeComponent();
        }

        private void RefreshListOfClubMembers()
        {
            try
            {
                if (clubRegistrationQuery.DisplayList())
                {
                    dtgClubMembers.DataSource = clubRegistrationQuery.bindingSource;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to refresh the list.\n\nDetails: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FrmClubRegistration_Load(object sender, EventArgs e)
        {
            try
            {
                clubRegistrationQuery = new ClubRegistrationQuery();
                RefreshListOfClubMembers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("The form failed to load properly.\n\nDetails: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int RegistrationID()
        {
            count++;
            return count;
        }

        private void ClearFields()
        {
            txtStudentID.Clear();
            txtFirstName.Clear();
            txtMiddleName.Clear();
            txtLastName.Clear();
            txtAge.Clear();
            cbGender.SelectedIndex = -1;
            cbProgram.SelectedIndex = -1;
            txtStudentID.Focus();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                // Empty check
                if (string.IsNullOrWhiteSpace(txtStudentID.Text) ||
                    string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                    string.IsNullOrWhiteSpace(txtLastName.Text) ||
                    string.IsNullOrWhiteSpace(txtAge.Text))
                {
                    MessageBox.Show("Please fill in all required fields.", "Missing Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Student ID
                if (!long.TryParse(txtStudentID.Text.Trim(), out StudentId) || StudentId <= 0)
                {
                    MessageBox.Show("Student ID must be a valid positive number.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtStudentID.Focus();
                    return;
                }

                // Age range
                if (!int.TryParse(txtAge.Text.Trim(), out Age) || Age < 1 || Age > 120)
                {
                    MessageBox.Show("Age must be a valid number from 1 to 120.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtAge.Focus();
                    return;
                }

                // Combo check
                if (cbGender.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select a gender.", "Missing Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cbProgram.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select a program.", "Missing Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Save record
                ID = RegistrationID();
                FirstName = txtFirstName.Text.Trim();
                MiddleName = txtMiddleName.Text.Trim();
                LastName = txtLastName.Text.Trim();
                Gender = cbGender.Text;
                Program = cbProgram.Text;

                if (clubRegistrationQuery.RegisterStudent(ID, StudentId, FirstName, MiddleName, LastName, Age, Gender, Program))
                {
                    MessageBox.Show("Student registered successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                    RefreshListOfClubMembers();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An unexpected error occurred while registering.\n\nDetails: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshListOfClubMembers();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                FrmUpdateMember frmUpdateMember = new FrmUpdateMember();
                frmUpdateMember.ShowDialog();
                RefreshListOfClubMembers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open the update form.\n\nDetails: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
