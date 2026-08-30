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
    public partial class frmNewInternationalLicenseApplication : Form
    {
        private int _LocalLicenseID = -1;
        private int _InternationalLicenseID = -1;
        
        private clsApplication _InternationalApplication;
        private clsLicense _LocalLicenseInfo;
        clsLicense InternationalLicense;
        public frmNewInternationalLicenseApplication()
        {
            InitializeComponent();
        }

        public frmNewInternationalLicenseApplication(int LicenseID)
        {
            InitializeComponent();
            _LocalLicenseID = LicenseID;

            ctrlDriverLicenseInfoWithFilter1.LoadLicenseInfo(LicenseID);
            ctrlDriverLicenseInfoWithFilter1.FilterEnabled = false;
        }



        private void frmNewInternationalLicenseApplication_Load(object sender, EventArgs e)
        {
            

            llShowLicenseInfo.Enabled = false;
            llShowLicenseHistory.Enabled = false;
            ctrlInternationalApplicationInfo1.LoadDefultValues();
            ctrlDriverLicenseInfoWithFilter1.FilterFocus();

        }

        private void ctrlDriverLicenseInfoWithFilter1_OnSelectedLicense(int obj)
        {
            _LocalLicenseID = obj;
            ctrlInternationalApplicationInfo1.LocalLicenseID = _LocalLicenseID;
            _LocalLicenseInfo = ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo;
            
            if(_LocalLicenseInfo == null)
            {
                return;
            }

            llShowLicenseHistory.Enabled= (_LocalLicenseID != -1);

            if (_HandelDoesDriverHasInternationalLicense())
                return;

            if (!_HandleIsPersonHasLocalLicenceInClassThree())
                return;

            if (!_HandleIsActiveLicenseConstraint())
                return;

            if (!_HandleIsLicenseExpiredConstraint())
                return;

            btnIssue.Enabled = true;
            

        }

        private bool _HandelInternationalApplication()
        {
            _InternationalApplication = new clsApplication();
            _InternationalApplication.ApplicantPersonID = _LocalLicenseInfo.ApplicationInfo.ApplicantPersonID;
            _InternationalApplication.ApplicationDate = DateTime.Now;
            _InternationalApplication.ApplicationTypeID = (int)clsApplication.enApplicationType.NewInternationalLicense;
            _InternationalApplication.ApplicationStatus = clsApplication.enApplicationStatus.Completed;
            _InternationalApplication.LastStutusDate = DateTime.Now;
            _InternationalApplication.PaidFees = (decimal)clsManageApplicationTypes.FindApplicationType((int)clsApplication.enApplicationType.NewInternationalLicense).ApplicationFees;
            _InternationalApplication.CreatedByUserID = clsGlobalSettings.CurrentUser.UserID;

            if(_InternationalApplication.Save() )
            {
                ctrlInternationalApplicationInfo1.InternationalApplicationID = _InternationalApplication.ApplicationID;
                return true;
            }
            else
            {
                MessageBox.Show("Failed to save international application info", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private bool _HandleIsActiveLicenseConstraint()
        {
            if(_LocalLicenseInfo.IsActive)
                return true;
            else
            {

                MessageBox.Show("The Local License is not active", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnIssue.Enabled = false;
                return false;
            }
        }

        private bool _HandleIsLicenseExpiredConstraint()
        {
            if(_LocalLicenseInfo.ExpirationDate.Date > DateTime.Today)
                return true;
            else
            {
                
                MessageBox.Show("The Local License has Expired", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
        }

        private bool _HandleIsPersonHasLocalLicenceInClassThree()
        {
            if(_LocalLicenseInfo.LicenseClassID == 3)
                { return true; }
            else
            {
                
                MessageBox.Show("Person doesn't have licence with class 3", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false; 
            }
        }
        private bool _HandelDoesDriverHasInternationalLicense()
        {
            _InternationalLicenseID = clsInternationalLicense.GetActiveInternationalLicenseIDByDriverID(_LocalLicenseInfo.DriverID);
            if (_InternationalLicenseID != -1)
            {
                
                llShowLicenseInfo.Enabled = false;
                MessageBox.Show($"Person already have international licence with ID={_InternationalLicenseID}", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return true;
            }
            else
            {
                return false;
            }
        }
        private void btnIssue_Click(object sender, EventArgs e)
        {

            if(MessageBox.Show("Are you sure you wnat to issue the license?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Information) != DialogResult.Yes)
                return;

            clsInternationalLicense InternationalLicense = new clsInternationalLicense();
            
            InternationalLicense.ApplicantPersonID = _LocalLicenseInfo.ApplicationInfo.ApplicantPersonID;
            InternationalLicense.ApplicationDate = DateTime.Now;
            InternationalLicense.ApplicationTypeID = (int)clsApplication.enApplicationType.NewInternationalLicense;
            InternationalLicense.ApplicationStatus = clsApplication.enApplicationStatus.Completed;
            InternationalLicense.LastStutusDate = DateTime.Now;
            InternationalLicense.PaidFees = Convert.ToDecimal(clsManageApplicationTypes.FindApplicationType((int)clsApplication.enApplicationType.NewInternationalLicense).ApplicationFees);
            InternationalLicense.CreatedByUserID = clsGlobalSettings.CurrentUser.UserID;

            InternationalLicense.DriverID = _LocalLicenseInfo.DriverID;
            InternationalLicense.IssuedUsingLocalLicenseID = _LocalLicenseInfo.LicenseID;
            InternationalLicense.IssueDate = DateTime.Now;
            InternationalLicense.ExpirationDate = DateTime.Now.AddYears(1);
            InternationalLicense.IsActive = true;
            InternationalLicense.CreatedByUserID = clsGlobalSettings.CurrentUser.UserID;
            /*InternationalLicense = new clsLicense();
            InternationalLicense.ApplicationID = _InternationalApplication.ApplicationID;
            InternationalLicense.DriverID = _LocalLicenseInfo.DriverID;
            InternationalLicense.LicenseClassID = _LocalLicenseInfo.LicenseClassID;
            InternationalLicense.IssueDate = DateTime.Now;
            InternationalLicense.ExpirationDate = DateTime.Now.AddYears(1);
            InternationalLicense.PaidFees = _LocalLicenseInfo.PaidFees;
            InternationalLicense.IsActive = true;
            InternationalLicense.IssueReason = clsLicense.enIssueReason.FirstTime;
            InternationalLicense.CreatedByUserID = clsGlobalSettings.CurrentUser.UserID;*/

            if (InternationalLicense.Save())
            {
                _InternationalLicenseID = InternationalLicense.InternationalLicenseID;
                ctrlDriverLicenseInfoWithFilter1.FilterEnabled =false;
                btnIssue.Enabled = false;
                llShowLicenseInfo.Enabled = true;
                ctrlInternationalApplicationInfo1.InternationalApplicationID = InternationalLicense.ApplicationID;
                ctrlInternationalApplicationInfo1.InternationalLicenseID = InternationalLicense.InternationalLicenseID;
                MessageBox.Show($"International License Issued Successfully with ID={InternationalLicense.InternationalLicenseID}", "License Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("International License Is Not Issued", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }


        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            
            frmShowLicenseHistory frm = new frmShowLicenseHistory(_LocalLicenseInfo.DriverInfo.PersonID);
            frm.ShowDialog();

        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmInternationalDriverInfo frm = new frmInternationalDriverInfo(_InternationalLicenseID);
            frm.ShowDialog();
        }

        private void frmNewInternationalLicenseApplication_Shown(object sender, EventArgs e)
        {
            ctrlDriverLicenseInfoWithFilter1.FilterFocus();
        }
    }
}
