using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace EmployeeAttendance
{
    internal class LeaveData
    {
        public int ID { get; set; }
        public string EmployeeID { get; set; }
        public string Day { get; set; }
        public string Approved { get; set; }
        public string Approve_Date { get; set;}
        public string Working { get; set; }

        SqlConnection Connect = new SqlConnection(@"Data Source=LAPTOP-A93HENG6\SQLEXPRESS;Initial Catalog=project;Integrated Security=True;Encrypt=False");

        public List<LeaveData> leaveListData()
        {
          List<LeaveData> listData = new List<LeaveData>();
            if(Connect.State != ConnectionState.Open)
            {
                try
                {
                    Connect.Open();
                    string selectData = "SELECT * FROM leave";

                    using(SqlCommand cmd =  new SqlCommand(selectData, Connect))
                    {
                        SqlDataReader reader = cmd.ExecuteReader();

                        while (reader.Read())
                        {
                            LeaveData leaveData = new LeaveData();
                            leaveData.ID = (int)reader[ID];
                            leaveData.EmployeeID = reader["EmployeeID"].ToString();
                            leaveData.Day = reader["Day"].ToString();
                            leaveData.Approved = reader["Approved"].ToString();
                            leaveData.Approve_Date = reader["ApprovedDate"].ToString();
                            leaveData.Working = reader["Working"].ToString();

                            listData.Add(leaveData);

                        }
                    }
                }
                catch(Exception ex)
                {
                    Console.WriteLine("Error: " + ex);
                }
                finally
                {
                    Connect.Close();
                }
            }
            return listData;
        }
    }
}
