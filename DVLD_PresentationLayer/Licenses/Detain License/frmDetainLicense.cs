using DVLD_BusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_PresentationLayer.Licenses
{
    public partial class frmDetainLicense : Form
    {
        private int _LicenseID = -1;
        private clsLicense _LicenseInfo;
        public frmDetainLicense()
        {
            InitializeComponent();
        }

        private void frmDetainLicense_Load(object sender, EventArgs e)
        {
            llShowLicenseHistory.Enabled = false;
            llShowLicenseInfo.Enabled = false;
            btnDetain.Enabled = false;
            txtFineFees.Enabled = false;
            lblDetainDate.Text = DateTime.Now.ToString("dd MMM yyyy");
            lblCreatedBy.Text = clsGlobalSettings.CurrentUser.UserName;
            lblDetainID.Text = "[????]";
            lblLicenseID.Text = "[????]";
        }

        private void txtFineFees_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void ctrlDriverLicenseInfoWithFilter1_OnSelectedLicense(int obj)
        {
            _LicenseID = obj;
            //_LicenseInfo = clsLicense.FindLicenseByLicenseID(_LicenseID);
            _LicenseInfo = ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo;

            if( _LicenseInfo != null )
            {
                lblLicenseID.Text = _LicenseID.ToString();
                llShowLicenseHistory.Enabled = true;

                if(clsDetainedLicense.IsDetainedLicense(_LicenseID))
                {
                    MessageBox.Show("Selected License is Detained, Choose another one", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if(!_LicenseInfo.IsActive)
                {
                    MessageBox.Show("License is not active", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                txtFineFees.Enabled = true;
                txtFineFees.Focus();
                btnDetain.Enabled = true;

            }

        }

        private void btnDetain_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Are you sure you want to detain this license", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;


            float FineFees = Convert.ToSingle(txtFineFees.Text.Trim());

            int DetainID = _LicenseInfo.Detain(FineFees, clsGlobalSettings.CurrentUser.UserID);

            if (DetainID != -1)
            {
                btnDetain.Enabled = false;
                txtFineFees.Enabled = false;
                llShowLicenseInfo.Enabled = true;
                lblDetainID.Text = DetainID.ToString();
                MessageBox.Show($"License Detained Successfully with ID = {DetainID}", "License Detained", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else
            {
                MessageBox.Show($"License Detained Failed", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowLicenseInfo frm = new frmShowLicenseInfo(_LicenseID);
            frm.ShowDialog();
        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowLicenseHistory frm = new frmShowLicenseHistory(_LicenseInfo.DriverInfo.PersonID);
            frm.ShowDialog();
        }

        private void frmDetainLicense_Activated(object sender, EventArgs e)
        {
            ctrlDriverLicenseInfoWithFilter1.FilterFocus();
        }
    }
}
