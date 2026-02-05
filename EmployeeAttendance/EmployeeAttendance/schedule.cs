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
using System.IO;
using System.Security.Cryptography.X509Certificates;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace EmployeeAttendance
{
    public partial class schedule : UserControl
    {
        SqlConnection connect = new SqlConnection(@"Data Source=LAPTOP-A93HENG6\SQLEXPRESS;Initial Catalog=project;Integrated Security=True;Encrypt=False");
        public schedule()
        {
            InitializeComponent();

            displayScheduleData();
        }
        public void displayScheduleData()
        {
            ScheduleData sd = new ScheduleData();
            List<ScheduleData> listData = sd.scheduleListData();

            dataGridView1.DataSource = listData;
        }

        private void addbtn_Click(object sender, EventArgs e)
        {
            if (employeeid.Text == ""
               || start.Value == null
               || end.Value == null
               || timein.Value == null
               || timeout.Value == null
               || Break.Value== null
               || active.Text == "")
            {
                MessageBox.Show("Please Fill all the Blank "
                    , "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (connect.State == ConnectionState.Closed)
                {
                    try
                    {
                        connect.Open();
                        string checkEmID = "SELECT COUNT(*) FROM schedule WHERE employeeID = @emID";

                        using (SqlCommand checkEm = new SqlCommand(checkEmID, connect))
                        {
                            checkEm.Parameters.AddWithValue("@emID", employeeid.Text.Trim());
                            int count = (int)checkEm.ExecuteScalar();

                            if (count >= 1)
                            {
                                MessageBox.Show(employeeid.Text.Trim() + "is aldready taken"
                                    , "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            else
                            {
                                string insertData = "INSERT INTO schedule" +
                                    "(employeeID, starts, ends, time_in, time_out, BreakTime, Active)" +
                                    "VALUES(@employeeID, @start, @end, @timein, @timeout, @Breaktime, @active)";

                                using (SqlCommand cmd = new SqlCommand(insertData, connect))
                                {
                                    cmd.Parameters.AddWithValue("@employeeID", employeeid.Text.Trim());
                                    cmd.Parameters.AddWithValue("@start", this.start.Value);
                                    cmd.Parameters.AddWithValue("@end", this.end.Value);
                                    cmd.Parameters.AddWithValue("@timein", this.timein.Value);
                                    cmd.Parameters.AddWithValue("@timeout", this.timeout.Value);
                                    cmd.Parameters.AddWithValue("@Breaktime", this.Break.Value);
                                    cmd.Parameters.AddWithValue("@active", active.Text.Trim());

                                    cmd.ExecuteNonQuery();

                                    displayScheduleData();
                                    MessageBox.Show("Successfully Added!",
                                     "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                    ClearField();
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
                        connect.Close();
                    }
                }
            }
        }
        private void label3_Click(object sender, EventArgs e)
        {

        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                employeeid.Text = row.Cells[1].Value.ToString();
                start.Text = row.Cells[2].Value.ToString();
                end.Text = row.Cells[3].Value.ToString();
                timein.Text = row.Cells[4].Value.ToString();
                timeout.Text = row.Cells[5].Value.ToString();
                Break.Text = row.Cells[6].Value.ToString();
                active.Text = row.Cells[7].Value.ToString();
            }
        }
        private void updt_btn_Click(object sender, EventArgs e)
        {
            if (employeeid.Text == ""
               || start.Text == ""
               || end.Text == ""
               || timein.Text == ""
               || timeout.Text == ""
               || Break.Text == ""
               || active.Text == "")
            {
                MessageBox.Show("Please fill all the blank fields "
                    , "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                DialogResult check = MessageBox.Show("Are you sure you want to UPDATE +" +
                    "EmployeeID: " + employeeid.Text.Trim() + "?", "Confirmation Message"
                    , MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                if (check == DialogResult.Yes)
                {
                    try
                    {
                        connect.Open();
                        string updateData = "UPDATE schedule SET starts = @start, ends = @end" +
                            ", time_in = @timein, time_out = @timeout, BreakTime = @breaktime Active = @active " +
                            "WHERE employeeID = @employeeID";

                        using (SqlCommand cmd = new SqlCommand(updateData, connect))
                        {
                            cmd.Parameters.AddWithValue("@employeeID", employeeid.Text.Trim());
                            cmd.Parameters.AddWithValue("@start", this.start.Value);
                            cmd.Parameters.AddWithValue("@end", this.end.Value);
                            cmd.Parameters.AddWithValue("@timein", this.timein.Value);
                            cmd.Parameters.AddWithValue("@timeout", this.timeout.Value);
                            cmd.Parameters.AddWithValue("@breaktime", this.Break.Value);
                            cmd.Parameters.AddWithValue("@active", active.Text.Trim());

                            cmd.ExecuteNonQuery();

                            displayScheduleData();
                            MessageBox.Show("Successfully Updated!",
                                "Information Message ", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            ClearField();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex
                        , "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        connect.Close();
                    }
                }
                else
                {
                    MessageBox.Show("Cancelled."
                    , "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
        private void ClearField()
        {
            employeeid.Text = "";
            start.Text = "";
            end.Text = "";
            timein.Text = "";
            timeout.Text = "";
            Break.Text = "";
            active.Text = "";
        }

        private void clearbtn_Click(object sender, EventArgs e)
        {
            ClearField();
        }
        private void button3_Click(object sender, EventArgs e)
        {
            if (employeeid.Text == ""
                 || start.Text == ""
                 || end.Text == ""
                 || timein.Text == ""
                 || timeout.Text == ""
                 || Break.Text == ""
                 || active.Text == "")
            {
                MessageBox.Show("Please fill all the blank fields "
                    , "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                DialogResult check = MessageBox.Show("Are you sure you want to DELETE +" +
                    "EmployeeID: " + employeeid.Text.Trim() + "?", "Confirmation Message"
                    , MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                if (check == DialogResult.Yes)
                {
                    try
                    {
                        connect.Open();
                        string deleteData = "DELETE FROM schedule WHERE employeeID = @employeeID, Active = @active";

                        using (SqlCommand cmd = new SqlCommand(deleteData, connect))
                        {
                            cmd.Parameters.AddWithValue("@active", active.Text.Trim());
                            cmd.Parameters.AddWithValue("@employeeID", employeeid.Text.Trim());

                            cmd.ExecuteNonQuery();

                            displayScheduleData();
                            MessageBox.Show("Successfully Deleted!",
                                "Information Message ", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            ClearField();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex
                        , "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        connect.Close();
                    }
                }
                else
                {
                    MessageBox.Show("Cancelled."
                    , "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}
