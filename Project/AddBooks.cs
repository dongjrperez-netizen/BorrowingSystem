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
using Project.LibrarySystem_Component;

namespace Project
{
    public partial class AddBooks : Form
    {
      
        private Dashboard member;
        public AddBooks(Dashboard dashboard)
        {
            InitializeComponent();
            member = dashboard;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (textBoxBookTitle.Text == "" && textBoxAuthor.Text == "" && comboBoxGenre.Text == "" && textBoxQTY.Text == "")
            {
                label3warning.Visible = true;
                label_author.Visible = true;
                label5Genre.Visible = true;
                label6QTY.Visible = true;
                MessageBox.Show("Please input data!!", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (textBoxBookTitle.Text == "") {
                label3warning.Visible = true;
            }
            else if (textBoxAuthor.Text == "") {
                label_author.Visible = true;
            }
            else if (comboBoxGenre.Text == "") {
                label5Genre.Visible = true;
            }else if(textBoxQTY.Text == "") {
                label6QTY.Visible = true;
            }
            else {
                try
                {
                    int QTY = Convert.ToInt32(textBoxQTY.Text);

                    ABSTRACTCLASS newbooks = new AddBook(textBoxBookTitle.Text, textBoxAuthor.Text, comboBoxGenre.Text, QTY);
                    newbooks.EXECUTE();


                   

                    textBoxBookTitle.Text = "";
                    textBoxAuthor.Text = "";
                    comboBoxGenre.Text = "";
                    textBoxQTY.Text = " ";
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
           
        }

        private void textBoxBookTitle_Enter(object sender, EventArgs e)
        {
            label3warning.Visible = false;
            
        }

        private void textBoxAuthor_Enter(object sender, EventArgs e)
        {
            label_author.Visible = false;
        }


        private void textBoxQTY_Enter(object sender, EventArgs e)
        {

            label6QTY.Visible = false;
        }

        private void comboBoxGenre_Enter(object sender, EventArgs e)
        {
            label5Genre.Visible = false;
        }

        private void textBoxQTY_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("Quantity accept number only!!","", MessageBoxButtons.OK, MessageBoxIcon.Warning);     
            }
        }

        private void textBoxBookTitle_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar)&& !char.IsWhiteSpace(e.KeyChar)) {
                e.Handled = true;
                MessageBox.Show("Accept character only!!", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void textBoxAuthor_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("Accept character only!!", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }
    }
}
