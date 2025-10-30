using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Project
{
    public partial class Borrow : Form
    {
        string config = @"Data Source = .\SQLEXPRESS; Initial Catalog = project; User ID = project; Password= 123; Integrated Security = true;";
       private Dashboard dashboards;
        public Borrow(Dashboard dashboard)
        {
            InitializeComponent();
            dashboards = dashboard;
           
        }
        int librarianID = Form_Login.LID;
        private void Borrow_Load(object sender, EventArgs e)
        {
            label5LID.Text = librarianID.ToString();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            textBoxbookid1.Visible = true;
            textBoxbookid2.Visible = false;
            textBoxbookid3.Visible = false;
            textBoxbookid4.Visible = false;
            textBoxbookid5.Visible = false;
            textBoxbookid2.Text = "";
            textBoxbookid3.Text = "";
            textBoxbookid4.Text = "";
            textBoxbookid5.Text = "";
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            textBoxbookid1.Visible = true;
            textBoxbookid2.Visible = true;
            textBoxbookid3.Visible = false;
            textBoxbookid4.Visible = false;
            textBoxbookid5.Visible = false;

            textBoxbookid3.Text = "";
            textBoxbookid4.Text = "";
            textBoxbookid5.Text = "";
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            textBoxbookid1.Visible = true;
            textBoxbookid2.Visible = true;
            textBoxbookid3.Visible = true;
            textBoxbookid4.Visible = false;
            textBoxbookid5.Visible = false;

            textBoxbookid4.Text = "";
            textBoxbookid5.Text = "";
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            textBoxbookid1.Visible = true;
            textBoxbookid2.Visible = true;
            textBoxbookid3.Visible = true;
            textBoxbookid4.Visible = true;
            textBoxbookid5.Visible = false;
            textBoxbookid5.Text = "";
        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {
            textBoxbookid1.Visible = true;
            textBoxbookid2.Visible = true;
            textBoxbookid3.Visible = true;
            textBoxbookid4.Visible = true;
            textBoxbookid5.Visible = true;
        }
     
        int BRID=0;
        //This is for borowing
        
        private void button1_Click(object sender, EventArgs e)
        {
           

            if (textBoxRegisterID.Text == "" )
            {
                label3warning.Visible = true;

            }
            else
            {
                int RID = 0;
                using (SqlConnection connection = new SqlConnection(config))
                {
                    connection.Open();
                    SqlTransaction transaction = connection.BeginTransaction();
                    string sqlCommand1 = "Select RegisterID from Registration where RegisterID = @RID";
                    string sqlCommand2 = "Select BorrowedID from BorrowInfo where RegisterID  = @BID";

                    try
                    {
                        using (SqlCommand command1 = new SqlCommand(sqlCommand1, connection, transaction))
                        {
                            command1.Parameters.AddWithValue("@RID", textBoxRegisterID.Text);
                            using (SqlDataReader reader = command1.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    RID = Convert.ToInt32(reader.GetValue(0));

                                }
                            }

                        }
                        using (SqlCommand command2 = new SqlCommand(sqlCommand2, connection, transaction))
                        {
                            command2.Parameters.AddWithValue("@BID", textBoxRegisterID.Text);
                            using (SqlDataReader reader = command2.ExecuteReader())
                            {
                                while (reader.Read())
                                {

                                    BRID = Convert.ToInt32(reader.GetValue(0));
                                }
                            }
                        }
                        transaction.Commit();

                    }
                    catch (Exception ex)
                    {

                        transaction.Rollback();
                        MessageBox.Show(ex.Message);
                    }


                }
                if (textBoxRegisterID.Text.Equals(RID.ToString()))
                {
                    if (BRID == 0)
                    {
                        savebororowinfo();

                        try
                        {
                            SqlConnection conn = new SqlConnection(config);
                            conn.Open();
                            SqlCommand comm = new SqlCommand("Select BorrowedID from BorrowInfo  WHERE RegisterID = '" + textBoxRegisterID.Text + "'", conn);
                            SqlDataReader reader = comm.ExecuteReader();
                            while (reader.Read())
                            {
                                BRID = Convert.ToInt32(reader.GetValue(0));
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                        choicesRadioutton();
 
                    }
                    else
                    {
                        choicesRadioutton(); 
 


                    }

                }
                else
                {
                    MessageBox.Show("Register ID is not found!", "Info", MessageBoxButtons.OK);

                }
            }
           

        }

        //This method function is to count the raw of table BookID
        int count = 0;
        public void checkBorrowed()
        {
            try
            {
                SqlConnection conn = new SqlConnection(config);
                conn.Open();
                SqlCommand com = new SqlCommand("Select count(BookID) from BooksBorrowed where BorrowedID = '" + BRID + "'", conn);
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
        public void savebororowinfo()
        {
            try
            {
                SqlConnection conn = new SqlConnection(config);
                conn.Open();
                string query = "Insert into BorrowInfo(RegisterID,LibrarianID) Values ('" + textBoxRegisterID.Text + "','" + librarianID + "')";
                SqlCommand com = new SqlCommand(query, conn);
                com.ExecuteNonQuery();
              
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        public void choicesRadioutton() {
            checkBorrowed();
            if (radioButton1.Checked)
            {
                if (count + 1 > 5)
                {
                    MessageBox.Show("Your are exceed to the book limit!!");
                }
                else
                {
                    getbook1();
                }


            }
            else if (radioButton2.Checked)
            {
                if (count + 2 > 5)
                {
                    MessageBox.Show("Your are exceed to the book limit!!");
                }
                else
                {
                    getbook2();
                }

            }
            else if (radioButton3.Checked)
            {
                if (count + 3 > 5)
                {
                    MessageBox.Show("Your are exceed to the book limit!!");
                }
                else
                {
                    getbook3();
                }
            }
            else if (radioButton4.Checked)
            {
                if (count + 4 > 5)
                {
                    MessageBox.Show("Your are exceed to the book limit!!");
                }
                else
                {
                    getbook4();
                }
            }
            else if (radioButton5.Checked)
            {
                if (count + 5 > 5)
                {
                    MessageBox.Show("Your are exceed to the book limit!!");
                }
                else
                {
                    getbook5();
                }
            }
        }

        int bookID1 = 0;
        int bookID2 = 0;
        int bookID3 = 0;
        int bookID4 = 0;
        int bookID5 = 0;
        public void getbook1()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(config))
                {
                    conn.Open();
                    string query = "SELECT CurrentQuantity FROM Books WHERE BookID = @BookID1";
                    using (SqlCommand com = new SqlCommand(query, conn))
                    {
                        com.Parameters.AddWithValue("@BookID1", textBoxbookid1.Text);
                        using (SqlDataReader reader = com.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                bookID1 = Convert.ToInt32(reader.GetValue(0));
                            }
                        }
                    }
                }
                borrow1();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        public void getbook2()
        {
            using (SqlConnection connection = new SqlConnection(config))
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();
                string sqlCommand1 = "Select CurrentQuantity from Books where BookID = @BID1";
                string sqlCommand2 = "Select CurrentQuantity from Books  WHERE BookID = @BID2";

                try
                {
                    using (SqlCommand command1 = new SqlCommand(sqlCommand1, connection, transaction))
                    {
                        command1.Parameters.AddWithValue("@BID1", textBoxbookid1.Text);
                        using (SqlDataReader reader = command1.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                bookID1 = Convert.ToInt32(reader.GetValue(0));
                            }
                        }

                    }
                    using (SqlCommand command2 = new SqlCommand(sqlCommand2, connection, transaction))
                    {
                        command2.Parameters.AddWithValue("@BID2", textBoxbookid2.Text);
                        using (SqlDataReader reader = command2.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                bookID2 = Convert.ToInt32(reader.GetValue(0));
                            }
                        }
                    }
                    transaction.Commit();

                }
                catch (Exception ex)
                {

                    transaction.Rollback();
                    MessageBox.Show(ex.Message);
                }

                borrow2();
            }

        }
        public void getbook3()
        {
            using (SqlConnection connection = new SqlConnection(config))
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();
                string sqlCommand1 = "Select CurrentQuantity from Books where BookID = @BID1";
                string sqlCommand2 = "Select CurrentQuantity from Books  WHERE BookID = @BID2";
                string sqlCommand3 = "Select CurrentQuantity from Books  WHERE BookID = @BID3";
                try
                {
                    using (SqlCommand command1 = new SqlCommand(sqlCommand1, connection, transaction))
                    {
                        command1.Parameters.AddWithValue("@BID1", textBoxbookid1.Text);
                        using (SqlDataReader reader = command1.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                bookID1 = Convert.ToInt32(reader.GetValue(0));
                            }
                        }

                    }
                    using (SqlCommand command2 = new SqlCommand(sqlCommand2, connection, transaction))
                    {
                        command2.Parameters.AddWithValue("@BID2", textBoxbookid2.Text);
                        using (SqlDataReader reader = command2.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                bookID2 = Convert.ToInt32(reader.GetValue(0));
                            }
                        }
                    }
                    using (SqlCommand command3 = new SqlCommand(sqlCommand3, connection, transaction))
                    {
                        command3.Parameters.AddWithValue("@BID3", textBoxbookid3.Text);
                        using (SqlDataReader reader = command3.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                bookID3 = Convert.ToInt32(reader.GetValue(0));
                            }
                        }
                    }
                    transaction.Commit();

                }
                catch (Exception ex)
                {

                    transaction.Rollback();
                    MessageBox.Show(ex.Message);
                }

                borrow3();
            }
        }
        public void getbook4()
        {
            using (SqlConnection connection = new SqlConnection(config))
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();
                string sqlCommand1 = "Select CurrentQuantity from Books where BookID = @BID1";
                string sqlCommand2 = "Select CurrentQuantity from Books  WHERE BookID = @BID2";
                string sqlCommand3 = "Select CurrentQuantity from Books  WHERE BookID = @BID3";
                string sqlCommand4 = "Select CurrentQuantity from Books  WHERE BookID = @BID4";
                try
                {
                    using (SqlCommand command1 = new SqlCommand(sqlCommand1, connection, transaction))
                    {
                        command1.Parameters.AddWithValue("@BID1", textBoxbookid1.Text);
                        using (SqlDataReader reader = command1.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                bookID1 = Convert.ToInt32(reader.GetValue(0));
                            }
                        }

                    }
                    using (SqlCommand command2 = new SqlCommand(sqlCommand2, connection, transaction))
                    {
                        command2.Parameters.AddWithValue("@BID2", textBoxbookid2.Text);
                        using (SqlDataReader reader = command2.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                bookID2 = Convert.ToInt32(reader.GetValue(0));
                            }
                        }
                    }
                    using (SqlCommand command3 = new SqlCommand(sqlCommand3, connection, transaction))
                    {
                        command3.Parameters.AddWithValue("@BID3", textBoxbookid3.Text);
                        using (SqlDataReader reader = command3.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                bookID3 = Convert.ToInt32(reader.GetValue(0));
                            }
                        }
                    }
                    using (SqlCommand command4 = new SqlCommand(sqlCommand4, connection, transaction))
                    {
                        command4.Parameters.AddWithValue("@BID4", textBoxbookid4.Text);
                        using (SqlDataReader reader = command4.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                bookID4 = Convert.ToInt32(reader.GetValue(0));
                            }
                        }
                    }
                    transaction.Commit();

                }
                catch (Exception ex)
                {

                    transaction.Rollback();
                    MessageBox.Show(ex.Message);
                }

                borrow4();
            }
        }
        public void getbook5()
        {
            using (SqlConnection connection = new SqlConnection(config))
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();
                string sqlCommand1 = "Select CurrentQuantity from Books where BookID = @BID1";
                string sqlCommand2 = "Select CurrentQuantity from Books  WHERE BookID = @BID2";
                string sqlCommand3 = "Select CurrentQuantity from Books  WHERE BookID = @BID3";
                string sqlCommand4 = "Select CurrentQuantity from Books  WHERE BookID = @BID4";
                string sqlCommand5 = "Select CurrentQuantity from Books  WHERE BookID = @BID5";
                try
                {
                    using (SqlCommand command1 = new SqlCommand(sqlCommand1, connection, transaction))
                    {
                        command1.Parameters.AddWithValue("@BID1", textBoxbookid1.Text);
                        using (SqlDataReader reader = command1.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                bookID1 = Convert.ToInt32(reader.GetValue(0));
                            }
                        }

                    }
                    using (SqlCommand command2 = new SqlCommand(sqlCommand2, connection, transaction))
                    {
                        command2.Parameters.AddWithValue("@BID2", textBoxbookid2.Text);
                        using (SqlDataReader reader = command2.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                bookID2 = Convert.ToInt32(reader.GetValue(0));
                            }
                        }
                    }
                    using (SqlCommand command3 = new SqlCommand(sqlCommand3, connection, transaction))
                    {
                        command3.Parameters.AddWithValue("@BID3", textBoxbookid3.Text);
                        using (SqlDataReader reader = command3.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                bookID3 = Convert.ToInt32(reader.GetValue(0));
                            }
                        }
                    }
                    using (SqlCommand command4 = new SqlCommand(sqlCommand4, connection, transaction))
                    {
                        command4.Parameters.AddWithValue("@BID4", textBoxbookid4.Text);
                        using (SqlDataReader reader = command4.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                bookID4 = Convert.ToInt32(reader.GetValue(0));
                            }
                        }
                    }
                    using (SqlCommand command5 = new SqlCommand(sqlCommand5, connection, transaction))
                    {
                        command5.Parameters.AddWithValue("@BID5", textBoxbookid5.Text);
                        using (SqlDataReader reader = command5.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                bookID5 = Convert.ToInt32(reader.GetValue(0));
                            }
                        }
                    }
                    transaction.Commit();

                }
                catch (Exception ex)
                {

                    transaction.Rollback();
                    MessageBox.Show(ex.Message);
                }

                borrow5();
            }
        }
        public void borrow1()
        {
           
            if (bookID1 == 0)
            {
                MessageBox.Show("You can' borrow the 0 quantity books!!");
            }
            else
            {
                try
                {
                    SqlConnection conn = new SqlConnection(config);
                    string query = "INSERT INTO BooksBorrowed (BorrowedID, BookID) VALUES (@BorrowedID, @BookID1)";
                    using (SqlCommand com = new SqlCommand(query, conn))
                    {
                        com.Parameters.AddWithValue("@BorrowedID", BRID);
                        com.Parameters.AddWithValue("@BookID1", textBoxbookid1.Text);

                        conn.Open();
                        com.ExecuteNonQuery();
                        conn.Close();


                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                updatebook1();
                dateborrowed();
               
            }
            
        }
        public void borrow2()
        {
            if (textBoxbookid1.Text==textBoxbookid2.Text || textBoxbookid1.Text ==""||textBoxbookid2.Text=="" )
            {
                MessageBox.Show("Invalid");
            }
            else
            {
                if (bookID1 == 0 || bookID2 == 0)
                {
                    MessageBox.Show("Yuo can' borrow the 0 quantity books!!");
                }
                else
                {
                    try
                    {
                        SqlConnection conn = new SqlConnection(config);
                        string query = "INSERT INTO BooksBorrowed (BorrowedID, BookID) VALUES (@BorrowedID, @BookID1), (@BorrowedID, @BookID2)";
                        using (SqlCommand com = new SqlCommand(query, conn))
                        {
                            com.Parameters.AddWithValue("@BorrowedID", BRID);
                            com.Parameters.AddWithValue("@BookID1", textBoxbookid1.Text);
                            com.Parameters.AddWithValue("@BookID2", textBoxbookid2.Text);

                            conn.Open();
                            com.ExecuteNonQuery();
                            conn.Close();


                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                    updatebook2();
                    dateborrowed();
                   
                }
            }
        }
        public void borrow3()
        {
            if (textBoxbookid1.Text == textBoxbookid2.Text || textBoxbookid3.Text == textBoxbookid2.Text || textBoxbookid1.Text == textBoxbookid3.Text || textBoxbookid1.Text == "" || textBoxbookid2.Text == "" || textBoxbookid3.Text == "")
            {
                MessageBox.Show("Invalid");
            }
            else
            {
                if (bookID1 == 0 || bookID2 == 0 || bookID3 == 0)
                {
                    MessageBox.Show("Yuo can' borrow the 0 quantity books!!");
                }
                else
                {
                    try
                    {
                        SqlConnection conn = new SqlConnection(config);
                        string query = "INSERT INTO BooksBorrowed (BorrowedID, BookID) VALUES (@BorrowedID, @BookID1), (@BorrowedID, @BookID2),(@BorrowedID, @BookID3)";
                        using (SqlCommand com = new SqlCommand(query, conn))
                        {
                            com.Parameters.AddWithValue("@BorrowedID", BRID);
                            com.Parameters.AddWithValue("@BookID1", textBoxbookid1.Text);
                            com.Parameters.AddWithValue("@BookID2", textBoxbookid2.Text);
                            com.Parameters.AddWithValue("@BookID3", textBoxbookid3.Text);

                            conn.Open();
                            com.ExecuteNonQuery();
                            conn.Close();


                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                    updatebook3();
                    dateborrowed();
                  
                }
            }
        }
        public void borrow4()
        {
            if (textBoxbookid1.Text == textBoxbookid2.Text || textBoxbookid3.Text == textBoxbookid1.Text || textBoxbookid2.Text == textBoxbookid3.Text||textBoxbookid4.Text == textBoxbookid1.Text || textBoxbookid2.Text== textBoxbookid4.Text)

            {
                MessageBox.Show("Invalid");
            }
            else if (bookID1 == 0 || bookID2 == 0 || bookID3 == 0 || bookID4 == 0)
            {
                MessageBox.Show("Yuo can' borrow the 0 quantity books!!");
            }
            else
            {
                try
                {
                    SqlConnection conn = new SqlConnection(config);
                    string query = "INSERT INTO BooksBorrowed (BorrowedID, BookID) VALUES (@BorrowedID, @BookID1), (@BorrowedID, @BookID2),(@BorrowedID, @BookID3),(@BorrowedID, @BookID4)";
                    using (SqlCommand com = new SqlCommand(query, conn))
                    {
                        com.Parameters.AddWithValue("@BorrowedID", BRID);
                        com.Parameters.AddWithValue("@BookID1", textBoxbookid1.Text);
                        com.Parameters.AddWithValue("@BookID2", textBoxbookid2.Text);
                        com.Parameters.AddWithValue("@BookID3", textBoxbookid3.Text);
                        com.Parameters.AddWithValue("@BookID4", textBoxbookid4.Text);
                      
                        conn.Open();
                        com.ExecuteNonQuery();
                        conn.Close();
               
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                updatebook4();
                dateborrowed();
               
            }
        }
        public void borrow5()
        {
            if (bookID1 == 0 || bookID2 == 0 || bookID3 == 0 || bookID4 == 0 || bookID5 == 0)
            {
                MessageBox.Show("Yuo can' borrow the 0 quantity books!!");
            }
            else
            {
                try
                {
                    SqlConnection conn = new SqlConnection(config);
                    string query = "INSERT INTO BooksBorrowed (BorrowedID, BookID) VALUES (@BorrowedID, @BookID1), (@BorrowedID, @BookID2),(@BorrowedID, @BookID3),(@BorrowedID, @BookID4),(@BorrowedID, @BookID5)";
                    using (SqlCommand com = new SqlCommand(query, conn))
                    {
                        com.Parameters.AddWithValue("@BorrowedID", BRID);
                        com.Parameters.AddWithValue("@BookID1", textBoxbookid1.Text);
                        com.Parameters.AddWithValue("@BookID2", textBoxbookid2.Text);
                        com.Parameters.AddWithValue("@BookID3", textBoxbookid3.Text);
                        com.Parameters.AddWithValue("@BookID4", textBoxbookid4.Text);
                        com.Parameters.AddWithValue("@BookID5", textBoxbookid5.Text);
                  
                        conn.Open();
                        com.ExecuteNonQuery();
                        conn.Close();

                       
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                updatebook5();
                dateborrowed();
                
            }
        }
        public void updatebook1()
        {
            int result = bookID1 - 1;
            using (SqlConnection connection = new SqlConnection(config))
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();
                string sqlCommand2 = "UPDATE Books SET CurrentQuantity = @QTY WHERE BookID = @BID";

                try
                {
                    using (SqlCommand command2 = new SqlCommand(sqlCommand2, connection, transaction))
                    {
                        command2.Parameters.AddWithValue("@QTY", result);
                        command2.Parameters.AddWithValue("@BID", textBoxbookid1.Text);
                        command2.ExecuteNonQuery();
                    }
                    transaction.Commit();
                    MessageBox.Show("Successfully borrow!!");
                    textBoxRegisterID.Text = string.Empty;


                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
         
            cleartextbox();
        }
        public void updatebook2()
        {
      
            int result1 = bookID1 - 1;
            int result2 = bookID2 - 1;
            using (SqlConnection connection = new SqlConnection(config))
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();
                string sqlCommand1 = "UPDATE Books SET CurrentQuantity = @QTY1 WHERE BookID = @BID1";
                string sqlCommand2 = "UPDATE Books SET CurrentQuantity = @QTY2 WHERE BookID = @BID2";

                try
                {
                    using (SqlCommand command1 = new SqlCommand(sqlCommand1, connection, transaction))
                    {
                        command1.Parameters.AddWithValue("@QTY1", result1);
                        command1.Parameters.AddWithValue("@BID1", textBoxbookid1.Text);
                        command1.ExecuteNonQuery();
                    }
                    using (SqlCommand command2 = new SqlCommand(sqlCommand2, connection, transaction))
                    {
                        command2.Parameters.AddWithValue("@QTY2", result2);
                        command2.Parameters.AddWithValue("@BID2", textBoxbookid2.Text);
                        command2.ExecuteNonQuery();
                    }
                    transaction.Commit();
                    MessageBox.Show("Successfully borrow!!");
                    textBoxRegisterID.Text = string.Empty;

                }
                catch (Exception ex)
                {

                    transaction.Rollback();
                    MessageBox.Show(ex.Message);
                }
            }
           
           
            cleartextbox();
        }
        public void updatebook3()
        {
    
            int result1 = bookID1 - 1;
            int result2 = bookID2 - 1;
            int result3 = bookID3 - 1;
            using (SqlConnection connection = new SqlConnection(config))
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();
                string sqlCommand1 = "UPDATE Books SET CurrentQuantity = @QTY1 WHERE BookID = @BID1";
                string sqlCommand2 = "UPDATE Books SET CurrentQuantity = @QTY2 WHERE BookID = @BID2";
                string sqlCommand3 = "UPDATE Books SET CurrentQuantity = @QTY3 WHERE BookID = @BID3";

                try
                {
                    using (SqlCommand command1 = new SqlCommand(sqlCommand1, connection, transaction))
                    {
                        command1.Parameters.AddWithValue("@QTY1", result1);
                        command1.Parameters.AddWithValue("@BID1", textBoxbookid1.Text);
                        command1.ExecuteNonQuery();
                    }
                    using (SqlCommand command2 = new SqlCommand(sqlCommand2, connection, transaction))
                    {
                        command2.Parameters.AddWithValue("@QTY2", result2);
                        command2.Parameters.AddWithValue("@BID2", textBoxbookid2.Text);
                        command2.ExecuteNonQuery();
                    }
                    using (SqlCommand command3 = new SqlCommand(sqlCommand3, connection, transaction))
                    {
                        command3.Parameters.AddWithValue("@QTY3", result3);
                        command3.Parameters.AddWithValue("@BID3", textBoxbookid3.Text);
                        command3.ExecuteNonQuery();
                    }
                    transaction.Commit();
                    MessageBox.Show("Successfully borrow!!");
                    textBoxRegisterID.Text = string.Empty;

                }
                catch (Exception ex)
                {

                    transaction.Rollback();
                    MessageBox.Show(ex.Message);
                }
            }
          
            cleartextbox();
        }
        public void updatebook4()
        {
            int result1 = bookID1 - 1;
            int result2 = bookID2 - 1;
            int result3 = bookID3 - 1;
            int result4 = bookID4 - 1;
            using (SqlConnection connection = new SqlConnection(config))
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();
                string sqlCommand1 = "UPDATE Books SET CurrentQuantity = @QTY1 WHERE BookID = @BID1";
                string sqlCommand2 = "UPDATE Books SET CurrentQuantity = @QTY2 WHERE BookID = @BID2";
                string sqlCommand3 = "UPDATE Books SET CurrentQuantity = @QTY3 WHERE BookID = @BID3";
                string sqlCommand4 = "UPDATE Books SET CurrentQuantity = @QTY4 WHERE BookID = @BID4";

                try
                {
                    using (SqlCommand command1 = new SqlCommand(sqlCommand1, connection, transaction))
                    {
                        command1.Parameters.AddWithValue("@QTY1", result1);
                        command1.Parameters.AddWithValue("@BID1", textBoxbookid1.Text);
                        command1.ExecuteNonQuery();
                    }
                    using (SqlCommand command2 = new SqlCommand(sqlCommand2, connection, transaction))
                    {
                        command2.Parameters.AddWithValue("@QTY2", result2);
                        command2.Parameters.AddWithValue("@BID2", textBoxbookid2.Text);
                        command2.ExecuteNonQuery();
                    }
                    using (SqlCommand command3 = new SqlCommand(sqlCommand3, connection, transaction))
                    {
                        command3.Parameters.AddWithValue("@QTY3", result3);
                        command3.Parameters.AddWithValue("@BID3", textBoxbookid3.Text);
                        command3.ExecuteNonQuery();
                    }
                    using (SqlCommand command4 = new SqlCommand(sqlCommand4, connection, transaction))
                    {
                        command4.Parameters.AddWithValue("@QTY4", result4);
                        command4.Parameters.AddWithValue("@BID4", textBoxbookid4.Text);
                        command4.ExecuteNonQuery();
                    }
                    transaction.Commit();
                    MessageBox.Show("Successfully borrow!!");
                    textBoxRegisterID.Text = string.Empty;

                }
                catch (Exception ex)
                {

                    transaction.Rollback();
                    MessageBox.Show(ex.Message);
                }
            }
            cleartextbox();
        }
        public void updatebook5()
        {
            int result1 = bookID1 - 1;
            int result2 = bookID2 - 1;
            int result3 = bookID3 - 1;
            int result4 = bookID4 - 1;
            int result5 = bookID5 - 1;
            using (SqlConnection connection = new SqlConnection(config))
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();
                string sqlCommand1 = "UPDATE Books SET CurrentQuantity = @QTY1 WHERE BookID = @BID1";
                string sqlCommand2 = "UPDATE Books SET CurrentQuantity = @QTY2 WHERE BookID = @BID2";
                string sqlCommand3 = "UPDATE Books SET CurrentQuantity = @QTY3 WHERE BookID = @BID3";
                string sqlCommand4 = "UPDATE Books SET CurrentQuantity = @QTY4 WHERE BookID = @BID4";
                string sqlCommand5 = "UPDATE Books SET CurrentQuantity = @QTY5 WHERE BookID = @BID5";

                try
                {
                    using (SqlCommand command1 = new SqlCommand(sqlCommand1, connection, transaction))
                    {
                        command1.Parameters.AddWithValue("@QTY1", result1);
                        command1.Parameters.AddWithValue("@BID1", textBoxbookid1.Text);
                        command1.ExecuteNonQuery();
                    }
                    using (SqlCommand command2 = new SqlCommand(sqlCommand2, connection, transaction))
                    {
                        command2.Parameters.AddWithValue("@QTY2", result2);
                        command2.Parameters.AddWithValue("@BID2", textBoxbookid2.Text);
                        command2.ExecuteNonQuery();
                    }
                    using (SqlCommand command3 = new SqlCommand(sqlCommand3, connection, transaction))
                    {
                        command3.Parameters.AddWithValue("@QTY3", result3);
                        command3.Parameters.AddWithValue("@BID3", textBoxbookid3.Text);
                        command3.ExecuteNonQuery();
                    }
                    using (SqlCommand command4 = new SqlCommand(sqlCommand4, connection, transaction))
                    {
                        command4.Parameters.AddWithValue("@QTY4", result4);
                        command4.Parameters.AddWithValue("@BID4", textBoxbookid4.Text);
                        command4.ExecuteNonQuery();
                    }
                    using (SqlCommand command5 = new SqlCommand(sqlCommand5, connection, transaction))
                    {
                        command5.Parameters.AddWithValue("@QTY5", result5);
                        command5.Parameters.AddWithValue("@BID5", textBoxbookid5.Text);
                        command5.ExecuteNonQuery();
                    }
                    transaction.Commit();
                    MessageBox.Show("Successfully borrow!!");
                    textBoxRegisterID.Text = string.Empty;

                }
                catch (Exception ex)
                {

                    transaction.Rollback();
                    MessageBox.Show(ex.Message);
                }
            }
            cleartextbox();
        }
        public void dateborrowed() {
            try
            {
                SqlConnection conn = new SqlConnection(config);
                string query = "INSERT INTO DateBorrowed (BorrowedID, DateBorrowed) VALUES (@BorrowedID,@date)";
                using (SqlCommand com = new SqlCommand(query, conn))
                {
                    com.Parameters.AddWithValue("@BorrowedID", BRID);
                    com.Parameters.AddWithValue("@date", DateTime.Now);

                    conn.Open();
                    com.ExecuteNonQuery();
                    conn.Close();


                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
        public void cleartextbox() {
            textBoxbookid1.Text = " ";
            textBoxbookid2.Text = " ";
            textBoxbookid3.Text = " ";
            textBoxbookid4.Text = " ";
            textBoxbookid5.Text = " ";
        }

        private void textBoxRegisterID_Enter(object sender, EventArgs e)
        {
            if (textBoxRegisterID.Text == "Enter ID")
            {
                textBoxRegisterID.Text = "";

                textBoxRegisterID.ForeColor = Color.Black;
            }
     
            label3warning.Visible = false;
        }

        private void textBoxRegisterID_Leave(object sender, EventArgs e)
        {
            if (textBoxRegisterID.Text == "")
            {
                textBoxRegisterID.Text = "Enter ID";

                textBoxRegisterID.ForeColor = Color.Silver;
            }
        }
    }
}
