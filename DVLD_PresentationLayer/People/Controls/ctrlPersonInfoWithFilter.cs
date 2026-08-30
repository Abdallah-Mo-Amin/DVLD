using DVLD_BusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_PresentationLayer
{
    public partial class ctrlPersonInfoWithFilter : UserControl
    {
        int _PersonID = -1;
        int _UserID;

        clsPeople _Person;
        clsUsers _User;

        public event Action<int> OnPersonSelected;
        protected virtual void PersonSelected(int PersonID)
        {
            Action<int> handler = OnPersonSelected;
            if(handler != null )
                handler( PersonID );
        }
   
        private bool _ShowAddPerson = true;
        public bool ShowAddPerson
        {
            get { return _ShowAddPerson; }
            set
            {
                _ShowAddPerson = value;
                btnAddNewPerson.Visible = _ShowAddPerson;
            }
        }

        private bool _FilterEnabled = true;
        public bool FilterEnabled
        {
            get { return _FilterEnabled; }
            set
            {
                _FilterEnabled = value;
                gbFilter.Enabled = _FilterEnabled;
            }
        }
        public int PersonID
        {
            get
            {
                return ctrlPersonInfo1.PersonID;
            }
            /*set 
            {
                _PersonID = value; 
            }*/

        }
        public clsPeople SelectedPersonInfo
        {
            get { return ctrlPersonInfo1.SelectedPersonInfo; }
        }

        public ctrlPersonInfoWithFilter()
        {
            InitializeComponent();
        }
        public void LoadPersonInfo(int PersonID)
        {
            //ctrlPersonInfo1.LoadPersonInfo(PersonID);
            cmbFilter.SelectedIndex = 1;
            txtFilter.Text = PersonID.ToString();
            FindNow();
        }

        public void FindNow()
        {
            switch (cmbFilter.Text)
            {
                case "Person ID":
                    {
                        ctrlPersonInfo1.LoadPersonInfo(int.Parse(txtFilter.Text));
                        break;
                    }
                case "National No":
                    {
                        ctrlPersonInfo1.LoadPersonInfo(txtFilter.Text.Trim());
                        break;
                    }
                default:
                    break;
            }

            if(OnPersonSelected  != null && FilterEnabled)
                OnPersonSelected(ctrlPersonInfo1.PersonID);
        }
        private void ctrlPersonInfoWithFilter_Load(object sender, EventArgs e)
        {
            cmbFilter.Items.Add("None");
            cmbFilter.Items.Add("Person ID");
            cmbFilter.Items.Add("National No");
            cmbFilter.SelectedIndex = 2;
            txtFilter.Focus();

        }

        private void ctrlPersonInfo1_Load(object sender, EventArgs e)
        {

        }
        private void btnFindPerson_Click(object sender, EventArgs e)
        {
            FindNow();
        }

       public void FilterFocus()
        {
            if(FilterEnabled)
                txtFilter.Focus();
        }
        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            //If the user pressed the enter key (character code 13)
            if(e.KeyChar == (char)13)
            {
                btnFindPerson.PerformClick();
            }

            switch (cmbFilter.Text)
            {
                case "Person ID":
                    {
                        if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                            e.Handled = true; // prevent character BEFORE it appears

                        break;
                    }
            }
        }

        private void btnAddNewPerson_Click(object sender, EventArgs e)
        {
            frmAddEditPerson frm = new frmAddEditPerson(-1);
            frm.PersonIDReturned += frmAddEditPerson_PersonIDReturned;
            frm.ShowDialog();

        }
        private void frmAddEditPerson_PersonIDReturned(object sender, int PersonID)
        {
            cmbFilter.SelectedIndex = 1;
            txtFilter.Text = PersonID.ToString();
            ctrlPersonInfo1.LoadPersonInfo(PersonID);
        }

        private void txtFilter_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrEmpty(txtFilter.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFilter, "This field is required");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtFilter, null);
            }
        }

        private void cmbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilter.Enabled = (cmbFilter.SelectedIndex != 0);
            if(txtFilter.Enabled)
                txtFilter.Focus();
        }
    }
}
