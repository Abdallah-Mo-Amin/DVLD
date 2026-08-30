using DVLD_BusinessLayer;
using DVLD_PresentationLayer.Licenses;
using DVLD_PresentationLayer.Tests;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_PresentationLayer.Applications
{
    public partial class frmListLocalDrivingLicenseApplications : Form
    {
        public frmListLocalDrivingLicenseApplications()
        {
            InitializeComponent();
        }

        DataView dvLocalDrivingLicenseApplications = new DataView();
        
        private void _RefreshLocalDrivingLicenseApplicationsList()
        {
            DataTable dtLocalDrivingLicenseApplications = clsLocalDrivingLicenseApplication.GetAllLocalDrivingLicenseApplicationInfo();
            dvLocalDrivingLicenseApplications = dtLocalDrivingLicenseApplications.DefaultView;
            dgvLocalDrivingLicenseApplications.DataSource = dvLocalDrivingLicenseApplications;
            lblRecordCount.Text = "#Records: " + dgvLocalDrivingLicenseApplications.RowCount.ToString(); 
        }
        private void _LoadData()
        {
            _RefreshLocalDrivingLicenseApplicationsList();
            cbFilter.Items.Add("None");
            cbFilter.Items.Add("L.D.L.AppID");
            cbFilter.Items.Add("National No");
            cbFilter.Items.Add("Full Name");
            cbFilter.Items.Add("Stutus");
            cbFilter.SelectedIndex = 0;
            txtFilterValue.Visible = cbFilter.SelectedIndex != 0;
        }

        private void frmListLocalDrivingLicenseApplications_Load(object sender, EventArgs e)
        {
            _LoadData();
            if(dgvLocalDrivingLicenseApplications.RowCount > 0)
            {
                //dgvLocalDrivingLicenseApplications.Columns[0].HeaderText = "L.D.L.AppID";
            }


        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            dvLocalDrivingLicenseApplications.RowFilter = "";
            txtFilterValue.Text = "";
            
            if(cbFilter.SelectedItem == "None")
            {
                txtFilterValue.Visible = false;
                return;
            }

            txtFilterValue.Visible =true;
            txtFilterValue.Focus();

            
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            switch (cbFilter.Text)
            {
                case "L.D.L.AppID":
                    {
                        if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                            e.Handled = true; // prevent character BEFORE it appears

                        break;
                    }
            }
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            if (txtFilterValue.Text == "")
            {
                dvLocalDrivingLicenseApplications.RowFilter = "";
                return;
            }

            switch(cbFilter.Text)
            {
                case "L.D.L.AppID":
                    dvLocalDrivingLicenseApplications.RowFilter = $"LocalDrivingLicenseApplicationID = {int.Parse(txtFilterValue.Text)}";
                    break;
                case "National No":
                    dvLocalDrivingLicenseApplications.RowFilter = $"NationalNo LIKE '{txtFilterValue.Text.Trim()}%'";
                    break;
                case "Full Name":
                    dvLocalDrivingLicenseApplications.RowFilter = $"FullName LIKE '{txtFilterValue.Text.Trim()}%'";
                    break;
                case "Stutus":
                    dvLocalDrivingLicenseApplications.RowFilter = $"Stutus LIKE '{txtFilterValue.Text.Trim()}%'";
                    break;

            }
        }

        private void btnCloseListApplications_Click(object sender, EventArgs e)
        {
            //MessageBox.Show($"{this.Name} is Closeing", "Confirm", MessageBoxButtons.OK, MessageBoxIcon.Error);
            this.Close();
        }

        private void btnAddNewLocalDrivingLicenseApplication_Click(object sender, EventArgs e)
        {
            frmAddUpdateLocalDrivingLicenseApplication frm = new frmAddUpdateLocalDrivingLicenseApplication();
            frm.ShowDialog();

            frmListLocalDrivingLicenseApplications_Load(null, null);
        }

        private void frmListLocalDrivingLicenseApplications_FormClosing(object sender, FormClosingEventArgs e)
        {
            //System.Diagnostics.Debugger.Break();
            //MessageBox.Show($"Close Reason {e.CloseReason}");   
        }

        private void cancelApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure do you want to cancel this application", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Information) != DialogResult.OK)
                return;

            clsLocalDrivingLicenseApplication localDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindLocalDrivingLicenseApplicationByID((int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value);
            if(localDrivingLicenseApplication.Application.Cancel())
            {
                MessageBox.Show("Application Cancelled Successfully", "Confirm", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Application Cancelled Failed", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            _RefreshLocalDrivingLicenseApplicationsList();

        }

        private void cmsLocalDrivingLicenseApplication_Opening(object sender, CancelEventArgs e)
        {
            clsLocalDrivingLicenseApplication localDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindLocalDrivingLicenseApplicationByID((int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value);
            bool LicenseExist = localDrivingLicenseApplication.IsLicenseIssued();
            int NumOfPassedTests = clsTest.NumberOfPassedTests(localDrivingLicenseApplication.LocalDrivingLicenseApplicationID);

            cancelApplicationToolStripMenuItem.Enabled = (localDrivingLicenseApplication.Application.ApplicationStatus == clsApplication.enApplicationStatus.New);

            issueDrivingLicenToolStripMenuItem.Enabled = (NumOfPassedTests == 3) && !LicenseExist;

            bool PassedVisionTest = localDrivingLicenseApplication.DoesPassTestType((int)clsTestType.enTestType.VisionTest);
            bool PassedWrittenTest = localDrivingLicenseApplication.DoesPassTestType((int)clsTestType.enTestType.WrittenTest);
            bool PassedStreetTest = localDrivingLicenseApplication.DoesPassTestType((int)clsTestType.enTestType.StreetTest);

            sechduleTestToolStripMenuItem.Enabled = (!PassedVisionTest || !PassedWrittenTest || !PassedStreetTest) && (localDrivingLicenseApplication.Application.ApplicationStatus == clsApplication.enApplicationStatus.New);

            scheduleVisionTestToolStripMenuItem.Enabled = (!PassedVisionTest && !PassedWrittenTest && !PassedStreetTest);
            scheduleWrittenTestToolStripMenuItem.Enabled = (PassedVisionTest && !PassedWrittenTest && !PassedStreetTest);
            scheduleStreetTestToolStripMenuItem.Enabled = (PassedVisionTest && PassedWrittenTest && !PassedStreetTest);

            editApplicationToolStripMenuItem.Enabled = !LicenseExist && (localDrivingLicenseApplication.Application.ApplicationStatus == clsApplication.enApplicationStatus.New);
            deleteApplicationToolStripMenuItem.Enabled = NumOfPassedTests < 3;
            showLicenseToolStripMenuItem.Enabled = LicenseExist;
        }

        private void scheduleTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTestAppointment frm = new frmTestAppointment((int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            frmListLocalDrivingLicenseApplications_Load(null, null);
        }

        private void showApplicationDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowApplicationDetails frm = new frmShowApplicationDetails((int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }

        private void editApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateLocalDrivingLicenseApplication frm = new frmAddUpdateLocalDrivingLicenseApplication((int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            frmListLocalDrivingLicenseApplications_Load(null, null);
        }

        private void showLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LicenseID = clsLocalDrivingLicenseApplication.FindLocalDrivingLicenseApplicationByID((int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value).GetActiveLicenseID();
            frmShowLicenseInfo frm = new frmShowLicenseInfo(LicenseID);
            frm.ShowDialog();

        }

        private void deleteApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure do you want to delete this application", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) != DialogResult.OK)
                return;


            clsLocalDrivingLicenseApplication LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindLocalDrivingLicenseApplicationByID((int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value);
            if(LocalDrivingLicenseApplication != null )
            {

                if (LocalDrivingLicenseApplication.DeleteLocalDrivingLicenseApplication())
                {
                    MessageBox.Show("Application Deleted Successfully", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    frmListLocalDrivingLicenseApplications_Load(null, null);
                    return;
                }
                else
                {
                    MessageBox.Show("Application Deleted Failed Due Data connected to it", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Application Deleted Failed Due Data connected to it", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

        }

        private void issueDrivingLicenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmIssueDrivingLicenseForTheFirstTime frm = new frmIssueDrivingLicenseForTheFirstTime((int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            frmListLocalDrivingLicenseApplications_Load(null, null);
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PersonID = clsLocalDrivingLicenseApplication.FindLocalDrivingLicenseApplicationByID((int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value).Application.ApplicantPersonID;
            frmShowLicenseHistory frm = new frmShowLicenseHistory(PersonID);
            frm.ShowDialog();
        }
    }
}
