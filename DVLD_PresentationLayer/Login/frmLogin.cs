using DVLD_BusinessLayer;
using DVLD_PresentationLayer.Global_Classes;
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
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }


        private bool _Login()
        {
            string username = txtUsername.Text.Trim();
            string Orignalpassword = txtPassword.Text.Trim();

            string hashedPassword = clsUtil.ComputeHash(Orignalpassword);


            clsUsers CurrentUser = clsUsers.FindUserByUsernameAndPassword(username, hashedPassword);


            if (CurrentUser != null)
            {
                if (!CurrentUser.IsActive)
                {
                    MessageBox.Show("Your account is not active please contact your admin", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false; 
                }
                else
                {
                    if (chkRememberMe.Checked)
                    {
                        //clsGlobal.RemeberUsernameAndPassword(username, password);
                        clsGlobal.RemeberUsernameAndPasswordInRegistry(username, Orignalpassword);
                    }
                    else
                    {
                        //clsGlobal.RemeberUsernameAndPassword("", "");
                        clsGlobal.RemeberUsernameAndPasswordInRegistry("", "");
                    }
                    clsGlobalSettings.CurrentUser = CurrentUser;
                    return true;
                }
            }
            else
            {
                MessageBox.Show("Invalid Username\\Password", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            
            if (_Login())
            {                    
                
                this.Hide();
                frmMain Main = new frmMain(this);
                Main.ShowDialog();

                if(!Main.isLogOut)
                    this.Close();
            }
            else
            {
                MessageBox.Show("Login Faild", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LoadStoredCredintioals()
        {
            string Username="", Password="";
            //if(clsGlobal.GetStroedCridintional(ref Username, ref Password))
            if(clsGlobal.GetStroredCridintionalFromRegistry(ref Username, ref Password))
            {
                txtUsername.Text = Username;
                txtPassword.Text = Password;
                chkRememberMe.Checked = true;
            }

            
        }
        private void frmLogin_Load(object sender, EventArgs e)
        {
            LoadStoredCredintioals();
        }
    
    }
}
