using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeAttendance
{
    internal class AttendanceData
    {
        public int ID { get; set; }
        public string EmployeeID { get; set; }
        public string Time_In { get; set; }
        public string BreakTime { get; set; }
        public string Time_Out { get; set; }
        public string Status {  get; set; }
        public string Active { get; set; }
        

        SqlConnection Connect = new SqlConnection(@"Data Source=LAPTOP-A93HENG6\SQLEXPRESS;Initial Catalog=project;Integrated Security=True;Encrypt=False");

        public List<AttendanceData> attendanceListData()
        {
            List<AttendanceData> listData = new List<AttendanceData>();
            if (Connect.State != ConnectionState.Open)
            {
                try
                {
                    Connect.Open();
                    string selectData = "SELECT * FROM attendance";

                    using (SqlCommand cmd = new SqlCommand(selectData, Connect))
                    {
                        SqlDataReader reader = cmd.ExecuteReader();

                        while (reader.Read())
                        {
                            AttendanceData atd = new AttendanceData();
                            atd.ID = (int)reader[ID];
                            atd.EmployeeID = reader["EmployeeID"].ToString();
                            atd.Time_In = reader["Time_In"].ToString();
                            atd.BreakTime = reader["BreakTime"].ToString();
                            atd.Time_Out = reader["Time_Out"].ToString();
                            atd.Status = reader["Status"].ToString();
                            atd.Active = reader["Active"].ToString();
                           
                            listData.Add(atd);
                        }
                    }
                }
                catch (Exception ex)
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
