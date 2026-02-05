using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EmployeeAttendance
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }
        private void Shutdwn_Click(object sender, EventArgs e)
        {
            DialogResult check = MessageBox.Show("Are you sure you want to log out? "
                , "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if(check == DialogResult.Yes)
            {
                Form1 loginForm = new Form1();
                loginForm.Show();
                this.Hide();
            }
        }

        private void labas_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void schedule1_Load(object sender, EventArgs e)
        {

        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void add_Employee2_Load(object sender, EventArgs e)
        {

        }

        private void schedule2_Load(object sender, EventArgs e)
        {
            
        }

        private void attenndance2_Load(object sender, EventArgs e)
        {
          
        }

        private void empl_btn_Click(object sender, EventArgs e)
        {
            add_Employee1.Visible = true;
            schedule2.Visible = false;
            attenndance2.Visible = false;
            leaveControl11.Visible = false;
        }
        private void schd_btn_Click(object sender, EventArgs e)
        {
            add_Employee1.Visible = false;
            schedule2.Visible = true;
            attenndance2.Visible = false;
            leaveControl11.Visible = false;
        }

        private void atdn_btn_Click(object sender, EventArgs e)
        {
            add_Employee1.Visible = false;
            schedule2.Visible = false;
            attenndance2.Visible = true;
            leaveControl11.Visible = false;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            add_Employee1.Visible = false;
            schedule2.Visible = false;
            attenndance2.Visible = false;
            leaveControl11.Visible= true;
        }

    }
}
