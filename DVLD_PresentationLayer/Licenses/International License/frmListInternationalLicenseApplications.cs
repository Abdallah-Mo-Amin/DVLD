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
    public partial class frmListInternationalLicenseApplications : Form
    {
        public frmListInternationalLicenseApplications()
        {
            InitializeComponent();
        }

        DataView dvInternationalLicenses = new DataView();
        private void frmListInternationalLicenseApplications_Load(object sender, EventArgs e)
        {
            DataTable dt = clsInternationalLicense.GetAllInternationalLicenses();
            dvInternationalLicenses = dt.DefaultView;
            dgvInternationalLicenseApplications.DataSource = dvInternationalLicenses;
            lblRecordCount.Text = $"#Records: {dgvInternationalLicenseApplications.RowCount}";

            cbFilter.Items.Add("None");
            cbFilter.Items.Add("Int.License ID");
            cbFilter.Items.Add("Appliaction ID");
            cbFilter.Items.Add("Driver ID");
            cbFilter.Items.Add("Local License ID");

            cbFilter.SelectedIndex = 0;

        }

        private void btnAddNewInternationalDrivingLicenseApplication_Click(object sender, EventArgs e)
        {
            frmNewInternationalLicenseApplication frm = new frmNewInternationalLicenseApplication();
            frm.ShowDialog();
            frmListInternationalLicenseApplications_Load(null, null);
        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterValue.Text = "";
            dvInternationalLicenses.RowFilter = "";

            if (cbFilter.SelectedIndex == 0)
            {
                txtFilterValue.Visible = false;
            }
            else
            {
                txtFilterValue.Visible = true;
                txtFilterValue.Focus();
            }

        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            if(txtFilterValue.Text == "")
            {
                dvInternationalLicenses.RowFilter = "";
                lblRecordCount.Text = $"#Records: {dgvInternationalLicenseApplications.RowCount}";
                return;
            }

            switch(cbFilter.SelectedItem)
            {
                case "Int.License ID":
                    dvInternationalLicenses.RowFilter = $"InternationalLicenseID = {Convert.ToInt32(txtFilterValue.Text)}";
                    break;
                case "Appliaction ID":
                    dvInternationalLicenses.RowFilter = $"ApplicationID = {Convert.ToInt32(txtFilterValue.Text)}";
                    break;
                case "Driver ID":
                    dvInternationalLicenses.RowFilter = $"DriverID = {Convert.ToInt32(txtFilterValue.Text)}";
                    break;
                case "Local License ID":
                    dvInternationalLicenses.RowFilter = $"IssuedUsingLocalLicenseID = {Convert.ToInt32(txtFilterValue.Text)}";
                    break;
                default:
                    dvInternationalLicenses.RowFilter = ""; 
                    break;

            }

            lblRecordCount.Text = $"#Records: {dgvInternationalLicenseApplications.RowCount}";
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true; // prevent character BEFORE it appears
        }

        private void showPersonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int InternationalLicenseID = (int)dgvInternationalLicenseApplications.CurrentRow.Cells[0].Value;
            clsInternationalLicense License = clsInternationalLicense.Find(InternationalLicenseID);
            frmPersonDetails frm = new frmPersonDetails(License.DriverInfo.PersonID);
            frm.ShowDialog();
        }

        private void showLicenseDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmInternationalDriverInfo frm = new frmInternationalDriverInfo((int)dgvInternationalLicenseApplications.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int InternationalLicenseID = (int)dgvInternationalLicenseApplications.CurrentRow.Cells[0].Value;
            clsInternationalLicense License = clsInternationalLicense.Find(InternationalLicenseID);
            frmShowLicenseHistory frm = new frmShowLicenseHistory(License.DriverInfo.PersonID);
            frm.ShowDialog();
        }
    }
}
