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
    public partial class Booking : Form
    {
        public Booking()
        {
            InitializeComponent();
        }
        //Declare global variables
        const double GenOpenPrice = 1.10;
        const double BestInSPrice = 1.50;
        const double SuitePrice = 2500;
        const double ParkingPrice = 150;
        const double FullHSPrice = 1500;

        private void makeABookingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Declare local variables
            double dblTotalCost = 0;
            int intNoTickets = 0;
            string strNameMatch;
            DateTime dtDateOfMatch;
            bool blnValidInput = true;

            intNoTickets = Convert.ToInt32(Math.Round(NUDNoPeople.Value, 0));

            blnValidInput = ValidateFormInput(blnValidInput);

            if (blnValidInput == true)
            {
                dblTotalCost = CalcTotalCost(dblTotalCost, intNoTickets);

                dblTotalCost = CalcParking(dblTotalCost);

                dblTotalCost = CalcFullHS(dblTotalCost);


                strNameMatch = cboMatch.SelectedItem.ToString();
                dtDateOfMatch = dtpDate.Value.Date;

                DisplayOutput(dblTotalCost, intNoTickets, strNameMatch, dtDateOfMatch);

            }

        }

        private bool ValidateFormInput(bool blnValidInput)
        {
            //Validate the match
            if (cboMatch.Text == "")
            {
                MessageBox.Show("Please enter match", "Error");
                blnValidInput = false;
            }

            // Validate number of people
            if (NUDNoPeople.Value <= 0)
            {
                MessageBox.Show("Please enter correct number of people", "Error");
                blnValidInput = false;
            }

            //Validate the date
            if (dtpDate.Value <= DateTime.Today.AddDays(7))
            {
                MessageBox.Show("Please enter a date for 7 days in advance", "Error");
                blnValidInput = false;
            }

            //Validate the seating
            if (!radGenOpen.Checked && !radBehindS.Checked && !radBestInS.Checked && !radSuite.Checked)
            {
                MessageBox.Show("Please enter seating", "Error");
                blnValidInput = false;
            }

            //Validate parking and full hospitality
            if (chkParking.Checked && chkFullHS.Checked)
            {
                MessageBox.Show("Please select one service only", "Error");
                blnValidInput = false;
            }
            return blnValidInput;
        }

        private double CalcTotalCost(double dblTotalCost, int intNoTickets)
        {
            int intMatchIndex = cboMatch.SelectedIndex;
            double dblLowestPrice = ArrayClass.LowestPrice[intMatchIndex];

            if (radBestInS.Checked)
            {
                dblTotalCost = (dblLowestPrice * BestInSPrice) * intNoTickets;
            }
            else
            if (radGenOpen.Checked)
            {
                dblTotalCost = (dblLowestPrice * GenOpenPrice) * intNoTickets;
            }
            else
            if (radBehindS.Checked)

            {
                dblTotalCost = dblLowestPrice * intNoTickets;
            }
            else
            if (radSuite.Checked)
            {
                dblTotalCost = SuitePrice * intNoTickets;
            }
            return dblTotalCost;

        }

        private double CalcParking(double dblTotalCost)
        {
            if (chkParking.Checked)
            {
                dblTotalCost += ParkingPrice;
            }
            return dblTotalCost;
        }
        private double CalcFullHS(double dblTotalCost)
        {
            if (chkFullHS.Checked)
            {
                dblTotalCost += FullHSPrice;
            }
            return dblTotalCost;
        }

        private void DisplayOutput(double dblTotalCost, int intNoTickets, string strNameMatch, DateTime dtDateOfMatch)
        {
            lblMatch.Text = strNameMatch;
            lblMatchDate.Text = dtDateOfMatch.ToString("");
            lblNoTickets.Text = intNoTickets.ToString("");
            lblTotalCost.Text = dblTotalCost.ToString("");
        }


        private void Booking_Load(object sender, EventArgs e)
        {
            int intMatchCount;
            for (intMatchCount = 0; intMatchCount < ArrayClass.Match.Length; ++intMatchCount)
            {
                cboMatch.Items.Add(ArrayClass.Match[intMatchCount]);
            }
        }

        private void clearToolStripMenuItem_Click(object sender, EventArgs e)
        {
            cboMatch.Text = "";
            lblMatch.Text = "";
            lblNoTickets.Text = "0";
            lblMatchDate.Text = "";
            lblTotalCost.Text = "0,00";
            NUDNoPeople.Value = 0;
            radBehindS.Checked = false;
            radBestInS.Checked = false;
            radGenOpen.Checked = false;
            radSuite.Checked = false;
            chkParking.Checked = false;
            chkFullHS.Checked = false;
        }
    }
}
