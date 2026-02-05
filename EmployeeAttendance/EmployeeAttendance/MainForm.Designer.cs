namespace EmployeeAttendance
{
    partial class MainForm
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
            this.panel2 = new System.Windows.Forms.Panel();
            this.atdn_btn = new System.Windows.Forms.Button();
            this.schd_btn = new System.Windows.Forms.Button();
            this.empl_btn = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.Leave_btn = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.exit = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.labas = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.Search = new System.Windows.Forms.TextBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.attendanceTableAdapter1 = new EmployeeAttendance.projectDataSetTableAdapters.attendanceTableAdapter();
            this.Shutdwn = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.leaveControl11 = new EmployeeAttendance.leaveControl1();
            this.add_Employee1 = new EmployeeAttendance.Add_Employee();
            this.attenndance2 = new EmployeeAttendance.attenndance();
            this.schedule2 = new EmployeeAttendance.schedule();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Navy;
            this.panel2.Controls.Add(this.atdn_btn);
            this.panel2.Controls.Add(this.schd_btn);
            this.panel2.Controls.Add(this.empl_btn);
            this.panel2.Controls.Add(this.Shutdwn);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.Leave_btn);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.pictureBox1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel2.ForeColor = System.Drawing.SystemColors.Control;
            this.panel2.Location = new System.Drawing.Point(0, 41);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(225, 548);
            this.panel2.TabIndex = 2;
            // 
            // atdn_btn
            // 
            this.atdn_btn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.atdn_btn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Red;
            this.atdn_btn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Red;
            this.atdn_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.atdn_btn.ForeColor = System.Drawing.Color.White;
            this.atdn_btn.Location = new System.Drawing.Point(12, 310);
            this.atdn_btn.Name = "atdn_btn";
            this.atdn_btn.Size = new System.Drawing.Size(200, 40);
            this.atdn_btn.TabIndex = 15;
            this.atdn_btn.Text = "ATTENDANCE";
            this.atdn_btn.UseVisualStyleBackColor = false;
            this.atdn_btn.Click += new System.EventHandler(this.atdn_btn_Click);
            // 
            // schd_btn
            // 
            this.schd_btn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.schd_btn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Red;
            this.schd_btn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Red;
            this.schd_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.schd_btn.ForeColor = System.Drawing.Color.White;
            this.schd_btn.Location = new System.Drawing.Point(12, 255);
            this.schd_btn.Name = "schd_btn";
            this.schd_btn.Size = new System.Drawing.Size(200, 40);
            this.schd_btn.TabIndex = 14;
            this.schd_btn.Text = "SCHEDULE";
            this.schd_btn.UseVisualStyleBackColor = false;
            this.schd_btn.Click += new System.EventHandler(this.schd_btn_Click);
            // 
            // empl_btn
            // 
            this.empl_btn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.empl_btn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Red;
            this.empl_btn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Red;
            this.empl_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.empl_btn.ForeColor = System.Drawing.Color.White;
            this.empl_btn.Location = new System.Drawing.Point(12, 200);
            this.empl_btn.Name = "empl_btn";
            this.empl_btn.Size = new System.Drawing.Size(200, 40);
            this.empl_btn.TabIndex = 11;
            this.empl_btn.Text = "EMPLOYEE";
            this.empl_btn.UseVisualStyleBackColor = false;
            this.empl_btn.Click += new System.EventHandler(this.empl_btn_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(65, 444);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(73, 21);
            this.label3.TabIndex = 3;
            this.label3.Text = "Sign Out";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // Leave_btn
            // 
            this.Leave_btn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.Leave_btn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Red;
            this.Leave_btn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Red;
            this.Leave_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Leave_btn.ForeColor = System.Drawing.Color.White;
            this.Leave_btn.Location = new System.Drawing.Point(12, 367);
            this.Leave_btn.Name = "Leave_btn";
            this.Leave_btn.Size = new System.Drawing.Size(200, 40);
            this.Leave_btn.TabIndex = 6;
            this.Leave_btn.Text = "LEAVE";
            this.Leave_btn.UseVisualStyleBackColor = false;
            this.Leave_btn.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(41, 159);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(144, 24);
            this.label1.TabIndex = 5;
            this.label1.Text = "Welcome, User";
            // 
            // exit
            // 
            this.exit.AutoSize = true;
            this.exit.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.exit.ForeColor = System.Drawing.SystemColors.Control;
            this.exit.Location = new System.Drawing.Point(1416, 32);
            this.exit.Name = "exit";
            this.exit.Size = new System.Drawing.Size(19, 22);
            this.exit.TabIndex = 2;
            this.exit.Text = "x";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Lavender;
            this.label2.Location = new System.Drawing.Point(7, 8);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(231, 21);
            this.label2.TabIndex = 3;
            this.label2.Text = "Employee Attendance System\r\n";
            // 
            // labas
            // 
            this.labas.AutoSize = true;
            this.labas.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labas.ForeColor = System.Drawing.SystemColors.Control;
            this.labas.Location = new System.Drawing.Point(1395, 8);
            this.labas.Name = "labas";
            this.labas.Size = new System.Drawing.Size(19, 22);
            this.labas.TabIndex = 4;
            this.labas.Text = "x";
            this.labas.Click += new System.EventHandler(this.labas_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Navy;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.pictureBox2);
            this.panel1.Controls.Add(this.labas);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.exit);
            this.panel1.Controls.Add(this.Search);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1447, 41);
            this.panel1.TabIndex = 1;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // Search
            // 
            this.Search.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Search.Location = new System.Drawing.Point(516, 7);
            this.Search.Name = "Search";
            this.Search.Size = new System.Drawing.Size(466, 22);
            this.Search.TabIndex = 0;
            // 
            // panel3
            // 
            this.panel3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.panel3.Controls.Add(this.add_Employee1);
            this.panel3.Controls.Add(this.attenndance2);
            this.panel3.Controls.Add(this.schedule2);
            this.panel3.Controls.Add(this.leaveControl11);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1447, 589);
            this.panel3.TabIndex = 3;
            this.panel3.Paint += new System.Windows.Forms.PaintEventHandler(this.panel3_Paint);
            // 
            // attendanceTableAdapter1
            // 
            this.attendanceTableAdapter1.ClearBeforeFill = true;
            // 
            // Shutdwn
            // 
            this.Shutdwn.BackgroundImage = global::EmployeeAttendance.Properties.Resources._33200081;
            this.Shutdwn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Shutdwn.FlatAppearance.BorderSize = 0;
            this.Shutdwn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Shutdwn.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.Shutdwn.Location = new System.Drawing.Point(12, 436);
            this.Shutdwn.Name = "Shutdwn";
            this.Shutdwn.Size = new System.Drawing.Size(47, 41);
            this.Shutdwn.TabIndex = 9;
            this.Shutdwn.UseVisualStyleBackColor = true;
            this.Shutdwn.Click += new System.EventHandler(this.Shutdwn_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.pictureBox1.Image = global::EmployeeAttendance.Properties.Resources._1679349;
            this.pictureBox1.Location = new System.Drawing.Point(56, 26);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(118, 117);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 4;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.White;
            this.pictureBox2.Image = global::EmployeeAttendance.Properties.Resources.icons8_search_24;
            this.pictureBox2.Location = new System.Drawing.Point(958, 6);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(24, 23);
            this.pictureBox2.TabIndex = 0;
            this.pictureBox2.TabStop = false;
            this.pictureBox2.Click += new System.EventHandler(this.pictureBox2_Click);
            // 
            // leaveControl11
            // 
            this.leaveControl11.Location = new System.Drawing.Point(224, 41);
            this.leaveControl11.Name = "leaveControl11";
            this.leaveControl11.Size = new System.Drawing.Size(1220, 565);
            this.leaveControl11.TabIndex = 15;
            // 
            // add_Employee1
            // 
            this.add_Employee1.Location = new System.Drawing.Point(221, 41);
            this.add_Employee1.Name = "add_Employee1";
            this.add_Employee1.Size = new System.Drawing.Size(1220, 565);
            this.add_Employee1.TabIndex = 14;
            // 
            // attenndance2
            // 
            this.attenndance2.BackColor = System.Drawing.Color.White;
            this.attenndance2.Location = new System.Drawing.Point(227, 41);
            this.attenndance2.Name = "attenndance2";
            this.attenndance2.Size = new System.Drawing.Size(1220, 578);
            this.attenndance2.TabIndex = 13;
            this.attenndance2.Load += new System.EventHandler(this.attenndance2_Load);
            // 
            // schedule2
            // 
            this.schedule2.Location = new System.Drawing.Point(221, 41);
            this.schedule2.Name = "schedule2";
            this.schedule2.Size = new System.Drawing.Size(1226, 565);
            this.schedule2.TabIndex = 12;
            this.schedule2.Load += new System.EventHandler(this.schedule2_Load);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1447, 589);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel3);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MainForm";
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button Leave_btn;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button Shutdwn;
        private System.Windows.Forms.Label exit;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label labas;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel3;
        private attenndance attenndance2;
        private schedule schedule2;
        private System.Windows.Forms.Button empl_btn;
        private System.Windows.Forms.Button schd_btn;
        private System.Windows.Forms.Button atdn_btn;
        private System.Windows.Forms.TextBox Search;
        private Add_Employee add_Employee1;
        private projectDataSetTableAdapters.attendanceTableAdapter attendanceTableAdapter1;
        private leaveControl1 leaveControl11;
    }
}