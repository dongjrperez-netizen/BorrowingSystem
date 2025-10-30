using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Project.LibrarySystem_Component;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Project
{
    public partial class Addmember : Form
    {
      
     
        private Dashboard mainForm;
        public Addmember(Dashboard members)
        {
            InitializeComponent();
            mainForm = members;
        }
        
        public static bool IsValidEmail(string mail) {
            Regex EmailRedex = new Regex(@"^([\w\.\-]+)@([\w\-]+)((\.(\w{2,3})+)$)", RegexOptions.IgnoreCase);

            return EmailRedex.IsMatch(mail);
        }
        public static bool IsValidPhoneNumder(string P_Number) {
            string numberpattern = @"^9\d{9}$";
            return Regex.IsMatch(P_Number, numberpattern);
        }
        string gender;
        private void button12_Click(object sender, EventArgs e)
        {
            if (Fname.Text == "" && Lname.Text == "" && Mail.Text == "" && Contactno.Text == "" && Address.Text == "")
            {
                MessageBox.Show("Must full fill this form!!", " ", MessageBoxButtons.OK);
            }
            else if (Fname.Text == "")
            {
                label1required.Visible = true;
            }
            else if (Lname.Text == "")
            {
                label2Required.Visible = true;
            }
            else if (!radioButton1.Checked && !radioButton2.Checked)
            {
                label11Required.Visible = true;
            }
            else if (Mail.Text == "")
            {
                label1req.Visible = true;
            }
            else if (Contactno.Text == "")
            {
                label9Required.Visible = true;
            }
            else if (Address.Text == "")
            {
                label10Required.Visible = true;
            }
            else
            {
                bool valid = IsValidEmail(Mail.Text);
                bool isvalidNo = IsValidPhoneNumder(Contactno.Text);
                if (valid == true)
                {
                    if (Contactno.Text.Length != 10)
                    {
                        MessageBox.Show("Inadequate Phone Numbers!!", " ", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                    }
                    else
                    {
                        if (isvalidNo == true)
                        {
                            if (rounded_Picturebox1.BackgroundImage == null) {
                                MessageBox.Show("Please select photo!!");
                            } else
                            {
                                try
                                {
                                    long Contact = Convert.ToInt64(Contactno.Text);
                                    AddMember Addmember = new AddMember(Fname.Text, Lname.Text, gender, Contact, Mail.Text, Address.Text,
                                                                        txtstartDate.Text,rounded_Picturebox1, txtExpiredDate.Text, comboBox1.Text);
                                    Addmember.executeQuery();
                                    Fname.Text = string.Empty;
                                    Lname.Text = string.Empty;
                                    Contactno.Text = string.Empty;
                                    Mail.Text = string.Empty;
                                    Address.Text = string.Empty;
                                    txtstartDate.Text = string.Empty;
                                    txtExpiredDate.Text = string.Empty;



                                }
                                catch (Exception ex)
                                {
                                    MessageBox.Show(ex.Message);

                                }
                               
                            }


                        }
                        else
                        {
                            MessageBox.Show("The Phone number must start with 9!!", " ", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        }

                    }


                }
                else
                {
                    MessageBox.Show("Invalid Email");
                }
            }   
        }
      


        //This button function to open the file choose picture
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
              
                openFileDialog1.Filter = "PNG files (*.png)|*.png|JPG files (*.jpg)|*.jpg|GIF files (*.gif)|*.gif";
                openFileDialog1.ShowDialog();

                if (!string.IsNullOrEmpty(openFileDialog1.FileName))
                {
                    rounded_Picturebox1.BackgroundImage = Image.FromFile(openFileDialog1.FileName);
                }
            }
            catch { } 

        }
        private void radioButton1_CheckedChanged_1(object sender, EventArgs e)
        {
            gender = "F";
        }
        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            gender = "M";
        }

        private void Lname_TextChanged(object sender, EventArgs e)
        {

        }

        private void Fname_Enter(object sender, EventArgs e)
        {
            label1required.Visible = false;
        }

        private void Lname_Enter(object sender, EventArgs e)
        {
            label2Required.Visible = false;
        }

        private void Contact_Enter(object sender, EventArgs e)
        {
            label9Required.Visible = false;
        }

        private void Address_Enter(object sender, EventArgs e)
        {
            label10Required.Visible = false;
        }

        private void Mail_Enter(object sender, EventArgs e)
        {
            label1req.Visible = false;
        }

        private void radioButton2_Enter(object sender, EventArgs e)
        {
            label11Required.Visible = false;
        }

        private void radioButton1_Enter(object sender, EventArgs e)
        {
            label11Required.Visible = false;
        }
        private void Addmember_Load(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            txtstartDate.Text = dateTimePicker1.Text;
        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {
            txtExpiredDate.Text = dateTimePicker2.Text; 
        }
    }
}
