using System;
using System.Data;
using System.Data.SqlClient;

namespace PhishGuard
{
   public  class DBmanager
    {
        private string connectionString =
            @"Data Source=SHEIKH1122;Initial Catalog=PhishGuardDB;Integrated Security=True;Encrypt=False";

        private SqlConnection con;

        public DBmanager()
        {
            con = new SqlConnection(connectionString);
        }

       
        public void OpenConnection()
        {
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
        }

      
        public void CloseConnection()
        {
            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }
        }

        
        public int ExecuteQuery(string query, SqlParameter[] parameters = null)
        {
            try
            {
                OpenConnection();

                SqlCommand cmd = new SqlCommand(query, con);

                if (parameters != null)
                {
                    cmd.Parameters.AddRange(parameters);
                }

                return cmd.ExecuteNonQuery();
            }
            finally
            {
                CloseConnection();
            }
        }

  
        public DataTable GetData(string query, SqlParameter[] parameters = null)
        {
            DataTable dt = new DataTable();

            try
            {
                OpenConnection();

                SqlCommand cmd = new SqlCommand(query, con);

                if (parameters != null)
                {
                    cmd.Parameters.AddRange(parameters);
                }

                SqlDataAdapter da = new SqlDataAdapter(cmd);

                da.Fill(dt);

                return dt;
            }
            finally
            {
                CloseConnection();
            }
        }
    }
}