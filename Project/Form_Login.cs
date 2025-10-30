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
using Microsoft.Win32;
using Project.SQL_CONNECTION;

namespace Project
{
    public partial class Form_Login : Form
    {
      
        public Form_Login()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
        public static int LID;
        public static string FName, Lname, Gender;
        public static long ContactNO;
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                SQLConnectionSingle connectionSQL = new SQLConnectionSingle();
                connectionSQL.Connection();

                SqlConnection sqlConn = connectionSQL.GetConnection();
                string query = "Select * from Librarian where LibrarianID = @librarianID";
                using (SqlCommand cmd = new SqlCommand(query, sqlConn))
                {
                    cmd.Parameters.AddWithValue("@librarianID", textBox2Password.Text);
                    cmd.ExecuteNonQuery();

                    using (SqlDataReader reader = cmd.ExecuteReader()) {
                        while (reader.Read())
                        {
                            LID = Convert.ToInt32(reader.GetValue(0));
                            FName = reader.GetValue(1).ToString();
                            Lname = reader.GetValue(2).ToString();
                            Gender = reader.GetValue(3).ToString();
                            ContactNO = (long)reader.GetValue(4);
                        }
                        reader.Close();
                    }
                }
               
                connectionSQL.CLOSE();



            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            if (textBox1Username.Text == string.Empty || textBox2Password.Text == string.Empty) {
                label2Uname.Visible = true;
                label3Pass.Visible = true;
            } else if (textBox1Username.Text == string.Empty) {
                label2Uname.Visible = true;
            } else if (textBox2Password.Text == string.Empty) {
                label3Pass.Visible = true;
            } else
            {
                if (textBox1Username.Text.Equals(FName) && textBox2Password.Text.Equals(LID.ToString()))
                {
                    timerLogin.Start();
                    panelLoading.Visible = true;
                   
                }
                else
                {
                    label2Uname.Visible = true;
                    label3Pass.Visible = true;
                }
            }
        }

        private void timerLogin_Tick(object sender, EventArgs e)
        {
            panel1load.Width += 3;
            if (panel1load.Width >= 448) {
                timerLogin.Stop();
                MainBoard form = new MainBoard();
                form.Show();
                this.Hide();

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
          
                textBox2Password.UseSystemPasswordChar = false;
                
            
                
            
        }

        private void textBox2Password_TextChanged(object sender, EventArgs e)
        {
            if (textBox2Password.TextLength >= 1)
            {
                button2.Visible = true;
            }
            else {
                button2.Visible = false;
            }
        }

        private void textBox1Username_Enter(object sender, EventArgs e)
        {
            label2Uname.Visible = false;
           
        }
        private void textBox2Password_Enter(object sender, EventArgs e)
        {
            label3Pass.Visible = false;
            textBox2Password.UseSystemPasswordChar = true ;


        }

    }
}
