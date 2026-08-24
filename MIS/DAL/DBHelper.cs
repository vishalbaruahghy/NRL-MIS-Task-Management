using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace MIS.DAL
{
    public class DBHelper
    {
        private SqlConnection con;

        public DBHelper()
        {
            con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString);
        }

        public SqlConnection GetConnection()
        {
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }

            return con;
        }

        public void CloseConnection()
        {
            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }
        }
    }
}