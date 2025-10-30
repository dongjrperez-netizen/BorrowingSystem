using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Project.SQL_CONNECTION;

namespace Project.LibrarySystem_Component
{
    
    internal class LoadBooks : ABSTRACTCLASS
    {
        private static ArrayList BookList = new ArrayList();

        public static ArrayList GetList()
        {
            return BookList;
        }
        public override void EXECUTE()
        {
            try
            {
                BookList.Clear();
                SQLConnectionSingle connectionSQL = new SQLConnectionSingle();
                connectionSQL.Connection();

                SqlConnection sqlConn = connectionSQL.GetConnection();
                string query = "Select * from Books";
                using (SqlCommand cmd = new SqlCommand(query, sqlConn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            BooksCrud booklist = new BooksCrud();

                            booklist.BookID = Convert.ToInt32(reader.GetValue(0));
                            booklist.title = reader.GetString(1);
                            booklist.author = reader.GetString(2);
                            booklist.genra = reader.GetString(3);
                            booklist.quantity = Convert.ToInt32(reader.GetValue(4));

                            BookList.Add(booklist);
                        }
                        reader.Close();
                    }
                }
                connectionSQL.CLOSE();
            }
            catch (Exception ex) {
                MessageBox.Show(ex.Message);
            }
        }
    }

    abstract class ABSTRACTCLASS {
        public abstract void EXECUTE();
    }

    class AddBook : ABSTRACTCLASS
    {
        private string title;
        private string author;
        private string genra;
        private int quantity;
        public AddBook(string title, string author, string genra, int quantity)
        {
            this.title = title;
            this.author = author;
            this.genra = genra;
            this.quantity = quantity;
        }
        public override void EXECUTE()
        {
            try
            {
                SQLConnectionSingle connectionSQL = new SQLConnectionSingle();
                connectionSQL.Connection();

                SqlConnection sqlConn = connectionSQL.GetConnection();

                string query = "EXEC AddBooks @Title, @Author, @Genra, @QTY";
                using (SqlCommand cmd = new SqlCommand(query, sqlConn))
                {
                    cmd.Parameters.AddWithValue(" @Title", title);
                    cmd.Parameters.AddWithValue(" @Author", author);
                    cmd.Parameters.AddWithValue(" @Genra", genra);
                    cmd.Parameters.AddWithValue(" @QTY", quantity);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Book Successfully Added!!", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);


                }
                connectionSQL.CLOSE();
            }
            catch (Exception ex) {
                MessageBox.Show(ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    
    }

    class BooksCrud {
        public int BookID { get; set; }
        public string title { get; set; }
        public string author { get; set; }
        public string genra { get; set; }
        public int quantity { get; set; }

    }
}
