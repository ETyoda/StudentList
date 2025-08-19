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
            dataGridView1 = new DataGridView();
            FirstName = new DataGridViewTextBoxColumn();
            LastName = new DataGridViewTextBoxColumn();
            Email = new DataGridViewTextBoxColumn();
            StudentID = new DataGridViewTextBoxColumn();
            Gender = new DataGridViewComboBoxColumn();
            IsActive = new DataGridViewCheckBoxColumn();
            ProfileLink = new DataGridViewButtonColumn();
            Photo = new DataGridViewImageColumn();
            Update = new DataGridViewButtonColumn();
            Delete = new DataGridViewButtonColumn();
            EnrollmentDate = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToOrderColumns = true;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { FirstName, LastName, Email, StudentID, Gender, IsActive, ProfileLink, Photo, Update, Delete, EnrollmentDate });
            dataGridView1.Location = new Point(-6, 66);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(814, 188);
            dataGridView1.TabIndex = 0;
            // 
            // FirstName
            // 
            FirstName.HeaderText = "First Name";
            FirstName.MinimumWidth = 6;
            FirstName.Name = "FirstName";
            FirstName.Width = 125;
            // 
            // LastName
            // 
            LastName.HeaderText = "Last Name";
            LastName.MinimumWidth = 6;
            LastName.Name = "LastName";
            LastName.Width = 125;
            // 
            // Email
            // 
            Email.HeaderText = "Email";
            Email.MinimumWidth = 6;
            Email.Name = "Email";
            Email.Width = 125;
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
            // Gender
            // 
            Gender.HeaderText = "Gender";
            Gender.MinimumWidth = 6;
            Gender.Name = "Gender";
            Gender.Width = 125;
            // 
            // IsActive
            // 
            IsActive.HeaderText = "Is Active";
            IsActive.MinimumWidth = 6;
            IsActive.Name = "IsActive";
            IsActive.Width = 125;
            // 
            // ProfileLink
            // 
            ProfileLink.HeaderText = "Profile Link";
            ProfileLink.MinimumWidth = 6;
            ProfileLink.Name = "ProfileLink";
            ProfileLink.Width = 125;
            // 
            // Photo
            // 
            Photo.HeaderText = "Photo";
            Photo.MinimumWidth = 6;
            Photo.Name = "Photo";
            Photo.Width = 125;
            // 
            // Update
            // 
            Update.HeaderText = "Update";
            Update.MinimumWidth = 6;
            Update.Name = "Update";
            Update.Width = 125;
            // 
            // Delete
            // 
            Delete.HeaderText = "Delete";
            Delete.MinimumWidth = 6;
            Delete.Name = "Delete";
            Delete.Width = 125;
            // 
            // EnrollmentDate
            // 
            EnrollmentDate.HeaderText = "EnrollmentDate";
            EnrollmentDate.MinimumWidth = 6;
            EnrollmentDate.Name = "EnrollmentDate";
            EnrollmentDate.Width = 125;
            // 
            // StudentList
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridView1);
            Name = "StudentList";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn FirstName;
        private DataGridViewTextBoxColumn LastName;
        private DataGridViewTextBoxColumn Email;
        private DataGridViewTextBoxColumn StudentID;
        private DataGridViewComboBoxColumn Gender;
        private DataGridViewCheckBoxColumn IsActive;
        private DataGridViewButtonColumn ProfileLink;
        private DataGridViewImageColumn Photo;
        private DataGridViewButtonColumn Update;
        private DataGridViewButtonColumn Delete;
        private DataGridViewTextBoxColumn EnrollmentDate;
    }
}
