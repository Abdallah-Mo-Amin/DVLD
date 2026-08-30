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

namespace DVLD_PresentationLayer
{
    public partial class ctrlUserInformation : UserControl
    {
        int _UserID = -1;
        clsUsers _User;

        public clsUsers SelectedUserInfo
        {
            get {  return _User; }
        }
        public int UserID
        {
            get { return _UserID; }
        }
        public ctrlUserInformation()
        {
            InitializeComponent();
        }
        
        public void LoadUserInfo(int UserID)
        {
            this._UserID = UserID;
            _User = clsUsers.FindUserByID(UserID);

            if(_User == null)
            {
                _ResetDefultValues();
                MessageBox.Show($"No User With UserID = {UserID}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }

            ctrlPersonInfo1.LoadPersonInfo(_User.Person.ID);
            lblUserID.Text = _User.UserID.ToString();
            lblUserName.Text = _User.UserName;
            lblIsActive.Text = (_User.IsActive == true ? "Yes" : "No");

        }

        private void _ResetDefultValues()
        {
            lblUserID.Text = "[????]";
            lblUserName.Text = "[????]";
            lblIsActive.Text = "[????]";
            
        }

    }
}
