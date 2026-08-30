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
    public partial class ctrlApplicationInfoForLicenseReplacement : UserControl
    {
        public ctrlApplicationInfoForLicenseReplacement()
        {
            InitializeComponent();
        }
        public string ApplicationFees
        {
            set
            {
                lblApplicationFees.Text = value;
            }
        }
        public string OldLicenseID
        {
            set 
            {
                lblOldLicenseID.Text = value;
            }
        }

        public string ReplacedLicenseID
        {
            set
            {
                lblReplacedLicenseID.Text = value;
            }
        }

        public string ReplacedLicenseApplicationID
        {
            set
            {
                lblReplaceLicenseApplicationID.Text = value;
            }
        }
        public void ResetDefultValues()
        {
            lblApplicationDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
            lblCreatedBy.Text = clsGlobalSettings.CurrentUser.UserName;

        }

    }
}
