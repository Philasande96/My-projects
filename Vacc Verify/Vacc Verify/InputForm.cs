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
    public partial class InputForm : Form
    {
        int year;
        public InputForm()
        {
            InitializeComponent();
        }

        private void gunaButton1_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Are you sure you want to exit the system? ","Vacc Verify System", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
            else
            {
                this.Refresh();
            }
        }

        private void InputForm_Load(object sender, EventArgs e)
        {
            timer1.Stop();
            progree.Visible = false;
            txtID.Focus();
            txtID.TabIndex = 0;
            Random ran = new Random();
            int x, y;
            x = 100;
            y = 10000;
            int min, maxi;
            min = 59000;
            maxi = 129000090;
            int Death = ran.Next(x, y);
            int Discovery = ran.Next(x, y);
            int Quaran = ran.Next(x, y);
            Double Vaccinated = ran.Next(min, maxi);
            lbldeath.Text = Death.ToString();
            lblDisco.Text = Discovery.ToString();
            lblQuanra.Text = Quaran.ToString();
            lblVaccin.Text = Vaccinated.ToString();
          //  progree.Visible = false;
           // lblStatus.Visible = false;


        }

        private void BtnVery_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text))
            {
                errorProvider1.SetError(txtID, "ID Or Passport is Required!");
                txtID.Focus();
                return;
            }else
            {
                errorProvider1.Clear();
            }
            if (string.IsNullOrEmpty(txtCellphone.Text))
            {
                errorProvider1.SetError(txtCellphone, "Cellphone is Required!");
                txtCellphone.Focus();
                return;
            }
            else
            {
                errorProvider1.Clear();
            }
            if(txtID.TextLength < 13)
            {
                errorProvider1.SetError(txtID, "Invalid ID Number!");
                txtID.Clear();
                txtID.Focus();
                return;
            }
            else
            {
                errorProvider1.Clear();
            }

            if(txtCellphone.Text.StartsWith("0") || txtCellphone.Text.StartsWith("+27"))
            {

            }
            else
            {
                errorProvider1.SetError(txtCellphone, "Invalid Cellphone number");
                txtCellphone.Clear();
                txtCellphone.Focus();
                return;
            }
            if (txtCellphone.Text.StartsWith("+27"))
            {
                txtCellphone.MaxLength = 12;
                return;
            }
            else if (txtCellphone.Text.StartsWith("0"))
            {
                txtCellphone.MaxLength = 10;
                //+2772 596 1663
                return;
            }
            else
            {
                errorProvider1.SetError(txtCellphone, "Invalid Cellphone Number");
                txtCellphone.Clear();
                txtCellphone.Focus();
               // return;
            }

            if(string.IsNullOrEmpty(txtID.Text.Trim()) == false && (string.IsNullOrEmpty(txtCellphone.Text.Trim()) == false))
            {
                //Weel
                lblStatus.Visible = true;
                progree.Visible = true;
                timer1.Start();
             
            }

        }

        private void txtID_TextChanged(object sender, EventArgs e)
        {
            if(txtID.TextLength == 13)
            {
                txtID.Enabled = false;
                txtID.ForeColor = Color.Blue;
            }
            
        }

        private void txtID_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (!char.IsNumber(e.KeyChar) & (Keys)e.KeyChar != Keys.Back & (Keys)e.KeyChar != Keys.Enter & (Keys)e.KeyChar != Keys.Oemcomma)
                {
                    MessageBox.Show("Alphabetical and Other Special Characters Not Allowed! \n " +
                        "Use Numerical Values Instead!", "ID Or Passport Number is  Invalid!",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                    e.Handled = true;
                    return;
                }

                base.OnKeyPress(e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Something went wrong Please restart your Program! \n " + ex.Message);
            }

        }

        private void txtCellphone_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void txtCellphone_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (!char.IsNumber(e.KeyChar) & (Keys)e.KeyChar != Keys.Back & (Keys)e.KeyChar != Keys.Enter & (Keys)e.KeyChar != Keys.Oemcomma)
                {
                    MessageBox.Show("Alphabetical and Other Special Characters Not Allowed! \n " +
                        "Use Numerical Values Instead!", "Cellphone Number is  Invalid!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    e.Handled = true;
                    return;
                }

                base.OnKeyPress(e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Something went wrong Please restart your Program! \n " + ex.Message);
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblStatus.Visible = true;
            progree.Visible = true;
            timer1.Start();
            progree.Minimum = 0;
            progree.Maximum = 100;
            progree.Value++;
            if (progree.Value >= 0 && progree.Value <= 60)
            {
                lblStatus.Text = "Fetching your Data! Please Wait...";

            }
            else if (progree.Value > 60 && progree.Value <= 85)
            {
                lblStatus.Text = "Finalizing Verification...";
            }
            else if (progree.Value == 100)
            {
                lblStatus.Text = "Fully Vacinated Philasande Mathafeni!";
                progree.Visible = false;
            }
        }
    }
}
