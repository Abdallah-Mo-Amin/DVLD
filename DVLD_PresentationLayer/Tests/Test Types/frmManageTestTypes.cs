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
    public partial class frmManageTestTypes : Form
    {
        public frmManageTestTypes()
        {
            InitializeComponent();
        }




        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        static DataView TestTypesDataView = new DataView();

        private void _RefreshTestTypesList()
        {
            DataTable TestTypesDataTable = clsTestType.ListAllTestTypes();
            TestTypesDataView = TestTypesDataTable.DefaultView;
            dgvManageTestTypes.DataSource = TestTypesDataView;
            lblCountRecords.Text = "#Records: " + dgvManageTestTypes.RowCount.ToString();
        }
        private void frmManageTestTypes_Load(object sender, EventArgs e)
        {
            _RefreshTestTypesList();

            if(dgvManageTestTypes.Rows.Count > 0)
            {
                dgvManageTestTypes.Columns[0].HeaderText = "ID";
                dgvManageTestTypes.Columns[1].HeaderText = "Title";
                dgvManageTestTypes.Columns[2].HeaderText = "Description";
                dgvManageTestTypes.Columns[3].HeaderText = "Fees";

            }

        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmEditTestType frm = new frmEditTestType((clsTestType.enTestType)dgvManageTestTypes.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            _RefreshTestTypesList();
        }
    }
}
