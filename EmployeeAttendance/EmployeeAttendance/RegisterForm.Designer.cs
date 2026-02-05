namespace EmployeeAttendance
{
    partial class RegisterForm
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
            this.signup_showpassword = new System.Windows.Forms.CheckBox();
            this.signup_Button = new System.Windows.Forms.Button();
            this.signup_password = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.signup_username = new System.Windows.Forms.TextBox();
            this.Username = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.exit = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label6 = new System.Windows.Forms.Label();
            this.signup_loginbutton = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.EmployeeID = new System.Windows.Forms.Label();
            this.signup_EmployeeID = new System.Windows.Forms.TextBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // signup_showpassword
            // 
            this.signup_showpassword.AutoSize = true;
            this.signup_showpassword.Location = new System.Drawing.Point(466, 314);
            this.signup_showpassword.Name = "signup_showpassword";
            this.signup_showpassword.Size = new System.Drawing.Size(125, 20);
            this.signup_showpassword.TabIndex = 18;
            this.signup_showpassword.Text = "Show Password";
            this.signup_showpassword.UseVisualStyleBackColor = true;
            this.signup_showpassword.CheckedChanged += new System.EventHandler(this.signup_showpassword_CheckedChanged);
            // 
            // signup_Button
            // 
            this.signup_Button.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.signup_Button.FlatAppearance.BorderSize = 0;
            this.signup_Button.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Red;
            this.signup_Button.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Red;
            this.signup_Button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.signup_Button.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.signup_Button.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.signup_Button.Location = new System.Drawing.Point(312, 339);
            this.signup_Button.Name = "signup_Button";
            this.signup_Button.Size = new System.Drawing.Size(126, 41);
            this.signup_Button.TabIndex = 17;
            this.signup_Button.Text = "SIGNUP";
            this.signup_Button.UseVisualStyleBackColor = false;
            this.signup_Button.Click += new System.EventHandler(this.signup_Button_Click);
            // 
            // signup_password
            // 
            this.signup_password.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.signup_password.Location = new System.Drawing.Point(314, 284);
            this.signup_password.Multiline = true;
            this.signup_password.Name = "signup_password";
            this.signup_password.PasswordChar = '*';
            this.signup_password.Size = new System.Drawing.Size(279, 24);
            this.signup_password.TabIndex = 16;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(310, 260);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(87, 21);
            this.label3.TabIndex = 15;
            this.label3.Text = "Password:";
            // 
            // signup_username
            // 
            this.signup_username.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.signup_username.Location = new System.Drawing.Point(312, 216);
            this.signup_username.Multiline = true;
            this.signup_username.Name = "signup_username";
            this.signup_username.Size = new System.Drawing.Size(279, 24);
            this.signup_username.TabIndex = 14;
            this.signup_username.TextChanged += new System.EventHandler(this.login_username_TextChanged);
            // 
            // Username
            // 
            this.Username.AutoSize = true;
            this.Username.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Username.Location = new System.Drawing.Point(310, 192);
            this.Username.Name = "Username";
            this.Username.Size = new System.Drawing.Size(91, 21);
            this.Username.TabIndex = 13;
            this.Username.Text = "Username:";
            this.Username.Click += new System.EventHandler(this.Username_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(295, 54);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(206, 27);
            this.label2.TabIndex = 12;
            this.label2.Text = "Register Account";
            // 
            // exit
            // 
            this.exit.AutoSize = true;
            this.exit.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.exit.Location = new System.Drawing.Point(578, 9);
            this.exit.Name = "exit";
            this.exit.Size = new System.Drawing.Size(19, 22);
            this.exit.TabIndex = 11;
            this.exit.Text = "x";
            this.exit.Click += new System.EventHandler(this.exit_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(9)))), ((int)(((byte)(138)))));
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.signup_loginbutton);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(289, 460);
            this.panel1.TabIndex = 10;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.pictureBox1.Image = global::EmployeeAttendance.Properties.Resources._1679349;
            this.pictureBox1.Location = new System.Drawing.Point(86, 54);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(100, 100);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 3;
            this.pictureBox1.TabStop = false;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Tahoma", 9.75F);
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(37, 181);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(222, 21);
            this.label6.TabIndex = 2;
            this.label6.Text = "Employee Attendanc System";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // signup_loginbutton
            // 
            this.signup_loginbutton.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.signup_loginbutton.FlatAppearance.BorderSize = 0;
            this.signup_loginbutton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Red;
            this.signup_loginbutton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Red;
            this.signup_loginbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.signup_loginbutton.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.signup_loginbutton.Location = new System.Drawing.Point(28, 394);
            this.signup_loginbutton.Name = "signup_loginbutton";
            this.signup_loginbutton.Size = new System.Drawing.Size(214, 41);
            this.signup_loginbutton.TabIndex = 1;
            this.signup_loginbutton.Text = "SIGN IN";
            this.signup_loginbutton.UseVisualStyleBackColor = false;
            this.signup_loginbutton.Click += new System.EventHandler(this.signup_loginbutton_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(9)))), ((int)(((byte)(138)))));
            this.label5.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.label5.Location = new System.Drawing.Point(67, 362);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(134, 18);
            this.label5.TabIndex = 0;
            this.label5.Text = "Login Your Account";
            // 
            // EmployeeID
            // 
            this.EmployeeID.AutoSize = true;
            this.EmployeeID.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EmployeeID.Location = new System.Drawing.Point(306, 117);
            this.EmployeeID.Name = "EmployeeID";
            this.EmployeeID.Size = new System.Drawing.Size(106, 21);
            this.EmployeeID.TabIndex = 21;
            this.EmployeeID.Text = "EmployeeID:";
            // 
            // signup_EmployeeID
            // 
            this.signup_EmployeeID.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.signup_EmployeeID.Location = new System.Drawing.Point(310, 141);
            this.signup_EmployeeID.Multiline = true;
            this.signup_EmployeeID.Name = "signup_EmployeeID";
            this.signup_EmployeeID.Size = new System.Drawing.Size(279, 24);
            this.signup_EmployeeID.TabIndex = 22;
            // 
            // RegisterForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(603, 460);
            this.Controls.Add(this.signup_EmployeeID);
            this.Controls.Add(this.EmployeeID);
            this.Controls.Add(this.signup_showpassword);
            this.Controls.Add(this.signup_Button);
            this.Controls.Add(this.signup_password);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.signup_username);
            this.Controls.Add(this.Username);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.exit);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "RegisterForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "RegisterForm";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox signup_showpassword;
        private System.Windows.Forms.Button signup_Button;
        private System.Windows.Forms.TextBox signup_password;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox signup_username;
        private System.Windows.Forms.Label Username;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label exit;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button signup_loginbutton;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label EmployeeID;
        private System.Windows.Forms.TextBox signup_EmployeeID;
    }
}