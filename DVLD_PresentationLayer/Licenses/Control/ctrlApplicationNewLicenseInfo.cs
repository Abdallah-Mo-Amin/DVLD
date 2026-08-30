using DVLD_BusinessLayer;
using DVLD_PresentationLayer.Global_Classes;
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
    public partial class ctrlApplicationNewLicenseInfo : UserControl
    {
        public ctrlApplicationNewLicenseInfo()
        {
            InitializeComponent();
        }


        public int OldLicenseID
        {
            set
            {
                lblOldLicenseID.Text = value.ToString();
            }
        }
        public DateTime ExpirationDate
        {
            set
            { lblExpirationDate.Text = value.ToString();}
        }
        public float TotalFees
        {
            set
            {
                lblTotalFees.Text = value.ToString();
            }
        }
        public float LicenseFees
        {
            set
            {
                lblLicenseFees.Text = value.ToString();
            }
        }


        public int RenewedLicenseID
        {
            set
            {
                lblRenewedLicenseID.Text = value.ToString();
            }
        }
        public int RenewLicenseApplicationID
        {
            set
            {
                lblRenewLicenseApplicationID.Text = value.ToString();
            }
        }
        public string Notes
        {
            get
            {
                return txtNotes.Text.Trim();
            }
        }
        public void ResetDefultValues()
        {
            lblApplicationDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
            lblIssueDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
            lblApplicationFees.Text = clsManageApplicationTypes.FindApplicationType((int)clsApplication.enApplicationType.RenewDrivingLicense).ApplicationFees.ToString();
            lblCreatedByUser.Text = clsGlobalSettings.CurrentUser.UserName;
            lblOldLicenseID.Text = "[????]";
            lblLicenseFees.Text = "[$$$$]";
            lblExpirationDate.Text = "[????]";
            lblTotalFees.Text = "[$$$$]";

        }

        public void LoadOldLicenseInfo(int LicenseID)
        {
            clsLicense License = clsLicense.FindLicenseByLicenseID(LicenseID);
            if( License != null )
            {
                lblLicenseFees.Text = License.LicenseClassInfo.ClassFees.ToString();
                lblOldLicenseID.Text = LicenseID.ToString();
                //lblExpirationDate.Text = License.ExpirationDate.ToString("dd-MMM-yyyy");
                int DefultvalidityLength = License.LicenseClassInfo.ValidityLength;
                lblExpirationDate.Text = clsFormat.DateToShort(DateTime.Now.AddYears(DefultvalidityLength));
                lblTotalFees.Text = (Convert.ToSingle(lblLicenseFees.Text) + Convert.ToSingle(lblApplicationFees.Text)).ToString();
            }
            else
            {
                MessageBox.Show($"License with license id ={LicenseID} is not found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

    


    }
}
