using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using Project.LibrarySystem_Component;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace Project
{
    public partial class Books : Form
    {
        string config = @"Data Source = .\SQLEXPRESS; Initial Catalog = project; User ID = project; Password= 123; Integrated Security = true;";

        public Books()
        {
            InitializeComponent();
        }
        public void loadata()
        {
            try
            {
                LoadBooks load = new LoadBooks();
                load.EXECUTE();

                dataGridViewBooks.Rows.Clear();
                foreach (BooksCrud books in LoadBooks.GetList()) {
                    dataGridViewBooks.Rows.Add(books.BookID, books.title, books.author, books.genra, books.quantity);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        // Formload to display the data from Sql into datadridview
        private void Books_Load(object sender, EventArgs e)
        {
            loadata();

        }


        //ComboBox to search a Genre of the books
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.Text.Equals("All"))
            {
                try
                {

                    SqlConnection conn = new SqlConnection(config);
                    conn.Open();
                    SqlCommand com = new SqlCommand("Select BookID,Title,Author,Genre, TotalQuantity from Books ", conn);
                    SqlDataReader reader = com.ExecuteReader();

                    while (reader.Read())
                    {
                        dataGridViewBooks.Rows.Add(reader.GetValue(0), reader.GetValue(1), reader.GetValue(2), reader.GetValue(3), reader.GetValue(4));
                    }


                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else if (comboBox1.Text.Equals(comboBox1.Text))
            {
                dataGridViewBooks.Rows.Clear();
                try
                {
                    SqlConnection conn = new SqlConnection(config);
                    conn.Open();
                    SqlCommand com = new SqlCommand("Select  BookID,Title,Author,Genre, TotalQuantity from Books Where Genre = '" + comboBox1.Text + "'", conn);
                    SqlDataReader reader = com.ExecuteReader();

                    while (reader.Read())
                    {
                        dataGridViewBooks.Rows.Add(reader.GetValue(0), reader.GetValue(1), reader.GetValue(2), reader.GetValue(3), reader.GetValue(4));
                    }


                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
        public static string Title, Author, Quantity, Genre;

        private void buttonAddBook_Click(object sender, EventArgs e)
        {

            AddBooks addBooks = new AddBooks(new Dashboard());
            addBooks.Show();

        }

        public static string ID;

        private void dataGridViewBooks_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
           
           
        }

   
        private void dataGridViewBooks_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string colName = dataGridViewBooks.Columns[e.ColumnIndex].Name;
            ID = this.dataGridViewBooks.CurrentRow.Cells[0].Value.ToString();
            if (colName == "Edit")
            {
                try
                {
                    SqlConnection conn = new SqlConnection(config);
                    conn.Open();
                    SqlCommand com = new SqlCommand("Select * from Books  Where BookID = '" + ID + "' ", conn);
                    SqlDataReader reader = com.ExecuteReader();

                    while (reader.Read())
                    {

                        Title = reader[1].ToString();
                        Author = reader[2].ToString();
                        Genre = reader[3].ToString();
                        Quantity = reader[5].ToString();
                        Update_Books update = new Update_Books(this);
                        update.Show();

                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

   
      
    }
}
