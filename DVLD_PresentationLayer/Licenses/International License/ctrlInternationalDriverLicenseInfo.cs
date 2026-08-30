using DVLD_BusinessLayer;
using DVLD_PresentationLayer.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_PresentationLayer.Licenses
{
    public partial class ctrlInternationalDriverLicenseInfo : UserControl
    {
        private int _LicenseID = -1;
        private clsInternationalLicense _License;
        public ctrlInternationalDriverLicenseInfo()
        {
            InitializeComponent();
        }


        private void _ResetDefultValues()
        {
            string text = "[????]";
            lblApplicationID.Text = text;
            lblFullName.Text = text;
            lblLicenseID.Text = text;
            lblNationalNo.Text = text;
            lblGender.Text = text;
            lblIssueDate.Text = text;
            //lblIssueReason.Text = text;
            //lblNotes.Text = "No Notes";
            lblIsActive.Text = text;
            lblDateOfBirth.Text = text;
            lblDriverID.Text = text;
            lblExpirationDate.Text = text;
            //lblIsDetained.Text = text;
            pbDriverImage.Image = Resources.Male_512;
            pbGender.Image = Resources.Man_32;
        }

        private void _LoadPersonImage()
        {
            if (_License.DriverInfo.PersonInfo.Gender == 0)
            {
                pbDriverImage.Image = Resources.Male_512;
                pbGender.Image = Resources.Man_32;
            }
            else
            {
                pbDriverImage.Image = Resources.Female_512;
                pbGender.Image = Resources.Woman_32;
            }

            string imagePath = _License.DriverInfo.PersonInfo.ImagePath;
            if (imagePath != "")
                if (File.Exists(imagePath))
                    pbDriverImage.ImageLocation = imagePath;
                else
                    MessageBox.Show($"can't find iamge path ({imagePath})", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }

        private void _LoadDate()
        {
            lblFullName.Text = _License.DriverInfo.PersonInfo.FullName();
            lblApplicationID.Text = _License.ApplicationID.ToString();
            lblLicenseID.Text = _License.InternationalLicenseID.ToString();
            lblNationalNo.Text = _License.DriverInfo.PersonInfo.NationalNo;
            lblGender.Text = _License.DriverInfo.PersonInfo.GetGender();
            lblIssueDate.Text = _License.IssueDate.ToString("d-MMM-yyyy");
            lblIsActive.Text = (_License.IsActive ? "Yes" : "No");
            lblDateOfBirth.Text = _License.DriverInfo.PersonInfo.DateOfBirth.ToString("d-MMM-yyyy");
            lblDriverID.Text = _License.DriverID.ToString();
            lblExpirationDate.Text = _License.ExpirationDate.ToString("d-MMM-yyyy");
            _LoadPersonImage();

        }



        public bool LoadLicenseInfo(int LicenseID)
        {
            _LicenseID = LicenseID;
            _License = clsInternationalLicense.Find(LicenseID);

            if (_License == null)
            {
                _ResetDefultValues();
                MessageBox.Show($"There is no license with License id = {_LicenseID}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            _LoadDate();
            return true;

        }


    }
}
