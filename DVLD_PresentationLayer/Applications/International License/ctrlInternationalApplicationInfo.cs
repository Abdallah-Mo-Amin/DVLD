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

namespace DVLD_PresentationLayer.Applications.Control
{
    public partial class ctrlInternationalApplicationInfo : UserControl
    {
        public ctrlInternationalApplicationInfo()
        {
            InitializeComponent();
        }

        private int _InternationalApplicationID = -1;
        private int _InternationalLicenseID = -1;
        public int InternationalApplicationID
        {
            get
            {
                return _InternationalApplicationID;
            }
            set
            {
                _InternationalApplicationID = value;
                lblInternationalLicenseAppID.Text = value.ToString();
            }
        }

        public int InternationalLicenseID
        {
            get
            {
                return (_InternationalLicenseID);
            }
            set
            {
                _InternationalLicenseID = value;
                lblInernationalLicenseID.Text = value.ToString();
            }
        }

        public int LocalLicenseID
        {
            set
            {
                lblLocalLicenseID.Text = value.ToString();
            }
        }

        private void _ResetDefultValues()
        {
            lblInternationalLicenseAppID.Text = "[???]";
            lblInernationalLicenseID.Text = "[???]";
            lblApplicationDate.Text = DateTime.Now.ToString("d-MMM-yyyy");
            lblIssueDate.Text = DateTime.Now.ToString("d-MMM-yyyy");
            lblApplicationFees.Text = clsManageApplicationTypes.FindApplicationType((int)clsApplication.enApplicationType.NewInternationalLicense).ApplicationFees.ToString();
            lblExpirationDate.Text = DateTime.Now.AddYears(1).ToString("d-MMM-yyyy");
            lblCreatedByUserID.Text = clsGlobalSettings.CurrentUser.UserName;
        }

        public void LoadDefultValues()
        {
            _ResetDefultValues();
        }
    }
}
