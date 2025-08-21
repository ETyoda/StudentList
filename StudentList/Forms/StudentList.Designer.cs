namespace StudentList
{
    partial class StudentList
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
            dgvStudentList = new DataGridView();
            StudentID = new DataGridViewTextBoxColumn();
            Photo = new DataGridViewImageColumn();
            FirstName = new DataGridViewTextBoxColumn();
            LastName = new DataGridViewTextBoxColumn();
            Gender = new DataGridViewComboBoxColumn();
            dateOfBirth = new DataGridViewTextBoxColumn();
            Email = new DataGridViewTextBoxColumn();
            phoneNumber = new DataGridViewTextBoxColumn();
            EnrollmentDate = new DataGridViewTextBoxColumn();
            IsActive = new DataGridViewCheckBoxColumn();
            ProfileLink = new DataGridViewButtonColumn();
            Update = new DataGridViewButtonColumn();
            Delete = new DataGridViewButtonColumn();
            tableLayoutPanel1 = new TableLayoutPanel();
            lblStudentLIst = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvStudentList).BeginInit();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvStudentList
            // 
            dgvStudentList.AllowUserToOrderColumns = true;
            dgvStudentList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudentList.Columns.AddRange(new DataGridViewColumn[] { StudentID, Photo, FirstName, LastName, Gender, dateOfBirth, Email, phoneNumber, EnrollmentDate, IsActive, ProfileLink, Update, Delete });
            tableLayoutPanel1.SetColumnSpan(dgvStudentList, 2);
            dgvStudentList.Dock = DockStyle.Fill;
            dgvStudentList.Location = new Point(3, 23);
            dgvStudentList.Name = "dgvStudentList";
            dgvStudentList.RowHeadersWidth = 51;
            dgvStudentList.Size = new Size(794, 424);
            dgvStudentList.TabIndex = 0;
            dgvStudentList.CellContentClick += dGVStudentList_CellContentClick;
            // 
            // StudentID
            // 
            StudentID.HeaderText = "Student Id";
            StudentID.MinimumWidth = 6;
            StudentID.Name = "StudentID";
            StudentID.ReadOnly = true;
            StudentID.Visible = false;
            StudentID.Width = 125;
            // 
            // Photo
            // 
            Photo.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Photo.HeaderText = "Photo";
            Photo.MinimumWidth = 6;
            Photo.Name = "Photo";
            // 
            // FirstName
            // 
            FirstName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            FirstName.HeaderText = "First Name";
            FirstName.MinimumWidth = 6;
            FirstName.Name = "FirstName";
            // 
            // LastName
            // 
            LastName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            LastName.HeaderText = "Last Name";
            LastName.MinimumWidth = 6;
            LastName.Name = "LastName";
            // 
            // Gender
            // 
            Gender.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Gender.HeaderText = "Gender";
            Gender.MinimumWidth = 6;
            Gender.Name = "Gender";
            // 
            // dateOfBirth
            // 
            dateOfBirth.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dateOfBirth.HeaderText = "Date Of Birth";
            dateOfBirth.MinimumWidth = 6;
            dateOfBirth.Name = "dateOfBirth";
            dateOfBirth.ReadOnly = true;
            // 
            // Email
            // 
            Email.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Email.HeaderText = "Email";
            Email.MinimumWidth = 6;
            Email.Name = "Email";
            // 
            // phoneNumber
            // 
            phoneNumber.HeaderText = "Phone Number";
            phoneNumber.MinimumWidth = 6;
            phoneNumber.Name = "phoneNumber";
            phoneNumber.ReadOnly = true;
            phoneNumber.Width = 125;
            // 
            // EnrollmentDate
            // 
            EnrollmentDate.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            EnrollmentDate.HeaderText = "EnrollmentDate";
            EnrollmentDate.MinimumWidth = 6;
            EnrollmentDate.Name = "EnrollmentDate";
            // 
            // IsActive
            // 
            IsActive.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            IsActive.HeaderText = "Is Active";
            IsActive.MinimumWidth = 6;
            IsActive.Name = "IsActive";
            // 
            // ProfileLink
            // 
            ProfileLink.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ProfileLink.HeaderText = "Profile Link";
            ProfileLink.MinimumWidth = 6;
            ProfileLink.Name = "ProfileLink";
            // 
            // Update
            // 
            Update.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Update.HeaderText = "Update";
            Update.MinimumWidth = 6;
            Update.Name = "Update";
            // 
            // Delete
            // 
            Delete.HeaderText = "Delete";
            Delete.MinimumWidth = 6;
            Delete.Name = "Delete";
            Delete.Width = 125;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(lblStudentLIst, 0, 0);
            tableLayoutPanel1.Controls.Add(dgvStudentList, 0, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(800, 450);
            tableLayoutPanel1.TabIndex = 1;
            // 
            // lblStudentLIst
            // 
            lblStudentLIst.AutoSize = true;
            tableLayoutPanel1.SetColumnSpan(lblStudentLIst, 2);
            lblStudentLIst.Dock = DockStyle.Fill;
            lblStudentLIst.Location = new Point(3, 0);
            lblStudentLIst.Name = "lblStudentLIst";
            lblStudentLIst.Size = new Size(794, 20);
            lblStudentLIst.TabIndex = 2;
            lblStudentLIst.Text = "Student LIst";
            lblStudentLIst.TextAlign = ContentAlignment.MiddleCenter;
            lblStudentLIst.Click += label1_Click_1;
            // 
            // StudentList
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tableLayoutPanel1);
            Name = "StudentList";
            Text = "Student Information";
            ((System.ComponentModel.ISupportInitialize)dgvStudentList).EndInit();
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvStudentList;
        private TableLayoutPanel tableLayoutPanel1;
        private Label lblStudentLIst;
        private DataGridViewTextBoxColumn StudentID;
        private DataGridViewImageColumn Photo;
        private DataGridViewTextBoxColumn FirstName;
        private DataGridViewTextBoxColumn LastName;
        private DataGridViewComboBoxColumn Gender;
        private DataGridViewTextBoxColumn dateOfBirth;
        private DataGridViewTextBoxColumn Email;
        private DataGridViewTextBoxColumn phoneNumber;
        private DataGridViewTextBoxColumn EnrollmentDate;
        private DataGridViewCheckBoxColumn IsActive;
        private DataGridViewButtonColumn ProfileLink;
        private DataGridViewButtonColumn Update;
        private DataGridViewButtonColumn Delete;
    }
}
