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
using System.Diagnostics.Eventing.Reader;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;

namespace EmployeeAttendance
{
    public partial class Add_Employee : UserControl
    {
        SqlConnection connect = new SqlConnection(@"Data Source=LAPTOP-A93HENG6\SQLEXPRESS;Initial Catalog=project;Integrated Security=True;Encrypt=False");

        public Add_Employee()
        {
            InitializeComponent();
            // to display the data from database/table data to your datagrid view
           displayEmployeeData();
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }
        public void displayEmployeeData()
        {
            EmployeeData ed = new EmployeeData();
            List<EmployeeData> listData = ed.employeeListData();

            dataGridView1.DataSource = listData;
        }
        private void Atd_Addbtn_Click(object sender, EventArgs e)
        {
            if (employee_id.Text == ""
                || last_name.Text == ""
                || first_name.Text == ""
                || middlename.Text == ""
                || email.Text == ""
                || birthday.Value == null
                || active.Text == "" )
            {
                MessageBox.Show("Please fill all the blank fields "
                    , "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if(connect.State == ConnectionState.Closed)
                {
                    try
                    {
                        connect.Open();
                        string checkEmID = "SELECT COUNT(*) FROM employees WHERE employeeID = @emID";

                        using (SqlCommand checkEM = new SqlCommand(checkEmID, connect))
                        {
                            checkEM.Parameters.AddWithValue("@emID", employee_id.Text.Trim());
                            int count = (int)checkEM.ExecuteScalar();

                            if (count >= 1)
                            {
                                MessageBox.Show(employee_id.Text.Trim() + " is already taken "
                                 , "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            else
                            {
                                string insertData = "INSERT INTO employees" +
                                    "(employeeID, last_name, first_name, middle_name" +
                                    ", email, birthday, position,Active) " +
                                    "VALUES(@employeeID,@lastname,@firstname,@middlename" +
                                    ",@email,@birthday,@position,@active)";

                                using (SqlCommand cmd = new SqlCommand(insertData, connect))
                                {
                                    cmd.Parameters.AddWithValue("@employeeID", employee_id.Text.Trim());
                                    cmd.Parameters.AddWithValue("@lastname", last_name.Text.Trim());
                                    cmd.Parameters.AddWithValue("@firstname", first_name.Text.Trim());
                                    cmd.Parameters.AddWithValue("@middlename", middlename.Text.Trim());
                                    cmd.Parameters.AddWithValue("@email", email.Text.Trim());
                                    cmd.Parameters.AddWithValue("@birthday", this.birthday.Value);
                                    cmd.Parameters.AddWithValue("@position", position.Text.Trim());
                                    cmd.Parameters.AddWithValue("@active", active.Text.Trim());

                                    cmd.ExecuteNonQuery();

                                    displayEmployeeData();
                                        MessageBox.Show("Successfully Added!",
                                            "Information Message ", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                    clearfields();
                                }
                            }
                        }
                    }
                    catch(Exception ex)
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
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                employee_id.Text = row.Cells[1].Value.ToString();
                last_name.Text = row.Cells[2].Value.ToString();
                first_name.Text = row.Cells[3].Value.ToString();
                middlename.Text = row.Cells[4].Value.ToString();
                email.Text = row.Cells[5].Value.ToString();
                birthday.Text = row.Cells[6].Value.ToString();
                position.Text = row.Cells[7].Value.ToString();
                active.Text = row.Cells[8].Value.ToString();
            }
        }
        private void id_TextChanged(object sender, EventArgs e)
        {
        
        }
        private void  clearfields()
        {
            employee_id.Text = "";
            last_name.Text = "";
            first_name.Text = "";
            middlename.Text = "";
            email.Text = "";
            birthday.Text = "";
            position.Text = "";
            active.Text = "";
        }
        private void Atd_Updatebtn_Click(object sender, EventArgs e)
        {
            if (employee_id.Text == ""
               || last_name.Text == ""
               || first_name.Text == ""
               || middlename.Text == ""
               || email.Text == ""
               || birthday.Value == null
               || position.Text == ""
               || active.Text == "")
            {
                MessageBox.Show("Please fill all the blank fields "
                    , "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                DialogResult check = MessageBox.Show("Are you sure you want to UPDATE +" +
                    "EmployeeID: " + employee_id.Text.Trim() + "?", "Confirmation Message"
                    , MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                if (check == DialogResult.Yes)
                {
                    try
                    {
                        connect.Open();
                        string updateData = "UPDATE employees SET last_name = @lastname, first_name = @firstname" +
                            ", middle_name = @middlename, email = @email, birthday = @birthday, position = @position, Active = @active " +
                            "WHERE employeeID = @employeeID";

                        using(SqlCommand cmd = new SqlCommand(updateData, connect))
                        {
                            cmd.Parameters.AddWithValue("@employeeID", employee_id.Text.Trim());
                            cmd.Parameters.AddWithValue("@lastname", last_name.Text.Trim());
                            cmd.Parameters.AddWithValue("@firstname", first_name.Text.Trim());
                            cmd.Parameters.AddWithValue("@middlename", middlename.Text.Trim());
                            cmd.Parameters.AddWithValue("@email", email.Text.Trim());
                            cmd.Parameters.AddWithValue("@birthday", this.birthday.Value);
                            cmd.Parameters.AddWithValue("@position", position.Text.Trim());
                            cmd.Parameters.AddWithValue("@active", active.Text.Trim());

                            cmd.ExecuteNonQuery();

                            displayEmployeeData();
                            MessageBox.Show("Successfully Updated!",
                                "Information Message ", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            clearfields();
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
        private void clearbtn_Click(object sender, EventArgs e)
        {
            clearfields();
        }
        private void Atd_Deletebtn_Click(object sender, EventArgs e)
        {
            if (employee_id.Text == ""
                 || last_name.Text == ""
                 || first_name.Text == ""
                 || middlename.Text == ""
                 || email.Text == ""
                 || birthday.Value == null
                 || position.Text == ""
                 || active.Text == "")
            {
                MessageBox.Show("Please fill all the blank fields "
                    , "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                DialogResult check = MessageBox.Show("Are you sure you want to DELETE +" +
                    "EmployeeID: " + employee_id.Text.Trim() + "?", "Confirmation Message"
                    , MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                if (check == DialogResult.Yes)
                {
                    try
                    {
                        connect.Open();
                        string deleteData = "DELETE FROM employees WHERE employeeID = @employeeID, Active = @active";

                        using (SqlCommand cmd = new SqlCommand(deleteData, connect))
                        {
                            cmd.Parameters.AddWithValue("@active", active.Text.Trim());
                            cmd.Parameters.AddWithValue("@employeeID", employee_id.Text.Trim());

                            cmd.ExecuteNonQuery();

                            displayEmployeeData();
                            MessageBox.Show("Successfully Deleted!",
                                "Information Message ", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            clearfields();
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
