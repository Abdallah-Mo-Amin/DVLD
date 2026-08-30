using DVLD_BusinessLayer;
using DVLD_PresentationLayer.Properties;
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
    public partial class frmTestAppointment : Form
    {
        private int _LocalDrivingLicenseApplicationID = -1;
        private clsTestType.enTestType _TestType;

        public frmTestAppointment(int LocalDrivingLicenseApplicationID)
        {
            InitializeComponent();
            _LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
            int NumberOfPassedTests = clsTest.NumberOfPassedTests(_LocalDrivingLicenseApplicationID);
            if (NumberOfPassedTests == 0)
            {
                _TestType = clsTestType.enTestType.VisionTest;
                this.Text = "Vision Test Appointment";
                lblTitle.Text = "Vision Test Appointment";
                pbTestAppointment.Image = Resources.Vision_512;

            }
            else if (NumberOfPassedTests == 1)
            {
                _TestType = clsTestType.enTestType.WrittenTest;
                this.Text = "Wrriten Test Appointment";
                lblTitle.Text = "Wrriten Test Appointment";
                pbTestAppointment.Image = Resources.Written_Test_512;
            }
            else if (NumberOfPassedTests == 2)
            {
                _TestType = clsTestType.enTestType.StreetTest;
                this.Text = "Street Test Appointment";
                lblTitle.Text = "Street Test Appointment";
                pbTestAppointment.Image = Resources.Street_Test_32;

            }
        }
        private void _SetDefultValues()
        {
            dgvTestAppointment.DataSource = clsTestAppointment.GetTestAppointmentData(_LocalDrivingLicenseApplicationID, _TestType);
            lblRecordCount.Text = $"#Records: {dgvTestAppointment.RowCount}";
        }
        private void frmTestAppointment_Load(object sender, EventArgs e)
        {
            _SetDefultValues();
            ctrlDrivingLicenseApplicationInfo1.LoadApplicationInfoByLocalDrivingAppID(_LocalDrivingLicenseApplicationID);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAddNewAppointment_Click(object sender, EventArgs e)
        {
            if (clsLocalDrivingLicenseApplication.IsThereIsAnActiveScheduleTest(_LocalDrivingLicenseApplicationID, (int)_TestType))
            {
                MessageBox.Show("Person Already have an active appointment for this test, you cann't add new appointment", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            clsTest LastTest = clsTest.GetLastTestPerTestType(_LocalDrivingLicenseApplicationID, _TestType);

            if (LastTest == null)
            {
                frmScheduleTest frm = new frmScheduleTest(_LocalDrivingLicenseApplicationID, _TestType);
                frm.ShowDialog();
                frmTestAppointment_Load(null, null);
                return;
            }

            if(LastTest.TestResult == true)
            {
                MessageBox.Show("Person Already passed this test before, you can only retake failed test", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }

            frmScheduleTest frm2 = new frmScheduleTest(LastTest.TestAppointmentInfo.LocalDrivingLicenseApplicationID, _TestType);
            frm2.ShowDialog();
            frmTestAppointment_Load(null, null);

            /*if(clsLocalDrivingLicenseApplication.DoesPassTestType(_LocalDrivingLicenseApplicationID, (int)_TestType))
            {

            }
            else
            {
                frmScheduleTest frm = new frmScheduleTest(_LocalDrivingLicenseApplicationID, _TestType);
                frm.ShowDialog();
                frmTestAppointment_Load(null, null);
            }
            */



        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmScheduleTest frm = new frmScheduleTest(_LocalDrivingLicenseApplicationID, _TestType, (int)dgvTestAppointment.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            frmTestAppointment_Load(null, null);

        }

        private void takeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {

            /*if((bool)dgvTestAppointment.CurrentRow.Cells[3].Value)
            {
                MessageBox.Show("Test Appointment is locked reshedule for another test", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }*/

            frmTakeTest frm = new frmTakeTest((int)dgvTestAppointment.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            frmTestAppointment_Load(null, null);
        }
    }
}
