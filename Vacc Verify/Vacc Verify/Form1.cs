using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vacc_Verify
{
    public partial class Loader : Form
    {
        public Loader()
        {
            InitializeComponent();
        }

        private void Loader_Load(object sender, EventArgs e)
        {
            timer1.Start();
            lblStatus.Text = null;
            
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            progree.Minimum = 0;
            progree.Maximum = 100;
            progree.Value++;
            progree.UseProgressPercentText = true;
            if(progree.Value > 10 && progree.Value < 20)
            {
                lblStatus.Text = "Vaccinne Is the only Help.\n" +
                    "Take Vaccine";
            }
            else if (progree.Value > 20 && progree.Value < 30)
            {
                lblStatus.Text = "Close your Mouth\n" +
                    "When coughing.";
            }
            else if (progree.Value > 30 && progree.Value < 40)
            {
                lblStatus.Text = "Wash your Hands Regularly\n" +
                    "With Soap.";
            }
            else if (progree.Value > 40 && progree.Value < 50)
            {
                lblStatus.Text = "Use your Elbow when Greeting\n" +
                    "Each Other, NO HUGS.";
            }
            else if (progree.Value > 50 && progree.Value < 60)
            {
                lblStatus.Text = "Please Visit Doctor\n" +
                    "When you feel strong chest pains.";
            }
            else if (progree.Value > 60 && progree.Value < 70)
            {
                lblStatus.Text = "If Not Vaccinated!!!!\n" +
                    "Is still chance take Vaccine";
            }
            else if (progree.Value > 70 && progree.Value < 80)
            {
                lblStatus.Text = "Protect you and others by\n" +
                    "Always Putting your face MASK.";
            }
            else if (progree.Value > 80 && progree.Value < 90)
            {
                lblStatus.Text = "Vaccinne Is the only Help.\n" +
                    "Take Vaccine";
            }
            else if (progree.Value > 90 && progree.Value < 100)
            {
                lblStatus.Text = "We care for all South Africans\n" +
                    "Thank you, Stay Safe.";
            }
            if(progree.Value == progree.Maximum)
            {
                timer1.Stop();
                lblStatus.Text = "PROUDLY SOUTH AFRICAN";
                this.Hide();
                InputForm we = new InputForm();
                we.Show();   
            }








        }

        private void progree_Click(object sender, EventArgs e)
        {

        }
    }
}
