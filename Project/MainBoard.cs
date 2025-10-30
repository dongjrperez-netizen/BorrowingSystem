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
    public partial class MainBoard : Form
    {
        bool TransactionDowmButton;
        bool MebuBarExpans;
        public MainBoard()
        {
            InitializeComponent();
        }
        private void Form2_Load(object sender, EventArgs e)
        {
          
            Dashboard dashboard = new Dashboard();
            ShowForm(dashboard);
            

            labelID.Text = Form_Login.LID.ToString();
          
        }

        public void ShowForm(Form form)
        {
            panelformshow.Controls.Clear();

            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill; 

            panelformshow.Controls.Add(form);

    
            form.Show();
        }


        private void timerTransaction_Tick(object sender, EventArgs e)
        {
            if (TransactionDowmButton)
            {
                panelTransactinCont.Height += 10;
                if (panelTransactinCont.Height == panelTransactinCont.MaximumSize.Height)
                {
                    TransactionDowmButton = false;
                    timerTransaction.Stop();
                }

            }
            else {
                panelTransactinCont.Height -= 10;
                if (panelTransactinCont.Height == panelTransactinCont.MinimumSize.Height) {
                    TransactionDowmButton = true;
                    timerTransaction.Stop();
                }
            }
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            timerTransaction.Start();

        }
    
        private void timerMenu_Tick(object sender, EventArgs e)
        {
            
            if (MebuBarExpans)
            {
                flowLayoutPanelMenu.Width -= 10;
                if (flowLayoutPanelMenu.Width == flowLayoutPanelMenu.MinimumSize.Width )
                {
                     MebuBarExpans = false;
                        timerMenu.Stop();
                   
                    
                }
               


            }
            else
            {
                flowLayoutPanelMenu.Width += 10;
                if (flowLayoutPanelMenu.Width == flowLayoutPanelMenu.MaximumSize.Width )
                {
                    
                  
                        MebuBarExpans = true;
                        timerMenu.Stop();
                    
                }
            }

        }

        private void button4_Click(object sender, EventArgs e)
        {
            timerMenu.Start();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            ShowForm(dashboard);

        }

        private void button5_Click(object sender, EventArgs e)
        {
            Members members = new Members();
            ShowForm(members);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Books books = new Books();
            ShowForm(books);
        }

        private void rounded_Picturebox1_Click(object sender, EventArgs e)
        {
            Librarian_login info = new Librarian_login();
            info.Show();
        }

        private void buttonBorrow_Click(object sender, EventArgs e)
        {
            Borrow borrow = new Borrow(new Dashboard());
            borrow.Show();
        }

        private void buttonReturn_Click(object sender, EventArgs e)
        {
            Return RT = new Return();
            RT.Show();
        }

        private void button13_Click(object sender, EventArgs e)
        {

        }
        private void button9_Click(object sender, EventArgs e)
        {
            Extend extend = new Extend(new Members());
            extend.Show();
        }

        private void button13_Click_1(object sender, EventArgs e)
        {

            Penalty show = new Penalty(new Members());
            
            show.Show();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            MainBoard form2 = new MainBoard();
            form2.Hide();
            Form_Login form_Login = new Form_Login();
            form_Login.Show();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            Form_Login login = new Form_Login();
            login.Show();
            this.Hide();
        }
    }
}
