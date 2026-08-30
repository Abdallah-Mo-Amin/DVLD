using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_PresentationLayer.Licenses
{
    public partial class frmShowLicenseHistory : Form
    {
        private int _PersonID = -1;

        public frmShowLicenseHistory()
        {
            InitializeComponent();
        }
        public frmShowLicenseHistory(int PersonID)
        {
            InitializeComponent();
            _PersonID = PersonID;
        }

        private void frmShowLicenseHistory_Load(object sender, EventArgs e)
        {
            if (_PersonID != -1)
            {
                ctrlPersonInfoWithFilter1.LoadPersonInfo(_PersonID);
                ctrlDriverLicensesHistory1.LoadDriverLicense(_PersonID);
                ctrlPersonInfoWithFilter1.FilterEnabled = false;
            }
            else
            {
                ctrlPersonInfoWithFilter1.FilterEnabled = true;
                ctrlPersonInfoWithFilter1.FilterFocus();

            }

        }

        private void ctrlPersonInfoWithFilter1_OnPersonSelected(int obj)
        {
            _PersonID = obj;
            if (_PersonID != -1)
            {
                ctrlDriverLicensesHistory1.LoadDriverLicense(_PersonID);
            }
            else
            {
                ctrlDriverLicensesHistory1.Clear();
            }

        }
    }
}
