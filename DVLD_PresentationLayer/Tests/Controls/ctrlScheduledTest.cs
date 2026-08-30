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

namespace DVLD_PresentationLayer.Tests
{
    public partial class ctrlScheduledTest : UserControl
    {
        public ctrlScheduledTest()
        {
            InitializeComponent();
        }

        private int _TestID = -1;

        public int TestID
        {
            get
            {
                return _TestID;
            }
        }
        public clsTestAppointment TestAppointmentInfo
        {
            get
            {
                return _TestAppointmentInfo;
            }
        }

        private clsTestType.enTestType _TestTypeID = clsTestType.enTestType.VisionTest;
        public clsTestType.enTestType TestTypeID
        {
            get
            {
                return _TestTypeID;
            }
            set
            {
                _TestTypeID = value;

                switch (_TestTypeID)
                {
                    case clsTestType.enTestType.VisionTest:
                        {
                            pbScheduledTest.Image = Properties.Resources.Vision_512;
                            break;
                        }
                    case clsTestType.enTestType.WrittenTest:
                        {
                            pbScheduledTest.Image = Properties.Resources.Written_Test_512;
                            break;
                        }
                    case clsTestType.enTestType.StreetTest:
                        {
                            pbScheduledTest.Image = Properties.Resources.Street_Test_32;
                            break;
                        }
                }


            }
        }

        private clsTestAppointment _TestAppointmentInfo;
        public void LoadTestAppointmentInfo(int TestAppointmentID)
        {
            _TestAppointmentInfo = clsTestAppointment.FindTestAppointmentByID(TestAppointmentID);

            if( _TestAppointmentInfo != null )
            {
                _TestID = _TestAppointmentInfo.TestID;

                TestTypeID = _TestAppointmentInfo.TestType;
                lblDrivingLicenseApplicationID.Text = _TestAppointmentInfo.LocalDrivingLicenseApplicationID.ToString();
                lblLicenseClassName.Text = _TestAppointmentInfo.LocalDrivingLicenseApplicationInfo.LicenseClass.ClassName;
                lblFullName.Text = _TestAppointmentInfo.LocalDrivingLicenseApplicationInfo.Application.ApplicantFullName;
                lblTrials.Text = _TestAppointmentInfo.LocalDrivingLicenseApplicationInfo.TotalTrialsPerTest(_TestAppointmentInfo.TestType).ToString();
                lblTestAppointmetDate.Text= _TestAppointmentInfo.AppointmentDate.ToShortDateString();
                lblFees.Text = _TestAppointmentInfo.PaidFees.ToString();
            }
            else
            {
                MessageBox.Show($"There is test appointment with id = {_TestAppointmentInfo.TestAppointmentID}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

        }

    }
}
