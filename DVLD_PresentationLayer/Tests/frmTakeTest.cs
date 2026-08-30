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
    public partial class frmTakeTest : Form
    {
        private int _TestAppointmentID = -1;
        private clsTest _Test;
        public frmTakeTest(int TestAppointmentID)
        {
            InitializeComponent();
            _TestAppointmentID = TestAppointmentID;
        }
        private void frmTakeTest_Load(object sender, EventArgs e)
        {
            ctrlScheduledTest1.LoadTestAppointmentInfo(_TestAppointmentID);

            if(ctrlScheduledTest1.TestAppointmentInfo == null)
            {
                MessageBox.Show($"There is no test appointment with id = {_TestAppointmentID}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnSave.Enabled = false;
                return;
            }

            int TestID = ctrlScheduledTest1.TestID;
            if (TestID != -1)
            {
                _Test = clsTest.FindTestInfoByID(TestID);
                if(_Test.TestResult == true)
                    rbPass.Checked = true;
                else
                    rbFail.Checked = true;


                txtNotes.Text = _Test.Notes;
                rbPass.Enabled = false;
                rbFail.Enabled = false;
                txtNotes.Enabled = false;
                lblMessage.Visible = true;
                btnSave.Enabled = false;
                return;

            }

            if(ctrlScheduledTest1.TestAppointmentInfo.IsLocked)
            {
                MessageBox.Show($"Appointment is locked", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnSave.Enabled = false;
                return;
            }

            _Test = new clsTest();

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _Test.TestAppointmentID = _TestAppointmentID;
            _Test.TestResult = (rbPass.Checked ? true : false);
            _Test.Notes = txtNotes.Text.Trim();
            _Test.CreatedByUserID = clsGlobalSettings.CurrentUser.UserID;
            


            if(MessageBox.Show("Are You Sure You Want To Save The Result","Confirm", MessageBoxButtons.OK, MessageBoxIcon.Exclamation) != DialogResult.OK) 
                return;

            //we locked the test appointment in the table tests in the AddNewTest function
            /*if(!clsTestAppointment.LockTestAppointment(_TestAppointmentID))
            {
                MessageBox.Show("Failed to lock test appointment", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }*/

            if(_Test.Save())
            {
                MessageBox.Show("Data Saved Successfully", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Test result is not saved successfully", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            btnSave.Enabled = false;

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
