namespace EmployeeAttendance
{
    partial class Add_Employee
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.clearbtn = new System.Windows.Forms.Button();
            this.position = new System.Windows.Forms.TextBox();
            this.Atd_Deletebtn = new System.Windows.Forms.Button();
            this.Atd_Updatebtn = new System.Windows.Forms.Button();
            this.Atd_Addbtn = new System.Windows.Forms.Button();
            this.active = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.birthday = new System.Windows.Forms.DateTimePicker();
            this.label7 = new System.Windows.Forms.Label();
            this.email = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.middlename = new System.Windows.Forms.TextBox();
            this.first_name = new System.Windows.Forms.TextBox();
            this.last_name = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.employee_id = new System.Windows.Forms.TextBox();
            this.Employeeids = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.panel1.Controls.Add(this.dataGridView1);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Location = new System.Drawing.Point(36, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1145, 281);
            this.panel1.TabIndex = 0;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(40, 64);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1086, 202);
            this.dataGridView1.TabIndex = 1;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(16, 16);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(164, 28);
            this.label2.TabIndex = 0;
            this.label2.Text = "Employee Data";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.panel2.Controls.Add(this.clearbtn);
            this.panel2.Controls.Add(this.position);
            this.panel2.Controls.Add(this.Atd_Deletebtn);
            this.panel2.Controls.Add(this.Atd_Updatebtn);
            this.panel2.Controls.Add(this.Atd_Addbtn);
            this.panel2.Controls.Add(this.active);
            this.panel2.Controls.Add(this.label9);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Controls.Add(this.birthday);
            this.panel2.Controls.Add(this.label7);
            this.panel2.Controls.Add(this.email);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.middlename);
            this.panel2.Controls.Add(this.first_name);
            this.panel2.Controls.Add(this.last_name);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.employee_id);
            this.panel2.Controls.Add(this.Employeeids);
            this.panel2.Location = new System.Drawing.Point(36, 301);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1145, 218);
            this.panel2.TabIndex = 1;
            // 
            // clearbtn
            // 
            this.clearbtn.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.clearbtn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Red;
            this.clearbtn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Red;
            this.clearbtn.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.clearbtn.Location = new System.Drawing.Point(749, 158);
            this.clearbtn.Name = "clearbtn";
            this.clearbtn.Size = new System.Drawing.Size(99, 53);
            this.clearbtn.TabIndex = 23;
            this.clearbtn.Text = "CLEAR";
            this.clearbtn.UseVisualStyleBackColor = false;
            this.clearbtn.Click += new System.EventHandler(this.clearbtn_Click);
            // 
            // position
            // 
            this.position.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.position.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.position.Location = new System.Drawing.Point(524, 88);
            this.position.Name = "position";
            this.position.Size = new System.Drawing.Size(213, 25);
            this.position.TabIndex = 22;
            // 
            // Atd_Deletebtn
            // 
            this.Atd_Deletebtn.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.Atd_Deletebtn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Red;
            this.Atd_Deletebtn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Red;
            this.Atd_Deletebtn.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Atd_Deletebtn.Location = new System.Drawing.Point(585, 158);
            this.Atd_Deletebtn.Name = "Atd_Deletebtn";
            this.Atd_Deletebtn.Size = new System.Drawing.Size(99, 53);
            this.Atd_Deletebtn.TabIndex = 21;
            this.Atd_Deletebtn.Text = "DELETE";
            this.Atd_Deletebtn.UseVisualStyleBackColor = false;
            this.Atd_Deletebtn.Click += new System.EventHandler(this.Atd_Deletebtn_Click);
            // 
            // Atd_Updatebtn
            // 
            this.Atd_Updatebtn.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.Atd_Updatebtn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Red;
            this.Atd_Updatebtn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Red;
            this.Atd_Updatebtn.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Atd_Updatebtn.Location = new System.Drawing.Point(425, 158);
            this.Atd_Updatebtn.Name = "Atd_Updatebtn";
            this.Atd_Updatebtn.Size = new System.Drawing.Size(100, 53);
            this.Atd_Updatebtn.TabIndex = 20;
            this.Atd_Updatebtn.Text = "UPDATE";
            this.Atd_Updatebtn.UseVisualStyleBackColor = false;
            this.Atd_Updatebtn.Click += new System.EventHandler(this.Atd_Updatebtn_Click);
            // 
            // Atd_Addbtn
            // 
            this.Atd_Addbtn.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.Atd_Addbtn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Red;
            this.Atd_Addbtn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Red;
            this.Atd_Addbtn.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Atd_Addbtn.Location = new System.Drawing.Point(262, 158);
            this.Atd_Addbtn.Name = "Atd_Addbtn";
            this.Atd_Addbtn.Size = new System.Drawing.Size(100, 53);
            this.Atd_Addbtn.TabIndex = 19;
            this.Atd_Addbtn.Text = "ADD";
            this.Atd_Addbtn.UseVisualStyleBackColor = false;
            this.Atd_Addbtn.Click += new System.EventHandler(this.Atd_Addbtn_Click);
            // 
            // active
            // 
            this.active.FormattingEnabled = true;
            this.active.Items.AddRange(new object[] {
            "TRUE",
            "FALSE"});
            this.active.Location = new System.Drawing.Point(524, 126);
            this.active.Name = "active";
            this.active.Size = new System.Drawing.Size(213, 24);
            this.active.TabIndex = 18;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(452, 132);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(47, 17);
            this.label9.TabIndex = 17;
            this.label9.Text = "Active";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(452, 97);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(60, 17);
            this.label8.TabIndex = 15;
            this.label8.Text = "Position";
            // 
            // birthday
            // 
            this.birthday.CustomFormat = "dd-mm-yyyy";
            this.birthday.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.birthday.Location = new System.Drawing.Point(524, 54);
            this.birthday.Name = "birthday";
            this.birthday.Size = new System.Drawing.Size(213, 22);
            this.birthday.TabIndex = 14;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(452, 59);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(61, 17);
            this.label7.TabIndex = 13;
            this.label7.Text = "Birthday";
            // 
            // email
            // 
            this.email.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.email.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.email.Location = new System.Drawing.Point(524, 16);
            this.email.Name = "email";
            this.email.Size = new System.Drawing.Size(213, 25);
            this.email.TabIndex = 12;
            this.email.TextChanged += new System.EventHandler(this.textBox5_TextChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(468, 21);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(45, 17);
            this.label6.TabIndex = 11;
            this.label6.Text = "Email";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(10, 90);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(80, 17);
            this.label5.TabIndex = 10;
            this.label5.Text = "First Name";
            // 
            // middlename
            // 
            this.middlename.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.middlename.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.middlename.Location = new System.Drawing.Point(112, 127);
            this.middlename.Name = "middlename";
            this.middlename.Size = new System.Drawing.Size(213, 25);
            this.middlename.TabIndex = 9;
            // 
            // first_name
            // 
            this.first_name.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.first_name.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.first_name.Location = new System.Drawing.Point(112, 90);
            this.first_name.Name = "first_name";
            this.first_name.Size = new System.Drawing.Size(213, 25);
            this.first_name.TabIndex = 8;
            // 
            // last_name
            // 
            this.last_name.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.last_name.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.last_name.Location = new System.Drawing.Point(112, 54);
            this.last_name.Name = "last_name";
            this.last_name.Size = new System.Drawing.Size(213, 25);
            this.last_name.TabIndex = 7;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(419, 161);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 18);
            this.label1.TabIndex = 6;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(3, 128);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(92, 17);
            this.label4.TabIndex = 3;
            this.label4.Text = "Middle Name";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(10, 54);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(80, 17);
            this.label3.TabIndex = 2;
            this.label3.Text = "Last NAME";
            // 
            // employee_id
            // 
            this.employee_id.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.employee_id.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.employee_id.Location = new System.Drawing.Point(112, 16);
            this.employee_id.Name = "employee_id";
            this.employee_id.Size = new System.Drawing.Size(213, 25);
            this.employee_id.TabIndex = 1;
            this.employee_id.TextChanged += new System.EventHandler(this.id_TextChanged);
            // 
            // Employeeids
            // 
            this.Employeeids.AutoSize = true;
            this.Employeeids.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Employeeids.Location = new System.Drawing.Point(3, 16);
            this.Employeeids.Name = "Employeeids";
            this.Employeeids.Size = new System.Drawing.Size(87, 17);
            this.Employeeids.TabIndex = 0;
            this.Employeeids.Text = "EmployeeID";
            // 
            // Add_Employee
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "Add_Employee";
            this.Size = new System.Drawing.Size(1220, 565);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TextBox employee_id;
        private System.Windows.Forms.Label Employeeids;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox middlename;
        private System.Windows.Forms.TextBox first_name;
        private System.Windows.Forms.TextBox last_name;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox email;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DateTimePicker birthday;
        private System.Windows.Forms.ComboBox active;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button Atd_Deletebtn;
        private System.Windows.Forms.Button Atd_Updatebtn;
        private System.Windows.Forms.Button Atd_Addbtn;
        private System.Windows.Forms.TextBox position;
        private System.Windows.Forms.Button clearbtn;
        public System.Windows.Forms.DataGridView dataGridView1;
    }
}
