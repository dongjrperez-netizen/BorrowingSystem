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
    public partial class Update_Member : Form
    {
        string config = @"Data Source = .\SQLEXPRESS; Initial Catalog = project; User ID = project; Password= 123; Integrated Security = true;";

        private Members Loaddata;
        public Update_Member(Members members)

        {
            InitializeComponent();
            Loaddata = members;
        }

        private void Update_Member_Load(object sender, EventArgs e)
        {
            textBox1Name.Text = Members.Fname;
            textBox2Lname.Text = Members.Lname;
            textBoxGender.Text = Members.gender;
            textBox4Contact.Text = Members.Contact.ToString();
            textBox5Mail.Text = Members.Mail;
            textBox6Address.Text = Members.Address;
            comboBoxStatus.Text = Members.Status;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection conn = new SqlConnection(config);
                conn.Open();
                SqlCommand com = new SqlCommand("UPDATE Registration SET Firstname = @Firstname, Lastname =@Lastname, Gender =@Gender , ContactNo =@ContactNo ,Mail =@Mail , Address = @Address where RegisterID = '" + Members.ID + "'", conn);
                com.Parameters.AddWithValue("@Firstname", textBox1Name.Text);
                com.Parameters.AddWithValue("@Lastname", textBox2Lname.Text);
                com.Parameters.AddWithValue("@Gender", textBoxGender.Text);
                com.Parameters.AddWithValue("@ContactNo", textBox4Contact.Text);
                com.Parameters.AddWithValue("@Mail", textBox5Mail.Text);
                com.Parameters.AddWithValue("@Address", textBox6Address.Text);

                com.ExecuteNonQuery();
        
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            try
            {
                SqlConnection conn = new SqlConnection(config);
                conn.Open();
                SqlCommand com = new SqlCommand("UPDATE RegisterStatus SET R_Status = @R_Status where RegisterID = '" + Members.ID + "'", conn);
                com.Parameters.AddWithValue("@R_Status", comboBoxStatus.Text);
       

                com.ExecuteNonQuery();
                MessageBox.Show("Update save!!", "Message", MessageBoxButtons.OK);

                Loaddata.LoadData();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
    }
}
