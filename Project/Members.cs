using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Contracts;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Project.LibrarySystem_Component;


namespace Project
{
    public partial class Members : Form
    {
        string config = @"Data Source = .\SQLEXPRESS; Initial Catalog = project; User ID = project; Password= 123; Integrated Security = true;";

        public Members()
        {
            InitializeComponent();
        }

        private void Members_Load(object sender, EventArgs e)
        {
            LoadData();

        }

        public  void  LoadData()
        {
            dataGridViewMember.Rows.Clear();
            try
            {
                MemberLoad memberLoad = new MemberLoad();
                memberLoad.executeQuery();

                foreach (MemberCrud member in MemberLoad.GetList()) {
                    dataGridViewMember.Rows.Add(member.MemberID, member.Name, member.startdate, member.status);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        //Button search
        private void button5_Click(object sender, EventArgs e)
        {
           
            try
            {
                SqlConnection conn = new SqlConnection(config);
                conn.Open();
                SqlCommand com = new SqlCommand("Select RegisterID, Firstname,Lastname, StartDate  from Registration where RegisterID = '"+ textbox1Search .Text+ "'", conn);
                SqlDataReader reader = com.ExecuteReader();

                while (reader.Read())
                {
                    string id = reader.GetValue(0).ToString();
                    if (textbox1Search.Text.Equals(id.ToString()))
                    {
                        dataGridViewMember.Rows.Clear();
                        string concat = reader.GetValue(1) + " " + reader.GetValue(2);
                        DateTime startDate = reader.GetDateTime(3);
                        string formattedStartDate = startDate.ToString("yyyy-MM-dd");

                        dataGridViewMember.Rows.Add(id, concat, formattedStartDate);
                    }
                    
                }
                if (!reader.HasRows) {
                    MessageBox.Show("No data retreive!", "Message");

                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


        }
        int BID = 0;

        //This method function is to count the raw of table BookID
        public void checkBorrowed()
        {
            int BRID = 0;
            try
            {
                SqlConnection conn = new SqlConnection(config);
                conn.Open();
                SqlCommand com = new SqlCommand("Select BorrowedID from BorrowInfo where RegisterID = '" + ID + "'", conn);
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
                SqlCommand com = new SqlCommand("Select Count(BookID) from BooksBorrowed where BorrowedID = '" + BRID + "'", conn);
                SqlDataReader reader = com.ExecuteReader();
                while (reader.Read())
                {
                    BID = Convert.ToInt32(reader.GetValue(0));
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void textbox1Search_Enter(object sender, EventArgs e)
        {
            if (textbox1Search.Text == "Enter ID")
            {
                textbox1Search.Text = "";

                textbox1Search.ForeColor = Color.Black;
            }
        }

        private void textbox1Search_Leave(object sender, EventArgs e)
        {

            if (textbox1Search.Text == "")
            {
                textbox1Search.Text = "Enter ID";

                textbox1Search.ForeColor = Color.Silver;
            }
        }
       public static string Ammount = "";
        public void CheckPenalty()
        {

            try
            {
                SqlConnection conn = new SqlConnection(config);
                conn.Open();

                SqlCommand comm = new SqlCommand("Select format(Amount, 'c','en-PH') from Penalty where RegisterID = @RegisterID", conn);
                comm.Parameters.AddWithValue("@RegisterID", ID);
                SqlDataReader reader = comm.ExecuteReader();

                while (reader.Read())
                {
                    Ammount = reader.GetValue(0).ToString();

                }

                reader.Close();
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        public static long Contact;
        public static string ID;
        public static string Fname, Lname, gender, Mail, Address; 
        public static string data, Status;

        private void button_AddMember_Click(object sender, EventArgs e)
        {
            Addmember addmember = new Addmember(new Dashboard());
            addmember.Show();
        }


       
        private void dataGridViewMember_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string colName = dataGridViewMember.Columns[e.ColumnIndex].Name;
            ID = this.dataGridViewMember.CurrentRow.Cells[0].Value.ToString();
            
            if (colName== "Edit")
            {
                try
                {
                    SqlConnection conn = new SqlConnection(config);
                    conn.Open();
                    SqlCommand com = new SqlCommand("Select * from Registration  Where RegisterID = '" + ID + "' ", conn);
                    SqlDataReader reader = com.ExecuteReader();

                    while (reader.Read()) {

                        Fname = reader[1].ToString();
                        Lname = reader[2].ToString();
                        gender = reader[3].ToString();
                        Contact = (long)reader[4];
                        Mail = reader[5].ToString();
                        Address = reader[6].ToString();
                     
                        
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
                    SqlCommand com = new SqlCommand("Select R_Status from RegisterStatus  Where RegisterID = '" + ID + "' ", conn);
                    SqlDataReader reader = com.ExecuteReader();

                    while (reader.Read())
                    {
                        Status = reader[0].ToString();
                        Update_Member update_ = new Update_Member(this);
                        update_.Show();

                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
        private void dataGridViewMember_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
             data = this.dataGridViewMember.CurrentRow.Cells[0].Value.ToString();
            try
            {
                SqlConnection conn = new SqlConnection(config);
                conn.Open();
                using (SqlCommand com = new SqlCommand("SELECT Firstname, Lastname, Gender, ContactNo, Mail, Address FROM Registration WHERE RegisterID = @ID", conn))
                {
                    com.Parameters.AddWithValue("@ID", data);
                    using (SqlDataReader reader = com.ExecuteReader())
                    {
                        if (reader.Read())
                        {


                            Fname = reader[0].ToString();
                            Lname = reader[1].ToString();
                            gender = reader[2].ToString();
                            Contact = (long)reader[3];
                            Mail = reader[4].ToString();
                            Address = reader[5].ToString();


                        }
                        else
                        {
                            MessageBox.Show("No record found with the selected ID.");
                        }
                    }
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

                SqlCommand comm = new SqlCommand("Select format(Amount, 'c','en-PH') from Penalty where RegisterID = @RegisterID", conn);
                comm.Parameters.AddWithValue("@RegisterID",data);
                SqlDataReader reader = comm.ExecuteReader();

                while (reader.Read())
                {
                    Ammount = reader.GetValue(0).ToString();
                }

                reader.Close();
                conn.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            if (Ammount != string.Empty)
            {
                Profile form = new Profile();
                form.Size = new Size(form.Width = 534, form.Height = 482);
                form.Show();
            }
            else
            {
                Profile form = new Profile();
                form.Show();
            }
        }

       
    }
}
