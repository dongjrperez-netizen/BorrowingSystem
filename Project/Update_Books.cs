using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project
{
    public partial class Update_Books : Form
    {
        string config = @"Data Source = .\SQLEXPRESS; Initial Catalog = project; User ID = project; Password= 123; Integrated Security = true;";
        private Books books;
        public Update_Books(Books Load_books)
        {
            InitializeComponent();
            books = Load_books;
        }
        private void Update_Books_Load(object sender, EventArgs e)
        {
            textBox1Title.Text = Books.Title;
            textBox2Author.Text = Books.Author;
            textBox3QTY.Text = Books.Quantity;
            comboBoxGenre.Text = Books.Genre;
        }

        private void button6_Click(object sender, EventArgs e)
        {

            if (textBox1Title.Text == string.Empty && textBox2Author.Text == string.Empty && textBox3QTY.Text == string.Empty&& comboBoxGenre.Text == string.Empty) {
                label3Title.Visible = true;
                label5Author.Visible = true;
                label6Genre.Visible = true;
                label7Quantity.Visible = true;
            } else if (textBox1Title.Text == string.Empty) { 
                label3Title.Visible = true;
            }
            else if (textBox2Author.Text == string.Empty) {
                label5Author.Visible = true;
            }
            else if (comboBoxGenre.Text == string.Empty)
            {
                label6Genre.Visible = true;
            }
            else if (textBox3QTY.Text == string.Empty)
            {
                label7Quantity.Visible = true;
            }
            else
            {
                try
                {
                    SqlConnection conn = new SqlConnection(config);
                    conn.Open();
                    SqlCommand com = new SqlCommand("UPDATE Books SET Title = @Title, Author =@Author, Genre =@Genre , TotalQuantity =@Quantity  where BookID = '" + Books.ID + "'", conn);
                    com.Parameters.AddWithValue("@Title", textBox1Title.Text);
                    com.Parameters.AddWithValue("@Author", textBox2Author.Text);
                    com.Parameters.AddWithValue("@Genre", comboBoxGenre.Text);
                    com.Parameters.AddWithValue("@Quantity", textBox3QTY.Text);

                    com.ExecuteNonQuery();
                    books.loadata();
                    MessageBox.Show("Update save!!", "Message", MessageBoxButtons.OK);


                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void textBox1Title_Enter(object sender, EventArgs e)
        {
            label3Title.Visible = false;
        }

        private void textBox2Author_Enter(object sender, EventArgs e)
        {
            label5Author.Visible = false;
        }

        private void comboBoxGenre_Enter(object sender, EventArgs e)
        {
            label6Genre.Visible = false;
        }

        private void textBox3QTY_Enter(object sender, EventArgs e)
        {
            label7Quantity.Visible = false;
        }
    }
}
