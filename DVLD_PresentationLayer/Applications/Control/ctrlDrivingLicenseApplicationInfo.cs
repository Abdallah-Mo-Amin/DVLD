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

namespace DVLD_PresentationLayer.Applications.Control
{
    public partial class ctrlDrivingLicenseApplicationInfo : UserControl
    {
        public enum enMode { AddNew=0, Update=1}
        private enMode _Mode = enMode.AddNew;

        private int _LicenseID = -1;
        private int _LocalDrivingLicenseApplicationID = -1;
        private clsLocalDrivingLicenseApplication _LocalDrivingLicenseApplication;

        public int LocalDrivingLicenseApplicationID
        {
            get { return _LocalDrivingLicenseApplicationID; }
        } 
        public ctrlDrivingLicenseApplicationInfo()
        {
            InitializeComponent();
            _Mode = enMode.AddNew; 
        }
        
        private void _SetDefultValues()
        {
            lblDrivingLicenseApplicationID.Text = "[????]";
            lblLicenseClassTitle.Text = "[????]";
            llShowLicenseInfo.Enabled = false;
            lblPassedTests.Text = "[????]";
            lblApplicationID.Text = "[????]";
            lblStatus.Text = "[????]";
            lblApplicationFees.Text = "[????]";
            lblApplicationType.Text = "[????]";
            lblApplicandFullName.Text = "[????]";
            lblApplicationDate.Text = "[????]";
            lblStatusDate.Text = "[????]";
            lblCreatedByUser.Text = "[????]";
            llViewPersonInfo.Enabled = false;

        }
        private void _LoadData()
        {
            int numberOfPassedTests = clsTest.NumberOfPassedTests(_LocalDrivingLicenseApplicationID);
            if (_LocalDrivingLicenseApplication != null )
            {
                _LicenseID = _LocalDrivingLicenseApplication.GetActiveLicenseID();
                lblDrivingLicenseApplicationID.Text = _LocalDrivingLicenseApplicationID.ToString();
                lblLicenseClassTitle.Text = _LocalDrivingLicenseApplication.LicenseClass.ClassName;
                llShowLicenseInfo.Enabled = (_LicenseID != -1);
                lblPassedTests.Text = numberOfPassedTests.ToString() + "/3" ;
                lblApplicationID.Text = _LocalDrivingLicenseApplication.ApplicationID.ToString();
                lblStatus.Text = _LocalDrivingLicenseApplication.Application.StutusText;
                lblApplicationFees.Text = _LocalDrivingLicenseApplication.Application.PaidFees.ToString();
                lblApplicationType.Text = _LocalDrivingLicenseApplication.Application.ApplicationType.ApplicationTypeTitle;
                lblApplicandFullName.Text = _LocalDrivingLicenseApplication.Application.PersonInfo.FullName();
                lblApplicationDate.Text = _LocalDrivingLicenseApplication.Application.ApplicationDate.ToShortDateString();
                lblStatusDate.Text = _LocalDrivingLicenseApplication.Application.LastStutusDate.ToShortDateString();
                lblCreatedByUser.Text = _LocalDrivingLicenseApplication.Application.CreatedByUser.UserName;
                llViewPersonInfo.Enabled = true;
                return;
            }
            MessageBox.Show($"Local Driving License Application id {_LocalDrivingLicenseApplicationID} is not found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);


        }
        private void ctrlDrivingLicenseApplicationInfo_Load(object sender, EventArgs e)
        {
            _SetDefultValues();
        }

        private void llViewPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmPersonDetails frm = new frmPersonDetails(_LocalDrivingLicenseApplication.Application.PersonInfo.ID);
            frm.ShowDialog();
        }
        
        public void LoadApplicationInfoByLocalDrivingAppID(int LocalDrivingLicenseApplicationID)
        {
            _LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindLocalDrivingLicenseApplicationByID(_LocalDrivingLicenseApplicationID);
            _Mode = enMode.Update;
            _LoadData();
        }

        public void LoadApplicatoinInfoByApplicationID(int ApplicationID)
        {
            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindLocalDrivingLicenseApplicationByID(ApplicationID);
            _LocalDrivingLicenseApplicationID = _LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID;
            _Mode = enMode.Update;
            _LoadData();
            
        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowLicenseInfo frm = new frmShowLicenseInfo(_LicenseID);
            frm.ShowDialog();

        }
    }
}
