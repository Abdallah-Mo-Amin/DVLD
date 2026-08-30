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
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_PresentationLayer
{
    public partial class frmAddEditPerson : Form
    {
        enum enMode { AddNew=0, Update=1 };
        private enMode _Mode;

        private int _PersonID;
        private clsPeople _Person;

        private bool NewImageSelected = false;

        private enum enGender { Male=0, Female=1};
        private enGender _Gender;

        //declear a delegate
        public delegate void PersonIDReturnedEventHandler(object sender, int PersonID);

        //deckear an event using a delegate
        public event PersonIDReturnedEventHandler PersonIDReturned;

        public frmAddEditPerson(int PersonID)
        {
            InitializeComponent();
            _PersonID = PersonID;
            if(_PersonID == -1)
                _Mode = enMode.AddNew;
            else
                _Mode = enMode.Update;
        }

        private enGender _GetGender()
        {
            if (rbMale.Checked)
                return enGender.Male;
            else 
                return enGender.Female;            
        }

        private string _GetImageLoction()
        {
            if (!NewImageSelected && _Person.ImagePath == pictureBox1.ImageLocation)
                return _Person.ImagePath;
            
            if (pictureBox1.ImageLocation != null && NewImageSelected)
            {
                string SourcePath = pictureBox1.ImageLocation;  
                string DestnationFolder = Path.Combine(@"D:\", "DVLD-People-Images");
                if(!Directory.Exists(DestnationFolder))
                    Directory.CreateDirectory(DestnationFolder);

                string FileName =  Guid.NewGuid() + Path.GetExtension(SourcePath);
                string DestionationPath = Path.Combine(DestnationFolder,FileName);
                File.Copy(SourcePath, DestionationPath, true);
                if(!string.IsNullOrEmpty(_Person.ImagePath) && File.Exists(_Person.ImagePath))
                    File.Delete(_Person.ImagePath);
                return DestionationPath;
            }
            else
                return "";
        }

        private bool _HandlePersonImage()
        {
            //if the user choose another image execute the condition
            if(_Person.ImagePath != pictureBox1.ImageLocation)
            {

                //if there is an old image delete it
                if(_Person.ImagePath != "")
                {
                    try
                    {
                        File.Delete(_Person.ImagePath);
                    }
                    catch(IOException) 
                    {
                        //An Error Accure and we can't delete the file(image)
                    }
                }

                if(pictureBox1.ImageLocation != null)
                {
                    //copy the new image to the image folder and rename it
                    string sourceImageFile = pictureBox1.ImageLocation.ToString();
                    string DestnationFolder = @"D:\DVLD-People-Images\";

                    if (clsUtil.CopyImageToProjectImageFolder(ref sourceImageFile, DestnationFolder))
                    {

                        pictureBox1.ImageLocation = sourceImageFile;
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("Error Coping Image File", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }

                }

            }

            return true;


        }

        private void _FillCountriesInComboBox()
        {
            DataTable dtCountries = clsCountries.ListAllCountries();

            foreach(DataRow row in  dtCountries.Rows)
            {
                cmbCountries.Items.Add(row["CountryName"].ToString());
            }

        }

        private void _ResetDefultValues()
        {
            _FillCountriesInComboBox();
            if(_Mode == enMode.AddNew)
            {
                lblMode.Text = "Add New Person";
                _Person = new clsPeople();
            }
            else
            {
                lblMode.Text = "Update Person";
            }

            if (rbMale.Checked)
                pictureBox1.Image = Resources.Male_512;
            else
                pictureBox1.Image = Resources.Female_512;

            llRemoveImage.Visible = (pictureBox1.ImageLocation !=  null);
            dtbDateOfBirth.MaxDate = DateTime.Now.AddYears(-18);
            dtbDateOfBirth.Value = dtbDateOfBirth.MaxDate;

            cmbCountries.SelectedIndex = cmbCountries.FindString("Jordan");
            txtFirstName.Text = "";
            txtSecondName.Text = "";
            txtThirdName.Text = "";
            txtLastName.Text = "";
            txtNationalNo.Text = "";
            txtPhone.Text = "";
            txtEmail.Text = "";
            txtAddress.Text = "";
        }
        private void _LoadData()
        {
            
            _Person = clsPeople.FindPersonInfoByID(_PersonID);

            if(_Person == null)
            {
                MessageBox.Show($"This form will be closed because no person is found with ID {_PersonID}");
                this.Close();
                return;
            }

            lblMode.Text = $"Edit Person ID={_PersonID}";
            lblPersonID.Text = _PersonID.ToString();
            txtFirstName.Text = _Person.FirstName;
            txtSecondName.Text = _Person.SecondName;
            txtThirdName.Text = _Person.ThirdName;
            txtLastName.Text = _Person.LastName;
            txtNationalNo.Text = _Person.NationalNo;
            dtbDateOfBirth.Value = _Person.DateOfBirth;

            if (_Person.Gender == 0)
                rbMale.Checked = true;
            else if( _Person.Gender == 1)
                rbFemale.Checked = true;

            txtPhone.Text = _Person.Phone;
            txtEmail.Text = _Person.Email;
            //cmbCountries.SelectedIndex = cmbCountries.FindString(clsCountries.Find(_Person.CountryID).CountryName);
            cmbCountries.SelectedIndex = cmbCountries.FindString(_Person.CountryInfo.CountryName);
            txtAddress.Text = _Person.Address;

            if(!string.IsNullOrEmpty(_Person.ImagePath) && File.Exists(_Person.ImagePath))
            {
                pictureBox1.ImageLocation = _Person.ImagePath;
            }

            llRemoveImage.Visible = (_Person.ImagePath != "");

        }
        private void frmAddEditPerson_Load(object sender, EventArgs e)
        {
            _ResetDefultValues();

            if(_Mode == enMode.Update)
                _LoadData();
            //dtbDateOfBirth.MaxDate = DateTime.Now.AddYears(-18);
        }




        private void btnSave_Click(object sender, EventArgs e)
        {
            int CountryID = clsCountries.Find(cmbCountries.Text).ID;
            _Person.NationalNo = txtNationalNo.Text.Trim();
            _Person.FirstName = txtFirstName.Text.Trim();
            _Person.SecondName = txtSecondName.Text.Trim();
            _Person.ThirdName = txtThirdName.Text.Trim();
            _Person.LastName = txtLastName.Text.Trim();
            _Person.DateOfBirth = dtbDateOfBirth.Value;
            _Person.Gender = (byte)_GetGender();
            _Person.Address = txtAddress.Text.Trim();
            _Person.Phone = txtPhone.Text.Trim();
            _Person.Email = txtEmail.Text.Trim();
            _Person.CountryID = CountryID;


            if (!_HandlePersonImage())
                return;

            if (pictureBox1.ImageLocation != null)
                _Person.ImagePath = pictureBox1.ImageLocation.ToString();
            else
                _Person.ImagePath = "";

            //_Person.ImagePath = _GetImageLoction();

            if (_Person.Save())
            {
                MessageBox.Show("Data Saved Successfully", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _Mode = enMode.Update;
                _PersonID = _Person.ID;
                lblMode.Text = $"Edit Person ID={_PersonID}";
                lblPersonID.Text = _Person.ID.ToString();

                //Trigger the event to send Person id back to the form that called this form
                PersonIDReturned?.Invoke(this, _PersonID);

            }
            else
            {
                MessageBox.Show("Data is not Saved Successfully");
            }


        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            //Trigger the event to send Person id back to the form that called this form
            /*PersonIDReturned?.Invoke(this, _PersonID);*/
            this.Close();
        }
        private void _SetDefultImage()
        {
            if (rbMale.Checked)
            {
                pictureBox1.Image = Properties.Resources.Male_512;
            }
            else if (rbFemale.Checked)
            {
                pictureBox1.Image = Properties.Resources.Female_512;
            }

            pictureBox1.ImageLocation = null;
        }
        private void rbGender_CheckedChanged(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(pictureBox1.ImageLocation)) 
                _SetDefultImage();
        }

        private void llRemoveImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pictureBox1.Image.Dispose();
            pictureBox1.ImageLocation = null;
            llRemoveImage.Visible = false;
            _SetDefultImage();

        }

        private void llSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
            openFileDialog1.FilterIndex = 0;
            openFileDialog1.RestoreDirectory = true;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string selectedFilePath = openFileDialog1.FileName;
                pictureBox1.Load(selectedFilePath);
                NewImageSelected = true;
                llRemoveImage.Visible= true;
            }

        }


        //validate the input
        private void txtNationalNo_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNationalNo.Text))
            {
                e.Cancel = true;
                txtNationalNo.Focus();
                errorProvider1.SetError(txtNationalNo, "National Number Should have a Value");
            }
            else if(txtNationalNo.Text != _Person.NationalNo && clsPeople.IsPersonExistByNationalNo(txtNationalNo.Text))
            {
                btnSave.Enabled = false;
                e.Cancel = true;
                txtNationalNo.Focus();
                errorProvider1.SetError(txtNationalNo, "National Number is used for another person!");
            }
            else
            {
                btnSave.Enabled = true;
                e.Cancel = false;
                errorProvider1.SetError(txtNationalNo, "");
            }
        }

        private void txtFirstName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                e.Cancel = true;
                txtFirstName.Focus();
                errorProvider1.SetError(txtFirstName, "First Name should have a value");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtFirstName, "");
            }
        }

        private void txtSecondName_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrWhiteSpace(txtSecondName.Text))
            {
                e.Cancel = true;
                txtSecondName.Focus();
                errorProvider1.SetError(txtSecondName, "Second Name should have a value");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtSecondName, "");
            }
        }

        private void txtThirdName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtThirdName.Text))
            {
                e.Cancel = true;
                txtThirdName.Focus();
                errorProvider1.SetError(txtThirdName, "Third Name should have a value");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtThirdName, "");
            }
        }

        private void txtLastName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                e.Cancel = true;
                txtLastName.Focus();
                errorProvider1.SetError(txtLastName, "Last Name should have a value");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtLastName, "");
            }
        }

        private void txtPhone_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                e.Cancel = true;
                txtPhone.Focus();
                errorProvider1.SetError(txtPhone, "Phone should have a value");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtPhone, "");
            }
        }

       
        private void txtEmail_Validating(object sender, CancelEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                if (!clsValidation.ValidateEmail(txtEmail.Text.Trim()))
                {
                    e.Cancel = true;
                    txtEmail.Focus();
                    errorProvider1.SetError(txtEmail, "Invalid Email Address Format!");
                }
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtEmail, "");
            }
        }

        private void txtAddress_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                e.Cancel = true;
                txtAddress.Focus();
                errorProvider1.SetError(txtAddress, "Address should have a value");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtAddress, "");
            }
        }
    }
}
