using DVLD_BusinessLayer;
using DVLD_PresentationLayer.Licenses;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_PresentationLayer.Driver
{
    public partial class frmDriver : Form
    {
        public frmDriver()
        {
            InitializeComponent();
        }

        DataView dvDrivers = new DataView();
        private void frmDriver_Load(object sender, EventArgs e)
        {
            cbFilter.Items.Add("None");
            cbFilter.Items.Add("Driver ID");
            cbFilter.Items.Add("Person ID");
            cbFilter.Items.Add("National No");
            cbFilter.Items.Add("Full Name");
            cbFilter.SelectedIndex = 0;


            DataTable dtDrivers = clsDriver.GetDriversList();
            dvDrivers = dtDrivers.DefaultView;
            dgvDrivers.DataSource = dvDrivers;
            lblRecordCount.Text = "#Records: " + dgvDrivers.RowCount.ToString();
        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterValue.Text = "";

            if(cbFilter.SelectedIndex == 0)
            {
                dvDrivers.RowFilter = "";
                txtFilterValue.Text = "";
                txtFilterValue.Visible = false;
                return;
            }
            else
            {
                txtFilterValue.Visible = true;
                txtFilterValue.Focus();

            }

            

        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            switch (cbFilter.Text)
            {
                case "Person ID":
                    {
                        if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                            e.Handled = true; // prevent character BEFORE it appears

                        break;
                    }
                case "Driver ID":
                    {
                        if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                            e.Handled = true; // prevent character BEFORE it appears

                        break;
                    }
            }
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(txtFilterValue.Text))
            {
                dvDrivers.RowFilter = "";
                return;
            }

            switch (cbFilter.SelectedItem)
            {
                case "Driver ID":
                    {
                        dvDrivers.RowFilter = $"DriverID = {Convert.ToInt32(txtFilterValue.Text)}";
                        break;
                    }
                case "Person ID":
                    {
                        dvDrivers.RowFilter = $"PersonID = {Convert.ToInt32(txtFilterValue.Text)}";
                        break;
                    }
                case "National No":
                    {
                        dvDrivers.RowFilter = $"NationalNo LIKE '{txtFilterValue.Text}%'";
                        break;
                    }
                case "Full Name":
                    {
                        dvDrivers.RowFilter = $"FullName LIKE '{txtFilterValue.Text}%'";
                        break;
                    }
            }
            lblRecordCount.Text = "#Records: " + dgvDrivers.RowCount.ToString();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void showPersonInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPersonDetails frm = new frmPersonDetails((int)dgvDrivers.CurrentRow.Cells[1].Value);
            frm.ShowDialog();
        }

        private void issueInternationalLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PersonID = (int)dgvDrivers.CurrentRow.Cells[1].Value;
            int LicenseID = clsLicense.GetActiveLicenseIDByPersonID( PersonID, 3);
            
            if( LicenseID == -1 )
            {
                MessageBox.Show("You should have a local license with license class 3 before applying to internationl license", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }    

            frmNewInternationalLicenseApplication frm = new frmNewInternationalLicenseApplication(LicenseID);
            frm.ShowDialog();   
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowLicenseHistory frm = new frmShowLicenseHistory((int)dgvDrivers.CurrentRow.Cells[1].Value);
            frm.ShowDialog();
        }
    }
}
