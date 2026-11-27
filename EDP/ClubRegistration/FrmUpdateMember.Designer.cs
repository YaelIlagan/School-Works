namespace ClubRegistration
{
    partial class FrmUpdateMember
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label2 = new Label();
            label1 = new Label();
            cbStudentID = new ComboBox();
            label7 = new Label();
            txtAge = new TextBox();
            label6 = new Label();
            txtMiddleName = new TextBox();
            label5 = new Label();
            txtFirstName = new TextBox();
            label4 = new Label();
            txtLastName = new TextBox();
            label3 = new Label();
            cbGender = new ComboBox();
            cbProgram = new ComboBox();
            button1 = new Button();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 352);
            label2.Name = "label2";
            label2.Size = new Size(73, 20);
            label2.TabIndex = 5;
            label2.Text = "Program:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(85, 20);
            label1.TabIndex = 3;
            label1.Text = "Student ID:";
            // 
            // cbStudentID
            // 
            cbStudentID.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbStudentID.FormattingEnabled = true;
            cbStudentID.Location = new Point(12, 32);
            cbStudentID.Name = "cbStudentID";
            cbStudentID.Size = new Size(276, 29);
            cbStudentID.TabIndex = 6;
            cbStudentID.SelectedIndexChanged += cmbStudentId_SelectedIndexChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(12, 297);
            label7.Name = "label7";
            label7.Size = new Size(64, 20);
            label7.TabIndex = 21;
            label7.Text = "Gender:";
            // 
            // txtAge
            // 
            txtAge.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAge.Location = new Point(12, 263);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(276, 29);
            txtAge.TabIndex = 20;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(12, 240);
            label6.Name = "label6";
            label6.Size = new Size(40, 20);
            label6.TabIndex = 19;
            label6.Text = "Age:";
            // 
            // txtMiddleName
            // 
            txtMiddleName.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMiddleName.Location = new Point(12, 202);
            txtMiddleName.Name = "txtMiddleName";
            txtMiddleName.Size = new Size(276, 29);
            txtMiddleName.TabIndex = 18;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(12, 179);
            label5.Name = "label5";
            label5.Size = new Size(106, 20);
            label5.TabIndex = 17;
            label5.Text = "Middle Name:";
            // 
            // txtFirstName
            // 
            txtFirstName.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFirstName.Location = new Point(12, 147);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(276, 29);
            txtFirstName.TabIndex = 16;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(12, 124);
            label4.Name = "label4";
            label4.Size = new Size(87, 20);
            label4.TabIndex = 15;
            label4.Text = "First Name:";
            // 
            // txtLastName
            // 
            txtLastName.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLastName.Location = new Point(12, 92);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(276, 29);
            txtLastName.TabIndex = 14;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(12, 69);
            label3.Name = "label3";
            label3.Size = new Size(84, 20);
            label3.TabIndex = 13;
            label3.Text = "Last Name:";
            // 
            // cbGender
            // 
            cbGender.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbGender.FormattingEnabled = true;
            cbGender.Location = new Point(12, 320);
            cbGender.Name = "cbGender";
            cbGender.Size = new Size(276, 29);
            cbGender.TabIndex = 22;
            // 
            // cbProgram
            // 
            cbProgram.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbProgram.FormattingEnabled = true;
            cbProgram.Location = new Point(12, 375);
            cbProgram.Name = "cbProgram";
            cbProgram.Size = new Size(276, 29);
            cbProgram.TabIndex = 23;
            // 
            // button1
            // 
            button1.BackColor = Color.DodgerBlue;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.Location = new Point(88, 416);
            button1.Name = "button1";
            button1.Size = new Size(124, 32);
            button1.TabIndex = 24;
            button1.Text = "Confirm";
            button1.UseVisualStyleBackColor = false;
            button1.Click += btnConfirm_Click;
            // 
            // FrmUpdateMember
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(300, 459);
            Controls.Add(button1);
            Controls.Add(cbProgram);
            Controls.Add(label7);
            Controls.Add(cbGender);
            Controls.Add(txtAge);
            Controls.Add(label6);
            Controls.Add(txtMiddleName);
            Controls.Add(label5);
            Controls.Add(txtFirstName);
            Controls.Add(label4);
            Controls.Add(txtLastName);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cbStudentID);
            Name = "FrmUpdateMember";
            Text = "FrmUpdateMember";
            Load += FrmUpdateMember_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label2;
        private Label label1;
        private ComboBox cbStudentID;
        private Label label7;
        private TextBox txtAge;
        private Label label6;
        private TextBox txtMiddleName;
        private Label label5;
        private TextBox txtFirstName;
        private Label label4;
        private TextBox txtLastName;
        private Label label3;
        private ComboBox cbGender;
        private ComboBox cbProgram;
        private Button button1;
    }
}