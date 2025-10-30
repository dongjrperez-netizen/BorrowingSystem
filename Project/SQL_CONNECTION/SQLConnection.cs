using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project.SQL_CONNECTION
{
    public class SQLConnectionSingle
    {
        private static SqlConnection sqlConn = null;

        public void Connection()
        {
            if (sqlConn == null)
            {
                try
                {
                    sqlConn = new SqlConnection("Data Source=DESKTOP-STTTA1G\\SQLEXPRESS;Initial Catalog=LibrarySystem;Integrated Security=True;TrustServerCertificate=True");
                    sqlConn.Open();
                }
                catch (SqlException sq)
                {
                    MessageBox.Show("Connection error");
                    MessageBox.Show(sq.Message);
                }
            }
            else if (sqlConn.State == System.Data.ConnectionState.Closed)
            {
                sqlConn.Open();
            }
        }

        public SqlConnection GetConnection()
        {
            return sqlConn;
        }

        public void CLOSE()
        {
            if (sqlConn != null && sqlConn.State == System.Data.ConnectionState.Open)
            {
                sqlConn.Close();
                sqlConn.Dispose();
                sqlConn = null;
            }
        }
    }
}
