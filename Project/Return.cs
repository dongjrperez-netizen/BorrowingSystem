using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project
{
    public partial class Return : Form
    {
        string config = @"Data Source = .\SQLEXPRESS; Initial Catalog = project; User ID = project; Password= 123; Integrated Security = true;";
        
        public Return()
        {
            InitializeComponent();
          
        }   
       

        /*Button to return Books*/
        private void button12_Click(object sender, EventArgs e)
        {
            if (textBoxRegisterID.Text == "Enter ID") {
                label10Required.Visible = true;
            } else {
                if (count == 0)
                {
                    MessageBox.Show("Please click the go first!!", " ", MessageBoxButtons.OK);
                }
                else
                {
                    returnBookBook_update();
                    MessageBox.Show("Books return successfully", "", MessageBoxButtons.OK);
                    textBoxRegisterID.Text = "";
                    

                }
            }
        
        }
        /*Button click go to retrieve and show store in combobox 
         * the BookID data from retrieveBook method*/
        private void button1_Click(object sender, EventArgs e)
        {
            getBook_count();
            retrieveBook();
            comboBox1.Items.Clear();
            if (count == 1)
            {
                foreach (Library Bookid in Crud.getList())
                {
                    int IDB = Bookid.BookID;
                    comboBox1.Items.Add(IDB);

                }
            }
            else if (count == 2)
            {

                foreach (Library Bookid in Crud.getList())
                {
                    int IDB = Bookid.BookID;
                    comboBox1.Items.Add(IDB);

                }

            }
            else if (count == 3)
            {
                foreach (Library Bookid in Crud.getList())
                {
                    int IDB = Bookid.BookID;
                    comboBox1.Items.Add(IDB);

                }

            }
            else if (count == 4)
            {

                foreach (Library Bookid in Crud.getList())
                {
                    int IDB = Bookid.BookID;
                    comboBox1.Items.Add(IDB);

                }

            }
            else if (count == 5)
            {
              
                foreach (Library Bookid in Crud.getList())
                {
                    int IDB = Bookid.BookID;
                    comboBox1.Items.Add(IDB);

                }
               
               

            }
            else {
                MessageBox.Show("No data retrieve", "", MessageBoxButtons.OK);
            }
            try
            {
                foreach (var combo in comboBox1.Items)
                {

                    SqlConnection conn = new SqlConnection(config);
                    conn.Open();
                    SqlCommand com = new SqlCommand("Select Title from Books where BookID = '" + combo + "'", conn);
                    SqlDataReader reader = com.ExecuteReader();
                    while (reader.Read())
                    {
                        string title = reader.GetValue(0).ToString();
                        checkedListBox1.Items.Add(title);
                        Crud.Title(title);

                    }

                }
                comboBox1.Items.Clear();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
           
        }

        /*This method function retrieve Borrowed ID from borrowedInfo table in SQL and count the 
       * BooksID and use retrieve data in other function*/
        public static int count = 0;
        public static int BRID = 0;
        public void getBook_count()
        {

            try
            {
                SqlConnection conn = new SqlConnection(config);
                conn.Open();
                SqlCommand com = new SqlCommand("Select BorrowedID from BorrowInfo where RegisterID = '" + textBoxRegisterID.Text + "'", conn);
                SqlDataReader reader = com.ExecuteReader();
                while (reader.Read())
                {
                    BRID = Convert.ToInt32(reader.GetValue(0));

                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            try
            {
                SqlConnection conn = new SqlConnection(config);
                conn.Open();
                SqlCommand com = new SqlCommand("Select count(*) from BooksBorrowed where BorrowedID = '" + BRID + "'", conn);
                SqlDataReader reader = com.ExecuteReader();
                while (reader.Read())
                {
                    count = Convert.ToInt32(reader.GetValue(0));

                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        /*This method function retrieve all books Id that member borrowed
         and also I use Crud to store multiple BookID in 1 person*/
        public void retrieveBook()
        {
            Crud.delete();
            try
            {
                SqlConnection conn = new SqlConnection(config);
                conn.Open();
                SqlCommand com = new SqlCommand("Select BookID from BooksBorrowed where BorrowedID = '" + BRID + "'", conn);
                SqlDataReader reader = com.ExecuteReader();

                while (reader.Read())
                {
                    int BID = Convert.ToInt32(reader.GetValue(0));
                    Crud.BookID(BID);

                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }
            
          
        }

        /*This Method function update all Books Quantity if the BookID has retrieve 
        and it only update depend on the retrieve bookid*/
        public void returnBookBook_update()
        {

            try
            {
                foreach (var item in checkedListBox1.CheckedItems)
                {
                    SqlConnection conn = new SqlConnection(config);
                    conn.Open();
                    SqlCommand com = new SqlCommand("UPDATE Books SET CurrentQuantity = CurrentQuantity + @QTY1  WHERE Title = @Title", conn);
                    com.Parameters.AddWithValue("@QTY1", 1);
                    com.Parameters.AddWithValue("@Title", item);
                    com.ExecuteNonQuery();
                    conn.Close();
                }
            }
            catch (Exception ex) {
                MessageBox.Show(ex.Message);
            }

        }

        /*This method fucnction delete the BorrowedID and BookID in Sql Table BoosBrrowed*/
        public void Delete_Borrowed_BookID() {
            try
            {
                foreach (var item in checkedListBox1.CheckedItems)
                {
                    SqlConnection conn = new SqlConnection(config);
                    conn.Open();
                    SqlCommand com = new SqlCommand("UPDATE Books SET CurrentQuantity = CurrentQuantity + @QTY1  WHERE Title = @Title", conn);
                    com.Parameters.AddWithValue("@QTY1", 1);
                    com.Parameters.AddWithValue("@Title", item);
                    com.ExecuteNonQuery();
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void textBoxRegisterID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("Number only!!", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void textBoxRegisterID_Enter(object sender, EventArgs e)
        {
            if (textBoxRegisterID.Text == "Enter ID")
            {
                textBoxRegisterID.Text = "";

                textBoxRegisterID.ForeColor = Color.Black;
            }
            label10Required.Visible = false;
        }

        private void textBoxRegisterID_Leave(object sender, EventArgs e)
        {

            if (textBoxRegisterID.Text == "")
            {
                textBoxRegisterID.Text = "Enter ID";

                textBoxRegisterID.ForeColor = Color.Silver;
            }
        }

        private void Return_Load(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void checkedListBox1_ItemCheck(object sender, ItemCheckEventArgs e)
        {
           
            
                comboBox1.Items.Add(checkedListBox1.SelectedItem);
            

                
           
        }
    }
}
