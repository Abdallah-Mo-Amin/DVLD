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

namespace DVLD_PresentationLayer
{
    public partial class ctrlPersonInfo : UserControl
    {
        public ctrlPersonInfo()
        {
            InitializeComponent();
        }

        private int _PersonID=-1;
        private clsPeople _Person;

        private DateTime _DateOfBirth;
        
        public clsPeople SelectedPersonInfo
        {
            get { return _Person; }
        }
        public int PersonID
        {
            get{return _PersonID;}
            
        }

        public string PersonName
        {
            get
            {
                return lblName.Text;
            }
            set
                
            {
                lblName.Text = value; 
            }
        }
        
        public string NationalNo
        {
            get
            { return lblNationalNo.Text; }
            set 
            { lblNationalNo.Text = value; }
        }

        public string Gender
        {
            get { return lblGender.Text; }
            set { lblGender.Text = value; }
        }

        public string Email
        {
            get { return lblEmail.Text; }
            set { lblEmail.Text = value; }
        }

        public string Address
        {
            get { return lblAddress.Text; }
            set { lblAddress.Text = value; }
        }

        public DateTime DateOfBirth
        {
            get { return _DateOfBirth; }
            set 
            {
                _DateOfBirth = value;
                lblDateOfBirth.Text = value.ToShortDateString(); 
            }
        }

        public string Phone
        {
            get { return lblPhone.Text; }
            set { lblPhone.Text = value; }
        }

        public string Country
        {
            get { return lblCountry.Text; }
            set { lblCountry.Text = value; }
        }
    
        public PictureBox PersonImage
        {
            get { return pictureBox1; }
            set { pictureBox1 = value; }
        }
        private void llEditPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmAddEditPerson frm = new frmAddEditPerson(_PersonID);
            frm.ShowDialog();
            LoadPersonInfo(_PersonID);

            
        }
        private void _LoadPersonImage()
        {
            if (_Person.Gender == 0)
                pictureBox1.Image = Resources.Male_512;
            else
                pictureBox1.Image = Resources.Female_512;

            string imagePath = _Person.ImagePath;
            if (imagePath != "")
                if(File.Exists(imagePath))
                    pictureBox1.ImageLocation = imagePath;
                else
                    MessageBox.Show($"can't find iamge path ({imagePath})", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }
        private void _FillPersonInfo()
        {
            _PersonID = _Person.ID;
            //this.PersonID = _Person.ID;
            lblPersonID.Text = _PersonID.ToString();
            this.PersonName = _Person.FullName();
            this.NationalNo = _Person.NationalNo;
            this.Gender = _Person.GetGender();
            this.Email = _Person.Email;
            this.Address = _Person.Address;
            this.DateOfBirth = _Person.DateOfBirth;
            this.Phone = _Person.Phone;
            this.Country = _Person.CountryInfo.CountryName;
           _LoadPersonImage();
            

            llEditPersonInfo.Enabled = true;
        }

        public void ResetPersonInfo()
        {
            _PersonID = -1;
            lblPersonID.Text = "[???]";
            lblPersonID.Text = "[???]";
            lblName.Text = "[???]";
            lblNationalNo.Text = "[???]";
            lblGender.Text = "[???]";
            lblEmail.Text = "[???]";
            lblAddress.Text = "[???]";
            lblDateOfBirth.Text = "[???]";
            lblPhone.Text = "[???]";
            lblCountry.Text = "[???]";
            llEditPersonInfo.Enabled = false;

            pictureBox1.Image = Resources.Male_512;


        }
        public void LoadPersonInfo(int PersonID)
        {
            _Person = clsPeople.FindPersonInfoByID(PersonID);
            if( _Person == null )
            {
                ResetPersonInfo();
                MessageBox.Show($"No Person With PersonID = {PersonID}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
                
            _FillPersonInfo();
        }
        public void LoadPersonInfo(string NationalNo)
        {
            _Person = clsPeople.FindPersonInfoByNationalNo(NationalNo);
            if (_Person == null)
            {
                ResetPersonInfo();
                MessageBox.Show($"No Person With NationalNo = {NationalNo}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _FillPersonInfo();

        }


    }
}
