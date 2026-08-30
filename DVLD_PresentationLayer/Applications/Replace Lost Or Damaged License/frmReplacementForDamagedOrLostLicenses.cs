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
    public partial class frmReplacementForDamagedOrLostLicenses : Form
    {
        private int _OldLicenseID = -1;
        private clsLicense _OldLicense;
        private clsLicense _ReplacedLicense;

        private clsLicense.enIssueReason _IssueReason; 
        public frmReplacementForDamagedOrLostLicenses()
        {
            InitializeComponent();
        }


        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowLicenseHistory frm = new frmShowLicenseHistory(_OldLicense.ApplicationInfo.ApplicantPersonID);
            frm.ShowDialog();
        }

        private void ctrlDriverLicenseInfoWithFilter1_OnSelectedLicense(int obj)
        {
            _OldLicenseID = obj;
            _OldLicense = ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo;
            //_OldLicense = clsLicense.FindLicenseByLicenseID(_OldLicenseID);

            rbDamaged_CheckedChanged(null, null);

            llShowLicenseHistory.Enabled = true;
            ctrlApplicationInfoForLicenseReplacement1.OldLicenseID = _OldLicenseID.ToString();

            if ( _OldLicense != null )
            {
                if(!_OldLicense.IsActive)
                {
                    MessageBox.Show("Selected License is not Active, Choose an active license", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                btnIssuereplacement.Enabled = _OldLicense.IsActive;

            }else
            {
                ctrlApplicationInfoForLicenseReplacement1.ResetDefultValues();
                llShowLicenseHistory.Enabled=false;
                llShowNewLicenseInfo.Enabled = false;
                btnIssuereplacement.Enabled=false;
            }
        }

        private void btnIssuereplacement_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Are you sure you want to replace this license", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                { return; }

            int createdByUserID = clsGlobalSettings.CurrentUser.UserID;
            _ReplacedLicense = _OldLicense.Replace(_IssueReason, createdByUserID);

            if( _ReplacedLicense != null )
            {
                ctrlApplicationInfoForLicenseReplacement1.ReplacedLicenseApplicationID = _ReplacedLicense.ApplicationID.ToString();
                ctrlApplicationInfoForLicenseReplacement1.ReplacedLicenseID = _ReplacedLicense.LicenseID.ToString();

                btnIssuereplacement.Enabled = false;
                ctrlDriverLicenseInfoWithFilter1.FilterEnabled = false;
                gbIssuereason.Enabled = false;

                llShowNewLicenseInfo.Enabled = true;
                MessageBox.Show($"License Replaced Successfully with id = {_ReplacedLicense.LicenseID}", "Succeded", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }

            


        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void rbDamaged_CheckedChanged(object sender, EventArgs e)
        {
            if(rbDamaged.Checked)
            {
                lblTitle.Text = "Replacement For Damaged License";
                _IssueReason = clsLicense.enIssueReason.ReplacementForDamaged;
                ctrlApplicationInfoForLicenseReplacement1.ApplicationFees = clsManageApplicationTypes.FindApplicationType((int)clsApplication.enApplicationType.ReplaceDamageDrivingLicense).ApplicationFees.ToString();
            }
            else if(rbLost.Checked)
            {
                lblTitle.Text = "Replacement For Lost License";
                _IssueReason = clsLicense.enIssueReason.ReplacementForLost;
                ctrlApplicationInfoForLicenseReplacement1.ApplicationFees = clsManageApplicationTypes.FindApplicationType((int)clsApplication.enApplicationType.ReplaceLostDrivingLicense).ApplicationFees.ToString();
            }
            this.Text = lblTitle.Text;
        }

        private void frmReplacementForDamagedOrLostLicenses_Load(object sender, EventArgs e)
        {
            
            ctrlApplicationInfoForLicenseReplacement1.ResetDefultValues();
        }

        private void llShowNewLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowLicenseInfo frm = new frmShowLicenseInfo(_ReplacedLicense.LicenseID);
            frm.ShowDialog();
        }
    }
}
