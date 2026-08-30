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
    public partial class frmIssueDrivingLicenseForTheFirstTime : Form
    {
        private int _LocalDrivingLicenseApplicationID = -1;
        private clsLocalDrivingLicenseApplication _LocalDrivingLicenseApplicationInfo;
        public frmIssueDrivingLicenseForTheFirstTime(int LocalDrivingLicenseApplicationID)
        {
            InitializeComponent();
            _LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
        }

        private void frmIssueDrivingLicenseForTheFirstTime_Load(object sender, EventArgs e)
        {
            _LocalDrivingLicenseApplicationInfo = clsLocalDrivingLicenseApplication.FindLocalDrivingLicenseApplicationByID( _LocalDrivingLicenseApplicationID );
            if(_LocalDrivingLicenseApplicationInfo == null)
            {
                MessageBox.Show($"No Application with id={_LocalDrivingLicenseApplicationInfo.LocalDrivingLicenseApplicationID}", "Not Found", MessageBoxButtons.OK);
                this.Close();
                return;
            }


            if (!_LocalDrivingLicenseApplicationInfo.PassedAllTests())
            {

                MessageBox.Show($"Person should pass all tests first", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return; 
            }

            int LicenseID = _LocalDrivingLicenseApplicationInfo.GetActiveLicenseID();
            if( LicenseID != -1 )
            {
                MessageBox.Show($"Person Already has License before with license id={LicenseID}", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            ctrlDrivingLicenseApplicationInfo1.LoadApplicationInfoByLocalDrivingAppID(_LocalDrivingLicenseApplicationID);

        }

        private void btnIssue_Click(object sender, EventArgs e)
        {
            

            string Notes = txtNotes.Text.Trim();
            int CurrentUserID = clsGlobalSettings.CurrentUser.UserID;
            

            int LicenseID = _LocalDrivingLicenseApplicationInfo.IssueLicenseForTheFirstTime(Notes, CurrentUserID);

            if(LicenseID != -1)
            {
                MessageBox.Show($"License Issued Successfully With License ID = {LicenseID}", "Succeeded", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show($"License Issued Failed License ID = {LicenseID}", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            btnIssue.Enabled = false;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
