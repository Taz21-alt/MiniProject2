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
    public partial class Admin : Form
    {
        public Admin()
        {
            InitializeComponent();
        }
        public static string InputBox(string prompt, string title, string defaultValue)
        {
            InputBoxDialog ib = new InputBoxDialog();
            ib.FormPrompt = prompt;
            ib.FormCaption = title;
            ib.DefaultValue = defaultValue;
            ib.ShowDialog();
            string s = ib.InputResponse;
            ib.Close();
            return s;
        }

        private void Admin_Load(object sender, EventArgs e)
        {

        }

        private void btnAddMatches_Click(object sender, EventArgs e)
        {
            string[] NewMatch = new string[3];
            double[] NewLowestPrice = new double[3];

            for(int i = 0; i < ArrayClass.Match.Length; i++) 
            {
                NewMatch[i] = InputBox("Please enter the match", "Match", "");
                NewLowestPrice[i] = Convert.ToDouble(InputBox("Please enter price", "Price", ""));
            }

            ArrayClass.Match = NewMatch;
            ArrayClass.LowestPrice = NewLowestPrice;
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (btnReturn.Enabled)
            {
                Login f1 = new Login();
                this.Visible = false;
                f1.ShowDialog();
            }
        }
    }
}
