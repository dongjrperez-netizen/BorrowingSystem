using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Windows.Forms;
using Project.UsersForm;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;


namespace Project
{
    public partial class Profile : Form
    {
        string config = @"Data Source = .\SQLEXPRESS; Initial Catalog = project; User ID = project; Password= 123; Integrated Security = true;";
        decimal amount = 0;
        public Profile()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            Images();
            if (Members.Ammount != string.Empty) {
                panel1Penalt.Visible = true;
                label8Amount.Text = Members.Ammount;
            }
            GetMemberShip();


        } 
        public void Images() {
            try
            {
                SqlConnection conn = new SqlConnection(config);
                conn.Open();

                SqlCommand comm = new SqlCommand("Select Picture From Registration where RegisterID = @RegisterID", conn);
                comm.Parameters.AddWithValue("@RegisterID", Members.data);
                SqlDataReader reader = comm.ExecuteReader();

                while (reader.Read())
                {
                    if (reader[0] != DBNull.Value)
                    {
                        byte[] imageData = (byte[])reader[0];

                        using (MemoryStream ms = new MemoryStream(imageData))
                        {
                            rounded_Picturebox1.BackgroundImage = Image.FromStream(ms);
                        }
                    }
                    else
                    {
                        MessageBox.Show("No image found!!");
                    }
                }
               
                reader.Close();
                conn.Close();
                labelName.Text = Members.Fname + " " + Members.Lname;
                labelGender.Text = Members.gender;
                labelContact.Text = Members.Contact.ToString();
                labelMail.Text = Members.Mail;
                labelAddress.Text = Members.Address;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

            string Amount = Members.Ammount;
            amount = decimal.Parse(Amount, System.Globalization.NumberStyles.Currency, new System.Globalization.CultureInfo("en-PH"));


            if (decimal.TryParse(textBox1Pay.Text, out decimal payment))
            {
                if (payment == amount)
                {

                    try
                    {
                        SqlConnection conn = new SqlConnection(config);
                        conn.Open();

                        SqlCommand comm = new SqlCommand("Delete from Penalty where RegisterID = @RegisterID", conn);
                        comm.Parameters.AddWithValue("@RegisterID", Members.data);
                        comm.ExecuteNonQuery();
                        MessageBox.Show("Payment received!!", "Message", MessageBoxButtons.OK);
                        panel1Penalt.Visible = false;
                        Members.Ammount = string.Empty;
                        conn.Close();

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
                else
                {
                    MessageBox.Show("Please put exact amount!!", "Message", MessageBoxButtons.OK);
                }

            }

        }
        public void GetMemberShip() {
            try
            {
                SqlConnection conn = new SqlConnection(config);
                conn.Open();

                SqlCommand comm = new SqlCommand("Select EndDate From RegisterDetails where RegisterID = @RegisterID", conn);
                comm.Parameters.AddWithValue("@RegisterID", Members.data);
                SqlDataReader reader = comm.ExecuteReader();

                while (reader.Read())
                {
                    DateTime startDate = reader.GetDateTime(0);
                    string formattedStartDate = startDate.ToString("yyyy-MM-dd");
                    label9EndDate.Text = formattedStartDate;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

    }
}
