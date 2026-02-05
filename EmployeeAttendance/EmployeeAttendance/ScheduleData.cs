using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeAttendance
{
    internal class ScheduleData
    {
        public int ID { get; set; }
        public string EmployeeID { get; set; }
        public string Start { get; set; }
        public string End { get; set; }
        public string Time_In { get; set; }
        public string Time_Out { get; set; }
        public string Break { get; set; }
        public string Active { get; set; }

        SqlConnection connect = new SqlConnection(@"Data Source=LAPTOP-A93HENG6\SQLEXPRESS;Initial Catalog=project;Integrated Security=True;Encrypt=False");

        public List<ScheduleData> scheduleListData()
        {
            List<ScheduleData> listData = new List<ScheduleData> ();

            if (connect.State != ConnectionState.Open)
            {
                try
                {
                    connect.Open();

                    string selectData = "SELECT * FROM schedule";

                    using (SqlCommand cmd = new SqlCommand(selectData, connect))
                    {
                        SqlDataReader reader = cmd.ExecuteReader();

                        while (reader.Read())
                        {
                            ScheduleData sd = new ScheduleData();
                            sd.ID = (int)reader["id"];
                            sd.EmployeeID = reader["employeeID"].ToString();
                            sd.Start = reader["starts"].ToString();
                            sd.End = reader["ends"].ToString();
                            sd.Time_In = reader["time_in"].ToString();
                            sd.Time_Out = reader["time_out"].ToString();
                            sd.Break = reader["BreakTime"].ToString();
                            sd.Active = reader["Active"].ToString();

                            listData.Add(sd);
                        }
                    }
                }
                catch(Exception ex)
                {
                    Console.WriteLine("Error: " + ex);
                }
                finally
                {
                    connect.Close();
                }
            }
            return listData;
        }
    }
}
