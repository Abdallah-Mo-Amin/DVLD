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
    public partial class frmListDetaindLicenses : Form
    {
        public frmListDetaindLicenses()
        {
            InitializeComponent();
        }

        private DataView dvDetainLiceseList = new DataView();
        private void _LoadData()
        {
            DataTable dt = clsDetainedLicense.GetAllDetainedLicensesList();
            dvDetainLiceseList = dt.DefaultView;
            dgvDetainedLicenseList.DataSource = dvDetainLiceseList;

            cbFilter.Items.Add("None");
            cbFilter.Items.Add("Detain ID");
            cbFilter.Items.Add("Is Released");
            cbFilter.Items.Add("National No");
            cbFilter.Items.Add("Full Name");
            cbFilter.Items.Add("Release Application ID");
            cbFilter.SelectedIndex = 0;

            cbIsReleasedFilter.Items.Add("All");
            cbIsReleasedFilter.Items.Add("Released");
            cbIsReleasedFilter.Items.Add("Detained");
            cbIsReleasedFilter.SelectedIndex = 0;

            lblRecordCount.Text = "#Records: " + dgvDetainedLicenseList.RowCount.ToString();

        }

        private void frmListDetaindLicenses_Load(object sender, EventArgs e)
        {
            _LoadData();

            if(dgvDetainedLicenseList.RowCount > 0 )
            {
                dgvDetainedLicenseList.Columns[0].HeaderText = "Detain ID";
                dgvDetainedLicenseList.Columns[1].HeaderText = "License ID";
                dgvDetainedLicenseList.Columns[2].HeaderText = "D.Date";
                dgvDetainedLicenseList.Columns[3].HeaderText = "Is Released";
                dgvDetainedLicenseList.Columns[4].HeaderText = "Fine Fees";
                dgvDetainedLicenseList.Columns[5].HeaderText = "Release Date";
                dgvDetainedLicenseList.Columns[6].HeaderText = "N.No";
                dgvDetainedLicenseList.Columns[7].HeaderText = "Full Name";
                dgvDetainedLicenseList.Columns[8].HeaderText = "Release App.ID";
            }

        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            dvDetainLiceseList.RowFilter = "";
            txtFilterValue.Text = "";

            if (cbFilter.SelectedItem == "None")
            {
                txtFilterValue.Visible = false;
                cbIsReleasedFilter.Visible = false;
                return;
            }

            if(cbFilter.SelectedItem == "Is Released")
            {
                cbIsReleasedFilter.SelectedIndex = 0;
                txtFilterValue.Visible = false;
                cbIsReleasedFilter.Visible = true;
                return;
            }

            cbIsReleasedFilter.Visible = false;
            txtFilterValue.Visible = true;
            txtFilterValue.Focus();
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            if (txtFilterValue.Text == "")
            {
                dvDetainLiceseList.RowFilter = "";
                lblRecordCount.Text = "#Records: " + dgvDetainedLicenseList.RowCount.ToString();
                return;
            }

            switch (cbFilter.Text)
            {
                case "Detain ID":
                    dvDetainLiceseList.RowFilter = $"DetainID = {int.Parse(txtFilterValue.Text)}";
                    break;
                case "National No":
                    dvDetainLiceseList.RowFilter = $"NationalNo LIKE '{txtFilterValue.Text.Trim()}%'";
                    break;
                case "Full Name":
                    dvDetainLiceseList.RowFilter = $"FullName LIKE '{txtFilterValue.Text.Trim()}%'";
                    break;
                case "Release Application ID":
                    dvDetainLiceseList.RowFilter = $"ReleaseApplicationID = {txtFilterValue.Text.Trim()}";
                    break;
                

            }

            lblRecordCount.Text = "#Records: " + dgvDetainedLicenseList.RowCount.ToString();
        }

        private void btnDetain_Click(object sender, EventArgs e)
        {
            frmDetainLicense frm = new frmDetainLicense();
            frm.ShowDialog();
            frmListDetaindLicenses_Load(null, null);
        }

        private void btnRelease_Click(object sender, EventArgs e)
        {
            frmReleaseDetainedLicenses frm = new frmReleaseDetainedLicenses();
            frm.ShowDialog();
            frmListDetaindLicenses_Load(null, null);

        }

        private void showPersonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPersonDetails frm = new frmPersonDetails((string)dgvDetainedLicenseList.CurrentRow.Cells[6].Value);
            frm.ShowDialog();
        }

        private void showLicenseDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowLicenseInfo frm = new frmShowLicenseInfo((int)dgvDetainedLicenseList.CurrentRow.Cells[1].Value);
            frm.ShowDialog();
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int personID = clsPeople.FindPersonInfoByNationalNo((string)dgvDetainedLicenseList.CurrentRow.Cells[6].Value).ID;
            if(personID == -1)
            {
                MessageBox.Show("Person is not found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }    
            frmShowLicenseHistory frm = new frmShowLicenseHistory(personID);
            frm.ShowDialog();

        }

        private void cmsDetainedLicenses_Opening(object sender, CancelEventArgs e)
        {
            bool isRelesed = (bool)dgvDetainedLicenseList.CurrentRow.Cells[3].Value;

            releaseDetainedLicenseToolStripMenuItem.Enabled = !isRelesed;
        }

        private void releaseDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReleaseDetainedLicenses frm = new frmReleaseDetainedLicenses((int)dgvDetainedLicenseList.CurrentRow.Cells[1].Value);
            frm.ShowDialog();
            frmListDetaindLicenses_Load(null, null);
        }

        private void cbIsReleasedFilter_SelectedIndexChanged(object sender, EventArgs e)
        { 
            if(cbIsReleasedFilter.Text == "All")
                dvDetainLiceseList.RowFilter = "";
            else if (cbIsReleasedFilter.Text == "Released")
                dvDetainLiceseList.RowFilter = $"IsReleased = 1";
            else if(cbIsReleasedFilter.Text == "Detained")
                dvDetainLiceseList.RowFilter = $"IsReleased = 0";

            lblRecordCount.Text = "#Records: " + dgvDetainedLicenseList.RowCount.ToString();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
