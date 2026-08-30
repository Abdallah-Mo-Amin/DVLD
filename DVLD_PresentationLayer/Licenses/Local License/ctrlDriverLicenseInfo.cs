using DVLD_BusinessLayer;
using DVLD_PresentationLayer.Global_Classes;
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
using static System.Net.Mime.MediaTypeNames;

namespace DVLD_PresentationLayer.Licenses
{
    public partial class ctrlDriverLicenseInfo : UserControl
    {
        private int _LicenseID = -1;
        private clsLicense _License;
        public ctrlDriverLicenseInfo()
        {
            InitializeComponent();
        }

        public int LicenseID
        {
            get { return _LicenseID; }
        }

        public clsLicense SelectedLicenseInfo
            { get { return _License; } }
        private void _ResetDefultValues()
        {
            string text = "[????]";
            lblClassTitle.Text = text;
            lblFullName.Text = text;
            lblLicenseID.Text = text;
            lblNationalNo.Text = text;
            lblGender.Text = text;
            lblIssueDate.Text = text;
            lblIssueReason.Text = text;
            lblNotes.Text = "No Notes";
            lblIsActive.Text = text;
            lblDateOfBirth.Text = text;
            lblDriverID.Text = text;
            lblExpirationDate.Text = text;
            lblIsDetained.Text = text;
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
                    MessageBox.Show($"could not find this iamge path ({imagePath})", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }

        private void _LoadDate()
        {
            lblClassTitle.Text = _License.LicenseClassInfo.ClassName;
            lblFullName.Text = _License.DriverInfo.PersonInfo.FullName();
            lblLicenseID.Text = _License.LicenseID.ToString();
            lblNationalNo.Text = _License.DriverInfo.PersonInfo.NationalNo;
            lblGender.Text = _License.DriverInfo.PersonInfo.GetGender();
            lblIssueDate.Text = clsFormat.DateToShort(_License.IssueDate);
            lblIssueReason.Text = _License.IssueReasonText;
            lblNotes.Text = (_License.Notes == "" ? "No Notes" : _License.Notes);
            lblIsActive.Text = (_License.IsActive ? "Yes" : "No");
            lblDateOfBirth.Text = clsFormat.DateToShort(_License.DriverInfo.PersonInfo.DateOfBirth);
            lblDriverID.Text = _License.DriverID.ToString();
            lblExpirationDate.Text = clsFormat.DateToShort(_License.ExpirationDate);
            lblIsDetained.Text = clsDetainedLicense.IsDetainedLicense(_LicenseID) ? "Yes" : "No";
            _LoadPersonImage();

        }



        public bool LoadLicenseInfo(int LicenseID)
        {
            _LicenseID = LicenseID;
            _License = clsLicense.FindLicenseByLicenseID(LicenseID);

            if( _License == null )
            {
                _ResetDefultValues();
                MessageBox.Show($"There is no license with License id = {_LicenseID}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _LicenseID = -1;
                return false;
            }

            _LoadDate();
            return true;

        }

    }
}
