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
    public partial class Penalty : Form
    {
        private Members mainForm;
        public Penalty(Members members)
        {
            InitializeComponent();
            mainForm = members;
        }
        string config = @"Data Source = .\SQLEXPRESS; Initial Catalog = project; User ID = project; Password= 123; Integrated Security = true;";

        int RID = 0;
        private void button14_Click(object sender, EventArgs e)
        {
            
            if (textBoxRID.Text == "Enter ID")
            {
                label3warning.Show();

            }
            else if (textBoxAmount.Text == "Amount")
            {
                label3Amount.Show();
            }
            else
            {
                getRID();
                if (textBoxRID.Text.Equals(RID.ToString()))
                {
                    try
                    {
                        SqlConnection conn = new SqlConnection(config);
                        conn.Open();
                        SqlCommand com = new SqlCommand("Insert into Penalty Values ('" + label2.Text + "','" + textBoxRID.Text + "','" + textBoxAmount.Text + "')", conn);
                        com.ExecuteNonQuery();
                        MessageBox.Show("Penalty save!!", "Message", MessageBoxButtons.OK);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
                else
                {
                    MessageBox.Show("Register ID is not register!!", "Message", MessageBoxButtons.OK);
                }

            }
           
        }
        public void getRID() {
         
            try
            {
                SqlConnection conn = new SqlConnection(config);
                conn.Open();
                SqlCommand com = new SqlCommand("Select RegisterID from Registration where RegisterID = '" + textBoxRID.Text + "'", conn);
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
        }

        private void Penalty_Load(object sender, EventArgs e)
        {
            label2.Text = Form_Login.LID.ToString();
            label3warning.Hide();
            label3Amount.Hide();

        }

        private void textBoxRID_Enter(object sender, EventArgs e)
        {
            if (textBoxRID.Text == "Enter ID")
            {
                textBoxRID.Text = "";

                textBoxRID.ForeColor = Color.Black;
            }
            label3warning.Hide();
        }

        private void textBoxRID_Leave(object sender, EventArgs e)
        {
            if (textBoxRID.Text == "")
            {
                textBoxRID.Text = "Enter ID";

                textBoxRID.ForeColor = Color.Silver;
            }
        }

        private void textBoxAmount_Enter(object sender, EventArgs e)
        {
            if (textBoxAmount.Text == "Amount")
            {
                textBoxAmount.Text = "";

                textBoxAmount.ForeColor = Color.Black;
            }
            label3Amount.Hide();
        }

        private void textBoxAmount_Leave(object sender, EventArgs e)
        {
            if (textBoxAmount.Text == "")
            {
                textBoxAmount.Text = "Amount";

                textBoxAmount.ForeColor = Color.Silver;
            }
        }

        private void textBoxRID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("Input numbers only!!", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void textBoxAmount_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
                MessageBox.Show("Number and decimal point only!!", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
