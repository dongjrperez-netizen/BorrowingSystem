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
    public partial class Librarian_login : Form
    {
        public Librarian_login()
        {
            InitializeComponent();
            
        }

        private void Librarian_login_Load(object sender, EventArgs e)
        {

            label1ID.Text = Form_Login.LID.ToString();
            label2Name.Text = Form_Login.FName.ToString() + " " + Form_Login.Lname.ToString();
            label3Gender.Text = Form_Login.Gender.ToString();
            label7Contact.Text = Form_Login.ContactNO.ToString();
               
        }
       
    }
}
