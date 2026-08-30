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
using static DVLD_BusinessLayer.clsTestType;

namespace DVLD_PresentationLayer.Tests
{
    public partial class ctrlScheduleTest : UserControl
    {
        public enum enMode { AddNew = 1, Update = 2 }
        private enMode _Mode = enMode.AddNew;

        public enum enCreationMode { FirstTimeSchedule=1, RetakeTestSchedule=2 }
        public enCreationMode CreationMode = enCreationMode.FirstTimeSchedule;

        private int _TestAppointmentID = -1;
        private clsTestAppointment _TestAppointment;

        private int _LocalDrivingLicenseApplicationID;
        private clsLocalDrivingLicenseApplication _LocalDrivingLicenseApplication;

        private clsTestType.enTestType _TestTypeID;
        private clsApplication _RetakeTestApplicationInfo;

     
        private int _NumberOfTriles = 0;


        public ctrlScheduleTest()
        {
            InitializeComponent();
            lblMessage.Visible = false;
            
        }

        public clsTestType.enTestType TestTypeID 
        {
            get
            {
                return _TestTypeID;
            }
            set
            {
                _TestTypeID = value;

                switch(_TestTypeID)
                {
                    case clsTestType.enTestType.VisionTest:
                        {
                            pbScheduleTest.Image = Properties.Resources.Vision_512;
                            gbScheduleTest.Text = "Vision Test";
                            break;
                        }
                    case clsTestType.enTestType.WrittenTest:
                        {
                            pbScheduleTest.Image = Properties.Resources.Written_Test_512;
                            gbScheduleTest.Text = "Written Test";
                            break;
                        }
                    case clsTestType.enTestType.StreetTest:
                        {
                            pbScheduleTest.Image = Properties.Resources.Street_Test_32;
                            gbScheduleTest.Text = "Street Test";
                            break;
                        }
                }

              
            }

        }

        private void _ResetDefultValues()
        {
            lblDrivingLicenseApplicationID.Text = "[??]";
            lblLicenseClassName.Text = "[??]";
            lblFullName.Text = "[??]";
            lblTrials.Text = "[??]";
            dtpAppointmentDate.Text = DateTime.Now.ToShortDateString();
            lblFees.Text = "[$$$$]";
            lblRetakeTestFees.Text = "[$$$$]";
            lblTotalFees.Text = "[$$$$]";
            lblRetakeTestApplicationID.Text = "N/A";
            if (!_LocalDrivingLicenseApplication.GetLastTestPerTestType(_TestTypeID).TestResult)
            {
                lblMessage.Visible = true;
                return;
            }

        }

        public void LoadTestAppointmentInfo(int TestAppointmentID)
        {
            _TestAppointmentID = TestAppointmentID;
            _TestAppointment = clsTestAppointment.FindTestAppointmentByID(_TestAppointmentID);
            TestTypeID = _TestAppointment.TestType;
            if( _TestAppointment == null )
            {
                _ResetDefultValues();
                return;
            }

            gbScheduleTest.Text = clsTestType.FindTestType((clsTestType.enTestType)_TestAppointment.TestTypeID).TestTypeTitle;
            lblDrivingLicenseApplicationID.Text = _TestAppointment.LocalDrivingLicenseApplicationID.ToString();
            lblLicenseClassName.Text = _TestAppointment.LocalDrivingLicenseApplicationInfo.LicenseClass.ClassName;
            lblFullName.Text = _TestAppointment.LocalDrivingLicenseApplicationInfo.Application.ApplicantFullName;
            lblTrials.Text = _TestAppointment.LocalDrivingLicenseApplicationInfo.TotalTrialsPerTest((clsTestType.enTestType)_TestAppointment.TestTypeID).ToString();
            dtpAppointmentDate.Text = _TestAppointment.AppointmentDate.ToShortDateString();
            lblFees.Text = _TestAppointment.PaidFees.ToString();
        }

        public void LoadTestAppointmentInfoInfo(int LDLAppID, int AppointmentID=-1)
        {
            _LocalDrivingLicenseApplicationID = LDLAppID;
            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindLocalDrivingLicenseApplicationByID(LDLAppID);

            _TestAppointmentID = AppointmentID;
            _TestAppointment = clsTestAppointment.FindTestAppointmentByID(AppointmentID);


            if(_LocalDrivingLicenseApplication ==  null)
            {
                MessageBox.Show("Error Local driving license application is not found","Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnSave.Enabled = false;
                return;
            }

            if (_TestAppointment == null)
                _Mode = enMode.AddNew;
            else
                _Mode = enMode.Update;

            if(_LocalDrivingLicenseApplication.DoesAttendTestType(TestTypeID))
                CreationMode = enCreationMode.RetakeTestSchedule;
            else
                CreationMode = enCreationMode.FirstTimeSchedule;


            if(CreationMode == enCreationMode.RetakeTestSchedule)
            {
                lblRetakeTestFees.Text = clsManageApplicationTypes.FindApplicationType((int)clsApplication.enApplicationType.RetakeTest).ApplicationFees.ToString();
                lblTitle.Text = "Retake test application";
                gbRetakeTestInfo.Enabled = true;
                lblRetakeTestApplicationID.Text = "0";
                _RetakeTestApplicationInfo = new clsApplication();
            }
            else
            {
                lblTitle.Text = "Schedule Test";
                gbRetakeTestInfo.Enabled = false;
                lblRetakeTestApplicationID.Text = "N/A";

            }

            TestTypeID = _TestTypeID;
            lblDrivingLicenseApplicationID.Text = _LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID.ToString();
            lblLicenseClassName.Text = _LocalDrivingLicenseApplication.LicenseClass.ClassName;
            lblFullName.Text = _LocalDrivingLicenseApplication.Application.ApplicantFullName;
            lblTrials.Text = _LocalDrivingLicenseApplication.TotalTrialsPerTest(TestTypeID).ToString();

            if (_Mode == enMode.AddNew)
            {
                _TestAppointment = new clsTestAppointment();
                lblFees.Text = clsTestType.FindTestType(TestTypeID).TestTypeFees.ToString();
                dtpAppointmentDate.MinDate = DateTime.Now;
            }
            else
            {

                if (!_LoadTestAppointmentData())
                    return;
            }


            lblTotalFees.Text = (Convert.ToSingle(lblFees.Text) + Convert.ToSingle(lblRetakeTestFees.Text)).ToString();

            if (!_HandleActiveTestAppointmentConstraint())
                return;

            if (!_HandleAppointmentLockedConstraint())
                return;
            if(!_HandlePreviousTestConstraint()) 
                return;

        }

        private bool _HandleActiveTestAppointmentConstraint()
        {
            if(_Mode == enMode.AddNew && _LocalDrivingLicenseApplication.IsThereIsAnActiveScheduleTest((int)TestTypeID))
            {
                lblMessage.Text = "Person already have an active appointment";
                dtpAppointmentDate.Enabled = false;
                btnSave.Enabled = false;
                return false;
            }
            else
            {
                lblMessage.Visible = false;
                dtpAppointmentDate.Enabled = true;
                btnSave.Enabled = true;
                return true;
            }
        }
        private bool _HandleAppointmentLockedConstraint()
        {
            if(_TestAppointment.IsLocked)
            {
                lblMessage.Visible = true;
                lblMessage.Text = "Person already sat for the test, appointment is locked.";
                dtpAppointmentDate.Enabled = false;
                btnSave.Enabled = false;
                return false;
            }
            else
            {
                lblMessage.Visible = false;
                dtpAppointmentDate.Enabled = true;
                btnSave.Enabled = true;
                return true;
            }
        }
        private bool _HandlePreviousTestConstraint()
        {
            if(!_LocalDrivingLicenseApplication.DoesPassPreviousTest(TestTypeID) && TestTypeID != enTestType.VisionTest)
            {
                lblMessage.Visible = true;
                lblMessage.Text = "You have to pass previous test first";
                dtpAppointmentDate.Enabled = false;
                btnSave.Enabled = false;
                return false;
            }
            else
            {

                lblMessage.Visible = false;
                dtpAppointmentDate.Enabled = true;
                btnSave.Enabled = true;
                return true;
            }
        }




        private bool _LoadTestAppointmentData()
        {

            if(_TestAppointment == null)
            {
                MessageBox.Show($"Error: No Appointment with id = {_TestAppointmentID}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnSave.Enabled = false;
                return false;
            }


            TestTypeID = (clsTestType.enTestType)_TestAppointment.TestTypeID;
            lblDrivingLicenseApplicationID.Text = _TestAppointment.LocalDrivingLicenseApplicationID.ToString();
            lblLicenseClassName.Text = _LocalDrivingLicenseApplication.LicenseClass.ClassName;
            lblFullName.Text = _LocalDrivingLicenseApplication.Application.ApplicantFullName;
            lblTrials.Text = _LocalDrivingLicenseApplication.TotalTrialsPerTest(TestTypeID).ToString();

            if (DateTime.Compare(DateTime.Now, _TestAppointment.AppointmentDate) < 0)
                dtpAppointmentDate.MinDate = DateTime.Now;
            else
                dtpAppointmentDate.MinDate = _TestAppointment.AppointmentDate;


            dtpAppointmentDate.Value = _TestAppointment.AppointmentDate;
            lblFees.Text = _TestAppointment.PaidFees.ToString();

            if(_TestAppointment.RetakeTestApplicationID == -1)
            {
                lblRetakeTestFees.Text = "0";
                lblRetakeTestApplicationID.Text = "N/A";
            }
            else
            {
                lblRetakeTestFees.Text = _TestAppointment.RetakeTestAppInfo.PaidFees.ToString();
                lblRetakeTestApplicationID.Text = _TestAppointment.RetakeTestApplicationID.ToString();
                lblTitle.Text = "Schedule Retake Test";
                gbRetakeTestInfo.Enabled = true;
            }

                btnSave.Enabled = true;
            return true;
            

            

            
            /*lblTotalFees.Text = (clsTestType.FindTestType(_TestTypeID).TestTypeFees).ToString();
            if (_NumberOfTriles > 0)
            {
                _RetakeTestApplicationInfo = new clsApplication();
                _RetakeTestApplicationInfo.ApplicantPersonID = _LocalDrivingLicenseApplication.Application.ApplicantPersonID;
                _RetakeTestApplicationInfo.ApplicationDate = DateTime.Now;
                _RetakeTestApplicationInfo.ApplicationTypeID = (int)clsApplication.enApplicationType.RetakeTest;
                _RetakeTestApplicationInfo.ApplicationStatus = clsApplication.enApplicationStatus.New;
                _RetakeTestApplicationInfo.PaidFees = Convert.ToDecimal(clsManageApplicationTypes.FindApplicationType((int)clsApplication.enApplicationType.RetakeTest).ApplicationFees);
                _RetakeTestApplicationInfo.CreatedByUserID = clsGlobalSettings.CurrentUser.UserID;
                lblRetakeTestFees.Text = _RetakeTestApplicationInfo.PaidFees.ToString();
                lblTotalFees.Text = (_RetakeTestApplicationInfo.PaidFees + (decimal)clsTestType.FindTestType(_TestTypeID).TestTypeFees).ToString();
                lblRetakeTestApplicationID.Text = "N/A";
            }  */              
            
        }

        private bool _HandleRetakeApplication()
        {
            if (_Mode == enMode.AddNew && CreationMode == enCreationMode.RetakeTestSchedule)
            {

                _RetakeTestApplicationInfo.ApplicantPersonID = _LocalDrivingLicenseApplication.Application.ApplicantPersonID;
                _RetakeTestApplicationInfo.ApplicationDate = DateTime.Now;
                _RetakeTestApplicationInfo.ApplicationTypeID = (int)clsApplication.enApplicationType.RetakeTest;
                _RetakeTestApplicationInfo.ApplicationStatus = clsApplication.enApplicationStatus.Completed;
                _RetakeTestApplicationInfo.PaidFees = Convert.ToDecimal(clsManageApplicationTypes.FindApplicationType((int)clsApplication.enApplicationType.RetakeTest).ApplicationFees);
                _RetakeTestApplicationInfo.LastStutusDate = DateTime.Now;
                _RetakeTestApplicationInfo.CreatedByUserID = clsGlobalSettings.CurrentUser.UserID;

                if (_RetakeTestApplicationInfo.Save())
                {
                    lblRetakeTestApplicationID.Text = _RetakeTestApplicationInfo.ApplicationID.ToString();
                    _TestAppointment.RetakeTestApplicationID = _RetakeTestApplicationInfo.ApplicationID;
                    return true;
                }
                else
                {
                    MessageBox.Show("Failed to save retake application info", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;

                }
            }

            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
             _TestAppointment.TestTypeID = (int)_TestTypeID;
            _TestAppointment.LocalDrivingLicenseApplicationID = _LocalDrivingLicenseApplicationID;
            _TestAppointment.AppointmentDate = dtpAppointmentDate.Value;
            _TestAppointment.PaidFees = clsTestType.FindTestType(_TestTypeID).TestTypeFees;
            _TestAppointment.CreatedByUserID = clsGlobalSettings.CurrentUser.UserID;
            _TestAppointment.IsLocked = false;

            if (!_HandleRetakeApplication())
                return;

            if (_TestAppointment.Save())
            {
                MessageBox.Show("Data Saved Successfully", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _Mode = enMode.Update;
                btnSave.Enabled = false;
            }
            else
            {
                MessageBox.Show("Data Saved Failed", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
            }
        }
    }
}
