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

namespace DVLD_PresentationLayer.Applications.Control
{
    public partial class ctrlApplicationBasicInfo : UserControl
    {
        private int _ApplicationID = -1;
        private clsApplication _Application;

        public clsApplication Application
            { get { return _Application; } }
        public int ApplicationID
            { get { return _ApplicationID; } }

        public ctrlApplicationBasicInfo()
        {
            InitializeComponent();
        }

        public void LoadApplicatoinInfoByApplicationID(int ApplicationID)
        {
            _ApplicationID = ApplicationID;
            _Application = clsApplication.GetApplicationInfoByID(ApplicationID);
            if( _ApplicationID != -1)
            {
                

                return;
            }


        }

        private void _ResetDefultValuesForApplication()
        {
            string DefultValue = "[????]";
            lblApplicationID.Text = DefultValue;
            lblStatus.Text = DefultValue;
            lblApplicationFees.Text = DefultValue;
            lblApplicationType.Text = DefultValue;
            lblApplicandFullName.Text = DefultValue;
            lblApplicationDate.Text = DefultValue;
            lblStatusDate.Text = DefultValue;
            lblCreatedByUser.Text = DefultValue;

        }

        private void _FillApplicationInfo()
        {
            lblApplicationID.Text = _Application.ApplicationID.ToString();
            lblStatus.Text = _Application.StutusText;
            lblApplicationFees.Text = _Application.PaidFees.ToString();
            lblApplicationType.Text = _Application.ApplicationType.ApplicationTypeTitle;
            lblApplicandFullName.Text = _Application.ApplicantFullName;
            lblApplicationDate.Text = _Application.ApplicationDate.ToShortDateString();
            lblStatusDate.Text = _Application.LastStutusDate.ToShortDateString();
            lblCreatedByUser.Text = _Application.CreatedByUser.UserName;
        }

        private void llViewPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmPersonDetails frm = new frmPersonDetails(_Application.ApplicantPersonID);
            frm.ShowDialog();
        }
    }
}
