using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RM
{
    class MainClass
    {
        public static readonly string con_String =
            @"Data Source=localhost;Initial Catalog=RM;Integrated Security=True";

        //Methods to check user validity

        public static bool IsValidUser(string user, string pass)
        {
            bool isvalid = false;

          
            {
                using (SqlConnection con = new SqlConnection(con_String))
                {
                    string query = "SELECT * FROM Users WHERE username=@user AND upass=@pass";


                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@user", user);
                    cmd.Parameters.AddWithValue("@pass", pass);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        isvalid = true;
                        USER = dt.Rows[0]["uName"].ToString();
                    }
                }

                return isvalid;
            }
        }
            

        //create property for username 
        public static string user;
        public static string USER
        {
            get { return user; }
            private set { user = value; }

        }
    }
}

