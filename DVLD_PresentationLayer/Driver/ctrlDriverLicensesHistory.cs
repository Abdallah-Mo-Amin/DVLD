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

namespace DVLD_PresentationLayer.Driver
{
    public partial class ctrlDriverLicensesHistory : UserControl
    {
        public ctrlDriverLicensesHistory()
        {
            InitializeComponent();
        }

        private int _PersonID = -1;

        private clsDriver _Driver;

        DataTable _dtLocalLicense;
        DataTable _dtInternationalLicense;
        private void _LoadLocalLicenseInfo()
        {
            _dtLocalLicense = clsLicense.GetLocalLicensesByPersonID(_Driver.PersonID);
            dgvLocal.DataSource = _dtLocalLicense;
            lblLocalRecordCount.Text = $"#Records: {dgvLocal.RowCount}";
        }

        private void _LoadInternationalLicenseInfo()
        {
            //_dtInternationalLicense = clsLicense.GetInternationalLicensesByPersonID(_Driver.PersonID);
            _dtInternationalLicense = clsInternationalLicense.GetDriverInternationalLicenses(_Driver.DriverID);
            dgvInternational.DataSource = _dtInternationalLicense;
            lblInternationalRecordCount.Text = $"#Records: {dgvInternational.RowCount}";
        }

        public void LoadDriverLicense(int PersonID)
        {
            _PersonID = PersonID;
            _Driver = clsDriver.FindDriverByPersonID(PersonID);

            if( _Driver == null )
            {
                MessageBox.Show($"There is no driver linked with person id={PersonID}", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error );
                return;
            }

            _LoadLocalLicenseInfo();
            _LoadInternationalLicenseInfo();            
        }

        public void LoadDriverLicenseByDriverID(int DriverID)
        {
            _Driver = clsDriver.FindDriverInfoByID(DriverID);
            if( _Driver == null)
            {
                MessageBox.Show($"The Driver with ID={DriverID} is not found", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error );
                return;
            }

            _PersonID = _Driver.PersonID;
            _LoadLocalLicenseInfo();
            _LoadInternationalLicenseInfo();

        }

        public void Clear()
        {
            _dtInternationalLicense.Clear();
            _dtLocalLicense.Clear();
        }

        private void showLicenseInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(tcLicenseHistory.SelectedTab == tpLocal)
            {
                frmShowLicenseInfo frm = new frmShowLicenseInfo((int)dgvLocal.CurrentRow.Cells[0].Value);
                frm.ShowDialog();
            }
            else if(tcLicenseHistory.SelectedTab == tpInternational)
            {
                frmInternationalDriverInfo frm = new frmInternationalDriverInfo((int)dgvInternational.CurrentRow.Cells[0].Value);
                frm.ShowDialog();
            }
        }
    }
}
