namespace sdadsa
{
    partial class StudentList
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
            dataGridView1 = new DataGridView();
            label1 = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnRefresh = new Button();
            lblId = new Label();
            lblFname = new Label();
            lblLname = new Label();
            lblCourse2 = new Label();
            lblSection2 = new Label();
            lblAge2 = new Label();
            btnRecord = new Button();
            btnDelete = new Button();
            cbCourse2 = new ComboBox();
            cbSection2 = new ComboBox();
            txtId = new TextBox();
            txtFname = new TextBox();
            txtLname = new TextBox();
            txtAge2 = new TextBox();
            label8 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(55, 165);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(473, 255);
            dataGridView1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(111, 81);
            label1.Name = "label1";
            label1.Size = new Size(131, 15);
            label1.TabIndex = 1;
            label1.Text = "STUDENT MASTER LIST";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(64, 133);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(100, 23);
            txtSearch.TabIndex = 2;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = SystemColors.ActiveBorder;
            btnSearch.Location = new Point(170, 127);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(75, 32);
            btnSearch.TabIndex = 3;
            btnSearch.Text = "SEARCH";
            btnSearch.UseVisualStyleBackColor = false;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = SystemColors.ActiveBorder;
            btnRefresh.Location = new Point(453, 37);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(75, 31);
            btnRefresh.TabIndex = 4;
            btnRefresh.Text = "REFRESH";
            btnRefresh.UseVisualStyleBackColor = false;
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Location = new Point(593, 69);
            lblId.Name = "lblId";
            lblId.Size = new Size(21, 15);
            lblId.TabIndex = 5;
            lblId.Text = "ID:";
            // 
            // lblFname
            // 
            lblFname.AutoSize = true;
            lblFname.Location = new Point(565, 108);
            lblFname.Name = "lblFname";
            lblFname.Size = new Size(67, 15);
            lblFname.TabIndex = 6;
            lblFname.Text = "First Name:";
            // 
            // lblLname
            // 
            lblLname.AutoSize = true;
            lblLname.Location = new Point(566, 153);
            lblLname.Name = "lblLname";
            lblLname.Size = new Size(66, 15);
            lblLname.TabIndex = 7;
            lblLname.Text = "Last Name:";
            // 
            // lblCourse2
            // 
            lblCourse2.AutoSize = true;
            lblCourse2.Location = new Point(585, 189);
            lblCourse2.Name = "lblCourse2";
            lblCourse2.Size = new Size(47, 15);
            lblCourse2.TabIndex = 8;
            lblCourse2.Text = "Course:";
            // 
            // lblSection2
            // 
            lblSection2.AutoSize = true;
            lblSection2.Location = new Point(583, 229);
            lblSection2.Name = "lblSection2";
            lblSection2.Size = new Size(49, 15);
            lblSection2.TabIndex = 9;
            lblSection2.Text = "Section:";
            // 
            // lblAge2
            // 
            lblAge2.AutoSize = true;
            lblAge2.Location = new Point(601, 279);
            lblAge2.Name = "lblAge2";
            lblAge2.Size = new Size(31, 15);
            lblAge2.TabIndex = 10;
            lblAge2.Text = "Age:";
            // 
            // btnRecord
            // 
            btnRecord.BackColor = SystemColors.ActiveBorder;
            btnRecord.Location = new Point(638, 315);
            btnRecord.Name = "btnRecord";
            btnRecord.Size = new Size(158, 37);
            btnRecord.TabIndex = 12;
            btnRecord.Text = "SAVE RECORD";
            btnRecord.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = SystemColors.ActiveBorder;
            btnDelete.Location = new Point(638, 358);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(158, 37);
            btnDelete.TabIndex = 13;
            btnDelete.Text = "DELETE RECORD";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // cbCourse2
            // 
            cbCourse2.FormattingEnabled = true;
            cbCourse2.Items.AddRange(new object[] { "ASSOCIATE COMPUTER TECHNOLOGY (ACT)", "BACHELOR OF SCIENCE IN OFFICE ADMINISTRATION (BSOA)", "HOSPITALITY MANAGEMENT (HM)" });
            cbCourse2.Location = new Point(638, 186);
            cbCourse2.Name = "cbCourse2";
            cbCourse2.Size = new Size(158, 23);
            cbCourse2.TabIndex = 14;
            // 
            // cbSection2
            // 
            cbSection2.FormattingEnabled = true;
            cbSection2.Location = new Point(638, 226);
            cbSection2.Name = "cbSection2";
            cbSection2.Size = new Size(158, 23);
            cbSection2.TabIndex = 15;
            // 
            // txtId
            // 
            txtId.BackColor = SystemColors.ScrollBar;
            txtId.Location = new Point(638, 61);
            txtId.Name = "txtId";
            txtId.Size = new Size(158, 23);
            txtId.TabIndex = 16;
            // 
            // txtFname
            // 
            txtFname.Location = new Point(638, 100);
            txtFname.Name = "txtFname";
            txtFname.Size = new Size(158, 23);
            txtFname.TabIndex = 17;
            // 
            // txtLname
            // 
            txtLname.Location = new Point(638, 145);
            txtLname.Name = "txtLname";
            txtLname.Size = new Size(158, 23);
            txtLname.TabIndex = 18;
            // 
            // txtAge2
            // 
            txtAge2.Location = new Point(638, 271);
            txtAge2.Name = "txtAge2";
            txtAge2.Size = new Size(158, 23);
            txtAge2.TabIndex = 19;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 12F);
            label8.Location = new Point(578, 37);
            label8.Name = "label8";
            label8.Size = new Size(246, 21);
            label8.TabIndex = 20;
            label8.Text = "UPDATE STUDENT INFORMATION";
            // 
            // StudentList
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(930, 450);
            Controls.Add(label8);
            Controls.Add(txtAge2);
            Controls.Add(txtLname);
            Controls.Add(txtFname);
            Controls.Add(txtId);
            Controls.Add(cbSection2);
            Controls.Add(cbCourse2);
            Controls.Add(btnDelete);
            Controls.Add(btnRecord);
            Controls.Add(lblAge2);
            Controls.Add(lblSection2);
            Controls.Add(lblCourse2);
            Controls.Add(lblLname);
            Controls.Add(lblFname);
            Controls.Add(lblId);
            Controls.Add(btnRefresh);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(label1);
            Controls.Add(dataGridView1);
            Name = "StudentList";
            Text = "StudentList";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Label label1;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnRefresh;
        private Label lblId;
        private Label lblFname;
        private Label lblLname;
        private Label lblCourse2;
        private Label lblSection2;
        private Label lblAge2;
        private Button btnRecord;
        private Button btnDelete;
        private ComboBox cbCourse2;
        private ComboBox cbSection2;
        private TextBox txtId;
        private TextBox txtFname;
        private TextBox txtLname;
        private TextBox txtAge2;
        private Label label8;
    }
}