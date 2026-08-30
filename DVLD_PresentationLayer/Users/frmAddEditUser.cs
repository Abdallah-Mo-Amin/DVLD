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

namespace DVLD_PresentationLayer
{
    public partial class frmAddEditUser : Form
    {
        private int _UserID;
        public enum enMode { AddNew=0, Update=1 }
        private enMode _Mode;
        clsUsers _User;
        public frmAddEditUser(int UserID)
        {
            InitializeComponent();
            _UserID = UserID;
            if(_UserID == -1)
                _Mode = enMode.AddNew;
            else
                _Mode = enMode.Update;
        }

        private void _ResetTabPageLoginInfo(bool isEnabled)
        {
            txtUserName.Enabled = isEnabled;
            txtPassword.Enabled = isEnabled;
            txtConfirmPassword.Enabled = isEnabled;
            chkIsActive.Enabled = isEnabled;
            btnSave.Enabled = isEnabled;
            
        }

        private void _LoadData()
        {
            if(_Mode == enMode.AddNew)
            {
                lblMode.Text = "Add New User";
                this.Text = "Add New User";
                _User = new clsUsers();
                _ResetTabPageLoginInfo(false);
                return;
            }

            _User = clsUsers.FindUserByID( _UserID );
            ctrlPersonInfoWithFilter1.FilterEnabled = false;
            ctrlPersonInfoWithFilter1.ShowAddPerson = false;

            if (_User == null)
            {
                MessageBox.Show($"This form will be closed because no user with ID = {_UserID}");
                this.Close();
                return;
            }
            lblMode.Text = "Update User";
            this.Text = "Update User";

            
            ctrlPersonInfoWithFilter1.LoadPersonInfo(_User.Person.ID);
            lblUserID.Text = _UserID.ToString();
            txtUserName.Text = _User.UserName;
            txtPassword.Text = _User.Password;
            txtConfirmPassword.Text = _User.Password;
            chkIsActive.Checked = _User.IsActive;


        }
        private void frmAddEditUser_Load(object sender, EventArgs e)
        {
            _LoadData();
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnNext_Click(object sender, EventArgs e)
        {

            if (clsUsers.IsPersonInUsersTable(ctrlPersonInfoWithFilter1.PersonID) && _Mode == enMode.AddNew )
            {
                btnSave.Enabled = false;
                MessageBox.Show("Selected Person already has a user, choose another one.", "Select another Person", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if(ctrlPersonInfoWithFilter1.PersonID <= 0)
            {
                btnSave.Enabled = false;
                MessageBox.Show("No Person Selected Please Select a Person.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                //tcPersonalInfo.SelectedIndex++;
                tcPersonalInfo.SelectedTab = tcPersonalInfo.TabPages["tpLoginInfo"];

                _ResetTabPageLoginInfo(true);
            }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            _User.Person.ID = ctrlPersonInfoWithFilter1.PersonID;
            _User.UserName = txtUserName.Text;

            //_User.Password = txtPassword.Text;
            string hashedPassword = clsUtil.ComputeHash(txtPassword.Text);
            _User.Password = hashedPassword;

            _User.IsActive = (chkIsActive.Checked ? true : false);
            
            if(_User.Save())
            {
                MessageBox.Show("User Saved Successfully", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _Mode = enMode.Update;
                _UserID = _User.UserID;
                lblMode.Text = $"Edit User ID = {_UserID}";
                lblUserID.Text = $"{_UserID}";
            }
            else
            {
                btnSave.Enabled = false;
                MessageBox.Show("User is not saved successfully", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

        }


        // validating
        private void txtUserName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUserName.Text))
            {
                e.Cancel = true;
                txtUserName.Focus();
                errorProvider1.SetError(txtUserName, "UserName Can not be blank");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtUserName, "");
            }
        }
        private void txtPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                e.Cancel = true;
                txtPassword.Focus();
                errorProvider1.SetError(txtPassword, "Password Can not be blank");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtPassword, "");
            }
        }
        private void txtConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtConfirmPassword.Text))
            {
                e.Cancel = true;
                txtConfirmPassword.Focus();
                errorProvider1.SetError(txtConfirmPassword, "Password Can not be blank");
            }
            else if(txtConfirmPassword.Text != txtPassword.Text)
            {
                e.Cancel = true;
                txtConfirmPassword.Focus();
                errorProvider1.SetError(txtConfirmPassword, "Password Confirmation does not match Password");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtConfirmPassword, "");
            }
        }

    }
}
