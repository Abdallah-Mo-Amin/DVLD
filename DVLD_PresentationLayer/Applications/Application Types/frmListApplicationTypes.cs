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
    public partial class frmListApplicationTypes : Form
    {
        public frmListApplicationTypes()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        static DataView ApplicationTypesDataView = new DataView();
        private void _RefershApplicationTypesList()
        {
            DataTable dt = clsManageApplicationTypes.ListAllApplictionTypes();
            ApplicationTypesDataView = dt.DefaultView;
            dgvManageApplicationTypes.DataSource = ApplicationTypesDataView;
            lblTotalRecordCount.Text = $"# Records: {dgvManageApplicationTypes.RowCount.ToString()}";
        }

        private void frmListApplicationTypes_Load(object sender, EventArgs e)
        {
            _RefershApplicationTypesList();

            if(dgvManageApplicationTypes.Rows.Count > 0 )
            {
                dgvManageApplicationTypes.Columns[0].HeaderText = "ID";
                dgvManageApplicationTypes.Columns[1].HeaderText = "Title";
                dgvManageApplicationTypes.Columns[2].HeaderText = "Fees";
            }
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmEditApplicationType frm = new frmEditApplicationType((int)dgvManageApplicationTypes.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            frmListApplicationTypes_Load(null, null);
        }


    }
}
