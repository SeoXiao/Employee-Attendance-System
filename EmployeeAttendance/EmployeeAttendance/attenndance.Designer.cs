namespace EmployeeAttendance
{
    partial class attenndance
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.active = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.breakbtn = new System.Windows.Forms.Button();
            this.status = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.timeinbtn = new System.Windows.Forms.Button();
            this.stime = new System.Windows.Forms.DateTimePicker();
            this.emplID = new System.Windows.Forms.TextBox();
            this.button2 = new System.Windows.Forms.Button();
            this.Timestamp = new System.Windows.Forms.Label();
            this.EmployeeID = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.active);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.breakbtn);
            this.panel1.Controls.Add(this.status);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.timeinbtn);
            this.panel1.Controls.Add(this.stime);
            this.panel1.Controls.Add(this.emplID);
            this.panel1.Controls.Add(this.button2);
            this.panel1.Controls.Add(this.Timestamp);
            this.panel1.Controls.Add(this.EmployeeID);
            this.panel1.Location = new System.Drawing.Point(36, 111);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(343, 344);
            this.panel1.TabIndex = 0;
            // 
            // active
            // 
            this.active.FormattingEnabled = true;
            this.active.Items.AddRange(new object[] {
            "TRUE",
            "FALSE"});
            this.active.Location = new System.Drawing.Point(68, 185);
            this.active.Name = "active";
            this.active.Size = new System.Drawing.Size(179, 24);
            this.active.TabIndex = 11;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(3, 186);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(58, 19);
            this.label3.TabIndex = 10;
            this.label3.Text = "Active:";
            // 
            // breakbtn
            // 
            this.breakbtn.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.breakbtn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Red;
            this.breakbtn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Red;
            this.breakbtn.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.breakbtn.Location = new System.Drawing.Point(114, 253);
            this.breakbtn.Name = "breakbtn";
            this.breakbtn.Size = new System.Drawing.Size(87, 55);
            this.breakbtn.TabIndex = 9;
            this.breakbtn.Text = "BREAK";
            this.breakbtn.UseVisualStyleBackColor = false;
            this.breakbtn.Click += new System.EventHandler(this.breakbtn_Click);
            // 
            // status
            // 
            this.status.FormattingEnabled = true;
            this.status.Items.AddRange(new object[] {
            "Late",
            "Undertime",
            "Overbreak",
            "Absent",
            "Holiday"});
            this.status.Location = new System.Drawing.Point(68, 140);
            this.status.Name = "status";
            this.status.Size = new System.Drawing.Size(179, 24);
            this.status.TabIndex = 8;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(3, 140);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(59, 19);
            this.label1.TabIndex = 7;
            this.label1.Text = "Status:";
            // 
            // timeinbtn
            // 
            this.timeinbtn.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.timeinbtn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Red;
            this.timeinbtn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Red;
            this.timeinbtn.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.timeinbtn.Location = new System.Drawing.Point(3, 253);
            this.timeinbtn.Name = "timeinbtn";
            this.timeinbtn.Size = new System.Drawing.Size(87, 55);
            this.timeinbtn.TabIndex = 6;
            this.timeinbtn.Text = "TIME IN";
            this.timeinbtn.UseVisualStyleBackColor = false;
            this.timeinbtn.Click += new System.EventHandler(this.timeinbtn_Click_1);
            // 
            // stime
            // 
            this.stime.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.stime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.stime.Location = new System.Drawing.Point(100, 93);
            this.stime.Name = "stime";
            this.stime.ShowUpDown = true;
            this.stime.Size = new System.Drawing.Size(147, 27);
            this.stime.TabIndex = 5;
            this.stime.Value = new System.DateTime(2024, 1, 13, 16, 0, 0, 0);
            this.stime.ValueChanged += new System.EventHandler(this.dateTimePicker1_ValueChanged);
            // 
            // emplID
            // 
            this.emplID.Location = new System.Drawing.Point(19, 50);
            this.emplID.Name = "emplID";
            this.emplID.Size = new System.Drawing.Size(309, 22);
            this.emplID.TabIndex = 0;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.button2.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Red;
            this.button2.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Red;
            this.button2.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.Location = new System.Drawing.Point(225, 253);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(103, 55);
            this.button2.TabIndex = 0;
            this.button2.Text = "TIME OUT";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // Timestamp
            // 
            this.Timestamp.AutoSize = true;
            this.Timestamp.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Timestamp.Location = new System.Drawing.Point(3, 93);
            this.Timestamp.Name = "Timestamp";
            this.Timestamp.Size = new System.Drawing.Size(91, 19);
            this.Timestamp.TabIndex = 1;
            this.Timestamp.Text = "Timestamp:";
            // 
            // EmployeeID
            // 
            this.EmployeeID.AutoSize = true;
            this.EmployeeID.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EmployeeID.Location = new System.Drawing.Point(3, 28);
            this.EmployeeID.Name = "EmployeeID";
            this.EmployeeID.Size = new System.Drawing.Size(103, 19);
            this.EmployeeID.TabIndex = 0;
            this.EmployeeID.Text = "EmployeeID:";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(3, 3);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(647, 446);
            this.dataGridView1.TabIndex = 1;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.dataGridView1);
            this.panel2.Location = new System.Drawing.Point(407, 30);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(653, 481);
            this.panel2.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(64, 33);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(256, 40);
            this.label2.TabIndex = 3;
            this.label2.Text = "Attendance Data";
            // 
            // attenndance
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.label2);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "attenndance";
            this.Size = new System.Drawing.Size(1088, 511);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label Timestamp;
        private System.Windows.Forms.Label EmployeeID;
        private System.Windows.Forms.TextBox emplID;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker stime;
        private System.Windows.Forms.Button timeinbtn;
        private System.Windows.Forms.ComboBox status;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button breakbtn;
        private System.Windows.Forms.ComboBox active;
        private System.Windows.Forms.Label label3;
    }
}
