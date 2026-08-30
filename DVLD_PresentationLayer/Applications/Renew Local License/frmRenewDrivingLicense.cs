using DVLD_BusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_PresentationLayer.Licenses
{
    public partial class frmRenewDrivingLicense : Form
    {
        public frmRenewDrivingLicense()
        {
            InitializeComponent();
        }

        private int _OldLicenseID = -1;
        private clsLicense _OldLicense;
        private clsLicense _NewLicense;

        private void ctrlDriverLicenseInfoWithFilter1_OnSelectedLicense(int obj)
        {
            _OldLicenseID = obj;

            _OldLicense = ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo;
            if(_OldLicense != null)
            {
                llShowLicenseHistory.Enabled = true;
                ctrlApplicationNewLicenseInfo1.LoadOldLicenseInfo(_OldLicenseID);
                if(!_OldLicense.IsLicenseExpired())
                {
                    MessageBox.Show($"Selected License is not yet expired, it will expire on: {_OldLicense.ExpirationDate.ToString("dd-MMM-yyyy")}", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                   btnRenew.Enabled = false;
                }
                else if(!_OldLicense.IsActive)
                {
                    MessageBox.Show($"Selected License is not active", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    btnRenew.Enabled = false;
                }
                else
                {
                    btnRenew.Enabled = true;
                }
                
            }
            else
            {
                llShowLicenseInfo.Enabled = false;
                llShowLicenseHistory.Enabled = false;
                ctrlApplicationNewLicenseInfo1.ResetDefultValues();
            }
            
        }

        private void frmRenewDrivingLicense_Load(object sender, EventArgs e)
        {
            ctrlApplicationNewLicenseInfo1.ResetDefultValues();
            llShowLicenseHistory.Enabled= false;
            llShowLicenseInfo.Enabled= false;
            ctrlDriverLicenseInfoWithFilter1.FilterFocus();
        }

        private void btnRenew_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to renew the license?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Information) != DialogResult.Yes)
                return;

            string Note = ctrlApplicationNewLicenseInfo1.Notes;
            int CreatedByUserID = clsGlobalSettings.CurrentUser.UserID;
            _NewLicense = _OldLicense.RenewLicense(Note, CreatedByUserID);

            if (_NewLicense != null)
            {
                MessageBox.Show($"Liense Renewed Successfully with a new license id={_NewLicense.LicenseID}", "Renewed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnRenew.Enabled = false;
                ctrlApplicationNewLicenseInfo1.RenewLicenseApplicationID = _NewLicense.ApplicationID;
                ctrlApplicationNewLicenseInfo1.RenewedLicenseID = _NewLicense.LicenseID;
                ctrlDriverLicenseInfoWithFilter1.FilterEnabled = false;
                llShowLicenseInfo.Enabled = true;                

            }
            else
            {
                MessageBox.Show($"Liense Renewed Failed ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                
            }
            

        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowLicenseHistory frm = new frmShowLicenseHistory(_OldLicense.ApplicationInfo.ApplicantPersonID);
            frm.ShowDialog();
        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowLicenseInfo frm = new frmShowLicenseInfo(_NewLicense.LicenseID);
            frm.ShowDialog();
        }
    }
}
