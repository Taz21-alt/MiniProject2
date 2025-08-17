using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniProject2
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }
        int intPassW = 0;
        private void loginToolStripMenuItem_Click(object sender, EventArgs e)
        {
            bool blnValidPassW = true;

            blnValidPassW = ValidatePassword(blnValidPassW);

            if (blnValidPassW == true) 
            {
                if(cbLoginID.Text == "Admin")
                {
                    Admin f1 = new Admin();
                    this.Visible = false;
                    f1.ShowDialog();
                }
                else
                if(cbLoginID.Text == "Fan")
                {
                    Booking f1 = new Booking();
                    this.Visible = false;
                    f1.ShowDialog();
                }
            }
        }

        private bool ValidatePassword(bool blnValidPassW)
        { 
            if(txtPassword.Text != "TAZ" &&  txtPassword.Text !="SNK" &&  txtPassword.Text != "TAC")
            {
                MessageBox.Show("Please enter correct password", "Error");
                    blnValidPassW = false;

                intPassW++;
                if(intPassW ==3)
                {
                    Application.Exit();
                }
            }return blnValidPassW;
        }
    }
}
