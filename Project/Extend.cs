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
    public partial class Extend : Form
    {
        string config = @"Data Source = .\SQLEXPRESS; Initial Catalog = project; User ID = project; Password= 123; Integrated Security = true;";
        private Members mainForm;
        public Extend(Members members)
        {
            InitializeComponent();
            mainForm = members;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBoxID.Text == "" && textBox2.Text == "") {

                label1Daterequired.Visible = true;
                label10Required.Visible = true;
            } else if (textBoxID.Text == "") {
                label10Required.Visible = true;
            } else if (textBox2.Text == "") {
                label1Daterequired.Visible = true;
            }
            else {
                int id = 0;
                int RID = 0;
                try
                {
                    SqlConnection conn = new SqlConnection(config);
                    conn.Open();
                    SqlCommand com = new SqlCommand("Select RegisterID from Registration where RegisterID = '" + textBoxID.Text + "'", conn);
                    SqlDataReader reader = com.ExecuteReader();
                    while (reader.Read())
                    {
                        id = Convert.ToInt32(reader.GetValue(0));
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
                    SqlCommand com = new SqlCommand("Select RDID from RegisterDetails where RegisterID = '" + textBoxID.Text + "'", conn);
                    SqlDataReader reader = com.ExecuteReader();
                    while (reader.Read())
                    {
                        RID = Convert.ToInt32(reader.GetValue(0));
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                if (RID == 0)
                {
                    if (textBoxID.Text.Equals(id.ToString()))
                    {

                        try
                        {
                            SqlConnection conn = new SqlConnection(config);
                            conn.Open();
                            SqlCommand com = new SqlCommand("Insert Into RegisterDetails Values ('" + id + "','" + textBox2.Text + "')", conn);
                            com.ExecuteNonQuery();
                            MessageBox.Show("Extend save");
                            this.Hide();

                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }

                    }
                    else
                    {
                        MessageBox.Show("This person is not Register");
                    }
                }
                else {
                    try
                    {
                        SqlConnection conn = new SqlConnection(config);
                        conn.Open();
                        SqlCommand com = new SqlCommand("Update  RegisterDetails set EndDate  = @EndDate", conn);
                        com.Parameters.AddWithValue("@EndDate", textBox2.Text);
                        MessageBox.Show("Extend save");
                        com.ExecuteNonQuery();
                        
                        this.Hide();

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            textBox2.Text = dateTimePicker1.Text;
        }

        private void textBoxID_Enter(object sender, EventArgs e)
        {
            label10Required.Visible = false;
        }

        private void dateTimePicker1_Enter(object sender, EventArgs e)
        {
            label1Daterequired.Visible = false;
        }

        private void label13_Click(object sender, EventArgs e)
        {

        }
    }
}
