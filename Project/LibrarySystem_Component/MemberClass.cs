using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Project.SQL_CONNECTION;

namespace Project.LibrarySystem_Component
{
    interface EXECUTEQUERY {
        void executeQuery();
    }
    internal class MemberLoad : EXECUTEQUERY
    {
        private static ArrayList MemberList = new ArrayList();

        public static ArrayList GetList()
        {
            return MemberList;
        }

        public void executeQuery()
        {
            try
            {
                MemberList.Clear();
                SQLConnectionSingle connectionSQL = new SQLConnectionSingle();
                connectionSQL.Connection();

                SqlConnection sqlConn = connectionSQL.GetConnection();

                string query = "Select ms.RegisterID, ms.Firstname,ms.Lastname, ms.StartDate, mst.MemberStatus from Members ms inner join MemberStatus mst on mst.RegisterID = ms.RegisterID ";
                using (SqlCommand cmd = new SqlCommand(query, sqlConn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            MemberCrud Memberlist = new MemberCrud();

                            DateTime startDate = reader.GetDateTime(3);
                            string formattedStartDate = startDate.ToString("yyyy-MM-dd");

                            Memberlist.MemberID = Convert.ToInt32(reader.GetValue(0));
                            Memberlist.Name = reader.GetString(1)+" " + reader.GetString(2);
                            Memberlist.startdate = formattedStartDate;
                            Memberlist.status = reader.GetString(4);

                            MemberList.Add(Memberlist);
                        }
                        reader.Close();
                    }
                }
                connectionSQL.CLOSE();
            }
            catch (Exception ex) {
                MessageBox.Show(ex.Message,"Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }
    }
    class AddMember : EXECUTEQUERY
    {
        private string firstname;
        private string lastname;
        private string gender;
        private long contact;
        private string email;
        private string address;
        private string startdate;
        private PictureBox Picture;
        private string expredate;
        private string status;

        public AddMember(string firstname, string lastname, string gender, long contact, string email, string address,
                         string startdate, PictureBox Picture, string expredate, string status)
        {       
            this.firstname = firstname;
            this.lastname = lastname;
            this.gender = gender;
            this.contact = contact;
            this.email = email;
            this.address = address;
            this.startdate = startdate;
            this.Picture = Picture;
            this.expredate = expredate;
            this.status = status;

        }

        public void executeQuery()
        {
            try
            {
                MemoryStream memory = new MemoryStream();
                Picture.BackgroundImage.Save(memory, System.Drawing.Imaging.ImageFormat.Jpeg);
                byte[] arrImage = memory.GetBuffer();

                SQLConnectionSingle connectionSQL = new SQLConnectionSingle();
                connectionSQL.Connection();

                SqlConnection sqlConn = connectionSQL.GetConnection();

                string query = "EXEC NewMember @fname, @lname, @gender, @contact, @email, @address, @startdate, @Picture, @expredate, @status";
                using (SqlCommand cmd = new SqlCommand(query, sqlConn))
                {
                    cmd.Parameters.AddWithValue("@fname", firstname);
                    cmd.Parameters.AddWithValue("@lname", lastname);
                    cmd.Parameters.AddWithValue("@gender", gender);
                    cmd.Parameters.AddWithValue("@contact", contact);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@address", address);
                    cmd.Parameters.AddWithValue("@startdate", startdate);
                    cmd.Parameters.AddWithValue("@Picture", arrImage);
                    cmd.Parameters.AddWithValue("@expredate", expredate);
                    cmd.Parameters.AddWithValue("@status", status);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show(" Successfully Added!!", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);


                }
                connectionSQL.CLOSE();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
    class MemberCrud
    {
        public int MemberID { get; set; }
        public string Name { get; set; }
        public string startdate { get; set; }
        public string status { get; set; }

    }


}
