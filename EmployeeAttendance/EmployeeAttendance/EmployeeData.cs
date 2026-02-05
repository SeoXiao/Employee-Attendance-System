using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.Remoting.Messaging;

namespace EmployeeAttendance
{
    internal class EmployeeData
    {
        public int ID { get; set; }
        public string EmployeeID { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string Email {  get; set; }
        public string Birthday { get; set; }
        public string Position { get; set; }
        public string Active { get; set; }

        SqlConnection connect = new SqlConnection(@"Data Source=LAPTOP-A93HENG6\SQLEXPRESS;Initial Catalog=project;Integrated Security=True;Encrypt=False");

        public List<EmployeeData> employeeListData()
        {
            List <EmployeeData> listData = new List<EmployeeData>();

            if(connect.State != ConnectionState.Open)
            {
                try
                {
                    connect.Open();

                    string selectData = "SELECT * FROM employees";

                    using(SqlCommand cmd = new SqlCommand(selectData,connect))
                    {
                        SqlDataReader reader = cmd.ExecuteReader();

                        while (reader.Read())
                        {
                            EmployeeData ed = new EmployeeData();
                            ed.ID = (int)reader["id"];
                            ed.EmployeeID = reader["employeeID"].ToString();
                            ed.LastName = reader["last_name"].ToString();
                            ed.FirstName = reader["first_name"].ToString();
                            ed.MiddleName = reader["middle_name"].ToString();
                            ed.Email = reader["email"].ToString();
                            ed.Birthday = reader["birthday"].ToString();
                            ed.Position = reader["position"].ToString();
                            ed.Active = reader["Active"].ToString();

                            listData.Add(ed);
                        }
                    }

                }
                catch (Exception ex)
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
