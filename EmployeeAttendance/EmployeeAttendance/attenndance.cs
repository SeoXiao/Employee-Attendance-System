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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Runtime.Remoting.Contexts;
using System.Threading;
namespace EmployeeAttendance
{
    public partial class attenndance : UserControl
    {
        SqlConnection Connect = new SqlConnection(@"Data Source=LAPTOP-A93HENG6\SQLEXPRESS;Initial Catalog=project;Integrated Security=True;Encrypt=False");
        public attenndance()
        {
            InitializeComponent();

            displayAttendanceData();
        }
        public void displayAttendanceData()
        {
            AttendanceData atdData = new AttendanceData();
            List<AttendanceData> listData = atdData.attendanceListData();

            dataGridView1.DataSource = listData;
        }
        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }
        private void timeinbtn_Click_1(object sender, EventArgs e)
        {
            if (emplID.Text == ""
              || stime.Value == null)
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
                        string checkEmID = "SELECT COUNT(*) FROM attendance WHERE EmployeeID = @emID";

                        using (SqlCommand checkEm = new SqlCommand(checkEmID, Connect))
                        {
                            checkEm.Parameters.AddWithValue("@emID", emplID.Text.Trim());
                            int count = (int)checkEm.ExecuteScalar();

                            if (count >= 1)
                            {
                                MessageBox.Show(emplID.Text.Trim() + "already time in"
                                    , "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            else
                            {
                                string insertData = "INSERT INTO attendance" +
                                    "(EmployeeID, Time_In, Status, Active)" +
                                    "VALUES(@employeeID,@timein,@status, @active)";

                                using (SqlCommand cmd = new SqlCommand(insertData, Connect))
                                {
                                    cmd.Parameters.AddWithValue("@employeeID", emplID.Text.Trim());
                                    cmd.Parameters.AddWithValue("@timein", this.stime.Value);
                                    cmd.Parameters.AddWithValue("@status", this.status.Text.Trim());
                                    cmd.Parameters.AddWithValue("@active", this.active.Text.Trim());

                                    cmd.ExecuteNonQuery();

                                    displayAttendanceData();

                                    clearFields();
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
        private void timeinbtn_Click(object sender, EventArgs e)
        {
           
        }
        private void timeoutbtn_Click(object sender, EventArgs e)
        {

        }
        public void clearFields()
        {
            emplID.Text = "";
            stime.Text = "";
            status.Text = "";
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                emplID.Text = row.Cells[1].Value.ToString();
                stime.Text = row.Cells[2].Value.ToString();
                status.Text = row.Cells[3].Value.ToString();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (stime.Value == null)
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
                        string checkEmID = "SELECT COUNT(*) FROM attendance WHERE EmployeeID = @empID";

                        using (SqlCommand checkEm = new SqlCommand(checkEmID, Connect))
                        {
                            checkEm.Parameters.AddWithValue("@empID", emplID.Text.Trim());
                            int count = (int)checkEm.ExecuteScalar();

                            if (count >= 1)
                            {
                                MessageBox.Show(emplID.Text.Trim() + "already time out"
                                    , "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            else
                            {
                                string updateData = "UPDATE attendance SET Time_Out = @timeout, Status = @status";

                                using (SqlCommand cmd = new SqlCommand(updateData, Connect))
                                {
                                    cmd.Parameters.AddWithValue("@timeout", this.stime.Value);
                                    cmd.Parameters.AddWithValue("@status", status.Text.Trim());

                                    cmd.ExecuteNonQuery();

                                    displayAttendanceData();
                                    MessageBox.Show("Successfully Added!",
                                     "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                    clearFields();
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

        private void breakbtn_Click(object sender, EventArgs e)
        {
            if (stime.Value == null)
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
                        string checkEmID = "SELECT COUNT(*) FROM attendance WHERE EmployeeID = @empID";

                        using (SqlCommand checkEm = new SqlCommand(checkEmID, Connect))
                        {
                            checkEm.Parameters.AddWithValue("@empID", emplID.Text.Trim());
                            int count = (int)checkEm.ExecuteScalar();

                            if (count >= 2)
                            {
                                MessageBox.Show(emplID.Text.Trim() + "already break"
                                    , "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            else
                            {
                                string updateData = "UPDATE attendance SET BreakTime = @breaktime ";

                                using (SqlCommand cmd = new SqlCommand(updateData, Connect))
                                {
                                    cmd.Parameters.AddWithValue("@breaktime", this.stime.Value);

                                    cmd.ExecuteNonQuery();

                                    displayAttendanceData();

                                    clearFields();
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
