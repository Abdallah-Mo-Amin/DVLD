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
    
    public partial class ctrlDriverLicenseInfoWithFilter : UserControl
    {
        private int _LicenseID = -1;
        private bool _FilterEnabled = true;

        public bool FilterEnabled
        {
            get { return _FilterEnabled; }
            set
            {
                _FilterEnabled = value;
                gbFilter.Enabled = _FilterEnabled;
            }
        }
        public int LicenseID
        {
            get { return ctrlDriverLicenseInfo1.LicenseID; }
        }

        public clsLicense SelectedLicenseInfo
        {
            get { return ctrlDriverLicenseInfo1.SelectedLicenseInfo; }
        }

        public ctrlDriverLicenseInfoWithFilter()
        {
            InitializeComponent();
        }

        public void LoadLicenseInfo(int  licenseID)
        {
            txtFilter.Text = licenseID.ToString();
            ctrlDriverLicenseInfo1.LoadLicenseInfo(licenseID);
            _LicenseID = ctrlDriverLicenseInfo1.LicenseID;

            if (OnSelectedLicense != null)
                SelectedLicense(_LicenseID);
            

            FilterEnabled = false;
            //_FindNow();          
        
        }

        public void FilterFocus()
        {
            //if(FilterEnabled) 
                txtFilter.Focus();
        }

        public event Action<int> OnSelectedLicense;
        protected virtual void SelectedLicense(int licenseID)
        {
            Action<int>handler = OnSelectedLicense;
            if(handler != null) 
                handler(licenseID);
        }
       
        
        private void _FindNow()
        {
            _LicenseID = int.Parse(txtFilter.Text.Trim());
            ctrlDriverLicenseInfo1.LoadLicenseInfo(_LicenseID);


            if (OnSelectedLicense != null)
            {
                SelectedLicense(_LicenseID);
            }
        }
        private void btnFind_Click(object sender, EventArgs e)
        {
            _FindNow();
        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13)
            {
                btnFind.PerformClick();
            }

            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true; // prevent character BEFORE it appears
        }

        private void ctrlDriverLicenseInfoWithFilter_Load(object sender, EventArgs e)
        {
        }
    }
}
