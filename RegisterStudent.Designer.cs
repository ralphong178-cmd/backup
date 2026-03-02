namespace sdadsa
{
    partial class RegisterStudent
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
            lblInformation = new Label();
            lblFirstName = new Label();
            lblLastname = new Label();
            lblCourse = new Label();
            lblSection = new Label();
            lblAge = new Label();
            cbCourse = new ComboBox();
            cbSection = new ComboBox();
            txtFirstname = new TextBox();
            txtLastname = new TextBox();
            txtAge = new TextBox();
            btnSave = new Button();
            SuspendLayout();
            // 
            // lblInformation
            // 
            lblInformation.AutoSize = true;
            lblInformation.Font = new Font("Segoe UI", 15F);
            lblInformation.Location = new Point(77, 55);
            lblInformation.Name = "lblInformation";
            lblInformation.Size = new Size(322, 28);
            lblInformation.TabIndex = 0;
            lblInformation.Text = "REGISTER STUDENT INFORMATION";
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Location = new Point(69, 111);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(67, 15);
            lblFirstName.TabIndex = 1;
            lblFirstName.Text = "First Name:";
            // 
            // lblLastname
            // 
            lblLastname.AutoSize = true;
            lblLastname.Location = new Point(69, 160);
            lblLastname.Name = "lblLastname";
            lblLastname.Size = new Size(66, 15);
            lblLastname.TabIndex = 2;
            lblLastname.Text = "Last Name:";
            // 
            // lblCourse
            // 
            lblCourse.AutoSize = true;
            lblCourse.Location = new Point(88, 209);
            lblCourse.Name = "lblCourse";
            lblCourse.Size = new Size(47, 15);
            lblCourse.TabIndex = 3;
            lblCourse.Text = "Course:";
            // 
            // lblSection
            // 
            lblSection.AutoSize = true;
            lblSection.Location = new Point(86, 259);
            lblSection.Name = "lblSection";
            lblSection.Size = new Size(49, 15);
            lblSection.TabIndex = 4;
            lblSection.Text = "Section:";
            // 
            // lblAge
            // 
            lblAge.AutoSize = true;
            lblAge.Location = new Point(96, 319);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(31, 15);
            lblAge.TabIndex = 5;
            lblAge.Text = "Age:";
            // 
            // cbCourse
            // 
            cbCourse.FormattingEnabled = true;
            cbCourse.Location = new Point(133, 206);
            cbCourse.Name = "cbCourse";
            cbCourse.Size = new Size(252, 23);
            cbCourse.TabIndex = 6;
            // 
            // cbSection
            // 
            cbSection.FormattingEnabled = true;
            cbSection.Location = new Point(133, 259);
            cbSection.Name = "cbSection";
            cbSection.Size = new Size(252, 23);
            cbSection.TabIndex = 7;
            // 
            // txtFirstname
            // 
            txtFirstname.Location = new Point(133, 108);
            txtFirstname.Name = "txtFirstname";
            txtFirstname.Size = new Size(252, 23);
            txtFirstname.TabIndex = 8;
            // 
            // txtLastname
            // 
            txtLastname.Location = new Point(133, 157);
            txtLastname.Name = "txtLastname";
            txtLastname.Size = new Size(252, 23);
            txtLastname.TabIndex = 9;
            // 
            // txtAge
            // 
            txtAge.Location = new Point(133, 311);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(252, 23);
            txtAge.TabIndex = 10;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(133, 359);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(252, 46);
            btnSave.TabIndex = 11;
            btnSave.Text = "SAVE RECORD";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // RegisterStudent
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(461, 450);
            Controls.Add(btnSave);
            Controls.Add(txtAge);
            Controls.Add(txtLastname);
            Controls.Add(txtFirstname);
            Controls.Add(cbSection);
            Controls.Add(cbCourse);
            Controls.Add(lblAge);
            Controls.Add(lblSection);
            Controls.Add(lblCourse);
            Controls.Add(lblLastname);
            Controls.Add(lblFirstName);
            Controls.Add(lblInformation);
            Name = "RegisterStudent";
            Text = "RegisterStudent";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblInformation;
        private Label lblFirstName;
        private Label lblLastname;
        private Label lblCourse;
        private Label lblSection;
        private Label lblAge;
        private ComboBox cbCourse;
        private ComboBox cbSection;
        private TextBox txtFirstname;
        private TextBox txtLastname;
        private TextBox txtAge;
        private Button btnSave;
    }
}