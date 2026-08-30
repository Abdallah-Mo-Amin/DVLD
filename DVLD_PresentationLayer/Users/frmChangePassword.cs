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
    public partial class frmChangePassword : Form
    {
        private int _UserID=-1;
        clsUsers _User;
        public frmChangePassword(int UserID)
        {
            InitializeComponent();
            _UserID = UserID;
        }

        private void _ResetDefultValues()
        {
            txtCurrnetPassword.Text = "";
            txtNewPassword.Text = "";
            txtConfirmPassword.Text = "";
            txtCurrnetPassword.Focus();
        }
        private void _LoadData()
        {
            _ResetDefultValues();
            _User = clsUsers.FindUserByID(_UserID);

            if( _User == null )
            {
                MessageBox.Show($"Could not Find user with id = {_UserID}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            ctrlUserInformation1.LoadUserInfo(_UserID);
        }

        private void frmChangePassword_Load(object sender, EventArgs e)
        {
            _LoadData();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            //_User.Password = txtConfirmPassword.Text;
            string hashedPassword = clsUtil.ComputeHash(txtConfirmPassword.Text);
            _User.Password = hashedPassword;
            if(_User.ChangePassword())
            {
                MessageBox.Show("Password Saved Successfully", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Password is not saved successfully", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void txtCurrnetPassword_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrEmpty(txtCurrnetPassword.Text))
            {
                e.Cancel = true;
                txtCurrnetPassword.Focus();
                errorProvider1.SetError(txtCurrnetPassword, "Current Password can't be empty");
                return;
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtCurrnetPassword, null);

            }

            if (txtCurrnetPassword.Text != _User.Password)
            {
                e.Cancel = true;
                txtCurrnetPassword.Focus();
                errorProvider1.SetError(txtCurrnetPassword, "Wrong Password");
                return;
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtCurrnetPassword, null);
            }
        }
        private void txtNewPassword_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrWhiteSpace(txtNewPassword.Text))
            {
                e.Cancel = true;
                txtNewPassword.Focus();
                errorProvider1.SetError(txtNewPassword, "The New Password Can't be blank");
                return;
            }
            else
            {
                e.Cancel= false;
                errorProvider1.SetError(txtNewPassword, "");
            }
        }
        private void txtConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrWhiteSpace(txtConfirmPassword.Text))
            {
                e.Cancel = true;
                txtConfirmPassword.Focus();
                errorProvider1.SetError(txtConfirmPassword, "Password can't be blank");
                return;
            }
            else if(txtConfirmPassword.Text != txtNewPassword.Text) 
            {
                e.Cancel = true;
                txtConfirmPassword.Focus();
                errorProvider1.SetError(txtConfirmPassword, "Password Confirmation does not match password");
                return;
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtConfirmPassword, "");
            }

        }

    }
}
