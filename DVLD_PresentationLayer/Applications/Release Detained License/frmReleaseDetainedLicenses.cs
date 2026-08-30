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
    public partial class frmReleaseDetainedLicenses : Form
    {
        private int _LicenseID = -1;
        private clsLicense _LicenseInfo;
        public frmReleaseDetainedLicenses()
        {
            InitializeComponent();
        }
        public frmReleaseDetainedLicenses(int  LicenseID)
        {
            InitializeComponent();
            _LicenseID = LicenseID;
        }



        private void frmReleaseDetainedLicenses_Load(object sender, EventArgs e)
        {
            lblCreatedBy.Text = clsGlobalSettings.CurrentUser.UserName;
            lblApplicatiionFees.Text = clsManageApplicationTypes.FindApplicationType((int)clsApplication.enApplicationType.ReleaseDetainedDrivingLicense).ApplicationFees.ToString();
            llShowLicenseHistory.Enabled = false;
            llShowLicenseInfo.Enabled = false;

            if(_LicenseID != -1)
                ctrlDriverLicenseInfoWithFilter1.LoadLicenseInfo(_LicenseID);

        }

        private void ctrlDriverLicenseInfoWithFilter1_OnSelectedLicense(int obj)
        {
            _LicenseID = obj;
            _LicenseInfo = ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo;

            if( _LicenseInfo != null )
            {
                llShowLicenseHistory.Enabled = true;
                llShowLicenseInfo.Enabled = true;

                lblLicenseID.Text = _LicenseID.ToString();

                if(_LicenseInfo.IsDetained)
                {
                    lblDetainDate.Text = _LicenseInfo.DetainedInfo.DetainDate.ToString("dd-MMM-YYYY");
                    lblDetainID.Text = _LicenseInfo.DetainedInfo.DetainedID.ToString();
                    lblFineFees.Text = _LicenseInfo.DetainedInfo.FineFees.ToString();
                    //lblApplicatiionFees.Text = clsManageApplicationTypes.FindApplicationType((int)clsApplication.enApplicationType.ReleaseDetainedDrivingLicense).ApplicationFees.ToString();
                    lblTotalFees.Text = (Convert.ToSingle(lblFineFees.Text) + Convert.ToSingle(lblApplicatiionFees.Text)).ToString();
                    btnRelease.Enabled = true;
                }
                else
                {
                    btnRelease.Enabled = false;
                    MessageBox.Show("License is not detained, choose another one", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
            }

        }

        private void btnRelease_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to release this detained license", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;


            int ReleasedByUserID = clsGlobalSettings.CurrentUser.UserID;
            int ApplicationID = -1;

            if(_LicenseInfo.ReleaseDetainedLicense(ReleasedByUserID, ref ApplicationID))
            {
                MessageBox.Show("License is Released Successfully", "Release License", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnRelease.Enabled = false;
                ctrlDriverLicenseInfoWithFilter1.FilterEnabled = false;
                llShowLicenseInfo.Enabled = true;
                lblApplicationID.Text = _LicenseInfo.DetainedInfo.ReleaseApplicationID.ToString();
            }
            else
            {
                MessageBox.Show("License is Not Released", "Release License", MessageBoxButtons.OK, MessageBoxIcon.Information);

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

        private void frmReleaseDetainedLicenses_Activated(object sender, EventArgs e)
        {
            ctrlDriverLicenseInfoWithFilter1.FilterFocus();
        }
    }
}
