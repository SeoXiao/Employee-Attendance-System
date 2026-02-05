using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Runtime.Remoting.Contexts;
using System.Threading;

namespace EmployeeAttendance
{
    public partial class leaveControl1 : UserControl
    {
        SqlConnection Connect = new SqlConnection(@"Data Source=LAPTOP-A93HENG6\SQLEXPRESS;Initial Catalog=project;Integrated Security=True;Encrypt=False");
        public leaveControl1()
        {
            InitializeComponent();
            displayLeaveData();
        }
        public void displayLeaveData()
        {
            LeaveData Ld = new LeaveData();
            List<LeaveData> leaveData = Ld.leaveListData();

            dataGridView1.DataSource = leaveData;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (empID.Text == ""
             || day_2.Value == null
            || approved.Text == ""
             || apvd.Value == null
             || active.Text == "")
            {
                MessageBox.Show("Please Fill all the Blank "
                    , "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (Connect.State == ConnectionState.Closed)
                {
                    try
                    {
                        Connect.Open();
                        string checkEmID = "SELECT COUNT(*) FROM leave WHERE EmployeeID = @emID";

                        using (SqlCommand checkEm = new SqlCommand(checkEmID, Connect))
                        {
                            checkEm.Parameters.AddWithValue("@emID", empID.Text.Trim());
                            int count = (int)checkEm.ExecuteScalar();

                            if (count >= 1)
                            {
                                MessageBox.Show(empID.Text.Trim() + "is aldready taken"
                                    , "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            else
                            {
                                string insertData = "INSERT INTO leave" +
                                    "(EmployeeID, Day, Approved, ApprovedDate, Working)" +
                                    "VALUES(@employeeID, @day, @approved, @approvedDate, @work)";

                                using (SqlCommand cmd = new SqlCommand(insertData, Connect))
                                {
                                    cmd.Parameters.AddWithValue("@employeeID", empID.Text.Trim());
                                    cmd.Parameters.AddWithValue("@day", this.day_2.Value);
                                    cmd.Parameters.AddWithValue("@approved", this.approved.Text.Trim());
                                    cmd.Parameters.AddWithValue("@approvedDate", this.apvd.Value);
                                    cmd.Parameters.AddWithValue("@work", this.active.Text.Trim());

                                    cmd.ExecuteNonQuery();

                                    displayLeaveData();
                                    MessageBox.Show("Successfully Added!",
                                     "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex
                            , "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        Connect.Close();
                    }
                }
            }
        }
    }
}
