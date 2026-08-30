using DVLD_BusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_PresentationLayer.Applications
{
    public partial class frmAddUpdateLocalDrivingLicenseApplication : Form
    {
        private int _LocalDrivingLincenseApplicationID = -1;
        private int _SelectedPersonID = -1;
        private clsLocalDrivingLicenseApplication _LocalDrivingLicenseApplication;
        enum enMode { AddNew = 0, Update = 1 }
        private enMode _Mode = enMode.AddNew;
        public frmAddUpdateLocalDrivingLicenseApplication()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
        }
        public frmAddUpdateLocalDrivingLicenseApplication(int LocalDrivingLincenseApplicationID)
        {
            InitializeComponent();
            _LocalDrivingLincenseApplicationID = LocalDrivingLincenseApplicationID;
            _Mode = enMode.Update;

        }

        private void _FillLicenseClassesInComboBox()
        {
            DataTable dt = clsLicenseClass.ListAllLicenseClasses();
            foreach(DataRow row in dt.Rows)
            {
                cbLicenseClass.Items.Add(row["ClassName"].ToString());
            }


        }
        private void _ResetDefultValues()
        {
            _FillLicenseClassesInComboBox();

            if(_Mode == enMode.AddNew)
            {
                this.Text = "New Local Driving License Application";
                lblTitle.Text = "New Local Driving License Application";
                _LocalDrivingLicenseApplication = new clsLocalDrivingLicenseApplication();
                lblDLApplicationID.Text = "[????]";
                btnSave.Enabled = false;
                tpApplicationInfo.Enabled = false;
                cbLicenseClass.SelectedItem = "Class 3 - Ordinary driving license";
                lblApplicationDate.Text = DateTime.Now.ToString();
                lblCreatedBy.Text = clsGlobalSettings.CurrentUser.UserName.ToString();
                lblApplicationFees.Text = clsManageApplicationTypes.FindApplicationType((int)clsApplication.enApplicationType.NewDrivingLicense).ApplicationFees.ToString();
                //lblApplicationFees.Text = clsManageApplicationTypes.FindApplicationTypeByTitle("New Local Driving License Service").ApplicationFees.ToString();
                return;
            }
            else
            {
                this.Text = "Update Local Driving License Application";
                lblTitle.Text = "Update Local Driving License Application";
                tpApplicationInfo.Enabled = true;
                btnSave.Enabled = true;
            }

        }

        private void _LoadData()
        {
            ctrlPersonInfoWithFilter1.FilterEnabled = false;
            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindLocalDrivingLicenseApplicationByID(_LocalDrivingLincenseApplicationID);

            if(_LocalDrivingLicenseApplication == null)
            {
                MessageBox.Show($"Local Driving License Application with id = {_LocalDrivingLincenseApplicationID} not found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }
            ctrlPersonInfoWithFilter1.LoadPersonInfo(_LocalDrivingLicenseApplication.Application.ApplicantPersonID);
            _SelectedPersonID = ctrlPersonInfoWithFilter1.PersonID;
            lblDLApplicationID.Text = _LocalDrivingLincenseApplicationID.ToString();
            lblApplicationDate.Text = _LocalDrivingLicenseApplication.Application.ApplicationDate.ToShortDateString();
            lblApplicationFees.Text = _LocalDrivingLicenseApplication.Application.PaidFees.ToString();
            lblCreatedBy.Text = _LocalDrivingLicenseApplication.Application.CreatedByUser.UserName;
            cbLicenseClass.SelectedIndex = cbLicenseClass.FindString(_LocalDrivingLicenseApplication.LicenseClass.ClassName);
            

        }
        private void frmAddUpdateLocalDrivingLicenseApplication_Load(object sender, EventArgs e)
        {
            _ResetDefultValues();

            if(_Mode == enMode.Update) 
                _LoadData();

        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (_SelectedPersonID <= 0)
            {
                btnSave.Enabled = false;
                MessageBox.Show("No Person Selected Please Select a Person.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                
                tpApplicationInfo.Enabled = true;
                tcNewLocalDrivingLicenseApplication.SelectedTab = tcNewLocalDrivingLicenseApplication.TabPages["tpApplicationInfo"];
                btnSave.Enabled = true;

            }
        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            
            _LocalDrivingLicenseApplication.Application.ApplicantPersonID = ctrlPersonInfoWithFilter1.PersonID;
            _LocalDrivingLicenseApplication.Application.ApplicationDate = DateTime.Now;
            _LocalDrivingLicenseApplication.Application.ApplicationTypeID = clsManageApplicationTypes.FindApplicationTypeByTitle("New Local Driving License Service").ApplicationTypeID;
            _LocalDrivingLicenseApplication.Application.ApplicationStatus = clsApplication.enApplicationStatus.New;
            _LocalDrivingLicenseApplication.Application.LastStutusDate = DateTime.Now;
            _LocalDrivingLicenseApplication.Application.PaidFees = Convert.ToDecimal(lblApplicationFees.Text.ToString());
            _LocalDrivingLicenseApplication.Application.CreatedByUserID = clsGlobalSettings.CurrentUser.UserID;
            _LocalDrivingLicenseApplication.LicenseClassID = clsLicenseClass.FindLicenseClassByName(cbLicenseClass.Text.ToString()).LicenseClassID;

            int ActiveApplicationID = clsApplication.GetActiveApplicationIDForLicenseClass(_SelectedPersonID, clsApplication.enApplicationType.NewDrivingLicense, _LocalDrivingLicenseApplication.LicenseClassID);

            if(ActiveApplicationID != -1)
            {
                MessageBox.Show($"Selected person already has active application on license class id = {_LocalDrivingLicenseApplication.LicenseClassID}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cbLicenseClass.Focus();
                return;
            }

            if(clsLicense.GetActiveLicenseIDByPersonID(_SelectedPersonID, _LocalDrivingLicenseApplication.LicenseClassID) != -1)
            {
                MessageBox.Show("Person already has a license with the same applied driving class, chooes a different driving class", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cbLicenseClass.Focus();
                return;
            }

            if(_LocalDrivingLicenseApplication.Application.Save())
            {
                _LocalDrivingLicenseApplication.ApplicationID = _LocalDrivingLicenseApplication.Application.ApplicationID;

                if(_LocalDrivingLicenseApplication.Save())
                {
                    lblDLApplicationID.Text = _LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID.ToString();
                    _Mode = enMode.Update;
                    lblTitle.Text = "Update Local Driving License Application";
                    MessageBox.Show("Application Saved Successfully", "Confirm", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Application is not Saved", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                }
            }
            else
            {
                MessageBox.Show("Failed to save application Data", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            //MessageBox.Show($"{this.Name} Close", "Confirm", MessageBoxButtons.OK, MessageBoxIcon.Error);
            this.Close();
        }

        private void ctrlPersonInfoWithFilter1_OnPersonSelected(int obj)
        {
            _SelectedPersonID = obj;
        }

        private void frmAddUpdateLocalDrivingLicenseApplication_Activated(object sender, EventArgs e)
        {
            ctrlPersonInfoWithFilter1.FilterFocus();
        }
    }
}
