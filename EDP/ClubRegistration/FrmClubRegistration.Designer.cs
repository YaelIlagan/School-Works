namespace ClubRegistration
{
    partial class FrmClubRegistration
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtStudentID = new TextBox();
            cbProgram = new ComboBox();
            btnRegister = new Button();
            dtgClubMembers = new DataGridView();
            panel1 = new Panel();
            label8 = new Label();
            label7 = new Label();
            cbGender = new ComboBox();
            txtAge = new TextBox();
            label6 = new Label();
            txtMiddleName = new TextBox();
            label5 = new Label();
            txtFirstName = new TextBox();
            label4 = new Label();
            txtLastName = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label9 = new Label();
            btnRefresh = new Button();
            panel2 = new Panel();
            btnUpdate = new Button();
            ((System.ComponentModel.ISupportInitialize)dtgClubMembers).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(9, 6);
            label1.Name = "label1";
            label1.Size = new Size(85, 20);
            label1.TabIndex = 0;
            label1.Text = "Student ID:";
            // 
            // txtStudentID
            // 
            txtStudentID.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtStudentID.Location = new Point(9, 29);
            txtStudentID.Name = "txtStudentID";
            txtStudentID.Size = new Size(236, 29);
            txtStudentID.TabIndex = 1;
            // 
            // cbProgram
            // 
            cbProgram.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbProgram.FormattingEnabled = true;
            cbProgram.Items.AddRange(new object[] { "\"BS Information Technology\",", "\"BS Computer Science\",", "\"BS Hospitality Management\",", "\"BS Business Administration\"" });
            cbProgram.Location = new Point(251, 29);
            cbProgram.Name = "cbProgram";
            cbProgram.Size = new Size(261, 29);
            cbProgram.TabIndex = 2;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.LimeGreen;
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegister.ForeColor = Color.White;
            btnRegister.Location = new Point(532, 8);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(101, 34);
            btnRegister.TabIndex = 3;
            btnRegister.Text = "Register";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // dtgClubMembers
            // 
            dtgClubMembers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgClubMembers.Location = new Point(6, 37);
            dtgClubMembers.Name = "dtgClubMembers";
            dtgClubMembers.ReadOnly = true;
            dtgClubMembers.Size = new Size(613, 196);
            dtgClubMembers.TabIndex = 4;
            // 
            // panel1
            // 
            panel1.BackColor = Color.WhiteSmoke;
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(cbGender);
            panel1.Controls.Add(txtAge);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(txtMiddleName);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(txtFirstName);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(txtLastName);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(txtStudentID);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(cbProgram);
            panel1.Location = new Point(8, 8);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(3);
            panel1.Size = new Size(518, 197);
            panel1.TabIndex = 5;
            // 
            // label8
            // 
            label8.BackColor = Color.Black;
            label8.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(6, 68);
            label8.Name = "label8";
            label8.Size = new Size(506, 1);
            label8.TabIndex = 13;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(177, 130);
            label7.Name = "label7";
            label7.Size = new Size(64, 20);
            label7.TabIndex = 11;
            label7.Text = "Gender:";
            // 
            // cbGender
            // 
            cbGender.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbGender.FormattingEnabled = true;
            cbGender.Items.AddRange(new object[] { "Male", "Female" });
            cbGender.Location = new Point(177, 153);
            cbGender.Name = "cbGender";
            cbGender.Size = new Size(162, 29);
            cbGender.TabIndex = 12;
            // 
            // txtAge
            // 
            txtAge.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAge.Location = new Point(9, 153);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(162, 29);
            txtAge.TabIndex = 10;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(9, 130);
            label6.Name = "label6";
            label6.Size = new Size(40, 20);
            label6.TabIndex = 9;
            label6.Text = "Age:";
            // 
            // txtMiddleName
            // 
            txtMiddleName.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMiddleName.Location = new Point(345, 97);
            txtMiddleName.Name = "txtMiddleName";
            txtMiddleName.Size = new Size(167, 29);
            txtMiddleName.TabIndex = 8;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(345, 74);
            label5.Name = "label5";
            label5.Size = new Size(106, 20);
            label5.TabIndex = 7;
            label5.Text = "Middle Name:";
            // 
            // txtFirstName
            // 
            txtFirstName.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFirstName.Location = new Point(177, 97);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(162, 29);
            txtFirstName.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(177, 74);
            label4.Name = "label4";
            label4.Size = new Size(87, 20);
            label4.TabIndex = 5;
            label4.Text = "First Name:";
            // 
            // txtLastName
            // 
            txtLastName.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLastName.Location = new Point(9, 97);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(162, 29);
            txtLastName.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(9, 74);
            label3.Name = "label3";
            label3.Size = new Size(84, 20);
            label3.TabIndex = 3;
            label3.Text = "Last Name:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(251, 6);
            label2.Name = "label2";
            label2.Size = new Size(73, 20);
            label2.TabIndex = 2;
            label2.Text = "Program:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(6, 5);
            label9.Name = "label9";
            label9.Size = new Size(207, 25);
            label9.TabIndex = 14;
            label9.Text = "List Of Club Members:";
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.LightGray;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRefresh.Location = new Point(533, 5);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(86, 27);
            btnRefresh.TabIndex = 15;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(dtgClubMembers);
            panel2.Controls.Add(btnRefresh);
            panel2.Controls.Add(label9);
            panel2.Location = new Point(8, 211);
            panel2.Name = "panel2";
            panel2.Padding = new Padding(3);
            panel2.Size = new Size(625, 239);
            panel2.TabIndex = 16;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.DodgerBlue;
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(532, 48);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(101, 34);
            btnUpdate.TabIndex = 17;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // FrmClubRegistration
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(641, 458);
            Controls.Add(btnUpdate);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(btnRegister);
            Name = "FrmClubRegistration";
            Padding = new Padding(5);
            Text = "FrmClubRegistration";
            Load += FrmClubRegistration_Load;
            ((System.ComponentModel.ISupportInitialize)dtgClubMembers).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private TextBox txtStudentID;
        private ComboBox cbProgram;
        private Button btnRegister;
        private DataGridView dtgClubMembers;
        private Panel panel1;
        private Label label2;
        private Label label8;
        private Label label7;
        private ComboBox cbGender;
        private TextBox txtAge;
        private Label label6;
        private TextBox txtMiddleName;
        private Label label5;
        private TextBox txtFirstName;
        private Label label4;
        private TextBox txtLastName;
        private Label label3;
        private Label label9;
        private Button btnRefresh;
        private Panel panel2;
        private Button btnUpdate;
    }
}
