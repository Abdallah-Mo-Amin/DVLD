using DVLD_BusinessLayer;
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
    public partial class frmManagePeople : Form
    {
        public frmManagePeople()
        {
            InitializeComponent();
        }

        private void btnAddNewPerson_Click(object sender, EventArgs e)
        {
            frmAddEditPerson frm = new frmAddEditPerson(-1);
            frm.ShowDialog();
            _RefreshPeopleList();
        }

        private void _RefreshPeopleList()
        {
            DataTable PeopleDataTable = clsPeople.GetAllPeople();
            PeopleDataView = PeopleDataTable.DefaultView;
            dgvPeopleInfo.DataSource = PeopleDataView;
            lblCountRecords.Text = "#Records: " + dgvPeopleInfo.RowCount.ToString();
        }

        private void frmManagePeople_Load(object sender, EventArgs e)
        {
            cmbPersonFilter.Items.Add("None");
            cmbPersonFilter.Items.Add("Person ID");
            cmbPersonFilter.Items.Add("National No");
            cmbPersonFilter.Items.Add("First Name");
            cmbPersonFilter.Items.Add("Second Name");
            cmbPersonFilter.Items.Add("Third Name");
            cmbPersonFilter.Items.Add("Last Name");
            cmbPersonFilter.Items.Add("Nationality");
            cmbPersonFilter.Items.Add("Gender");
            cmbPersonFilter.Items.Add("Phone");
            cmbPersonFilter.Items.Add("Email");
            cmbPersonFilter.SelectedIndex = 0;

            _RefreshPeopleList();
            
            if(dgvPeopleInfo.Rows.Count > 0 )
            {
                dgvPeopleInfo.Columns[0].HeaderText = "Person ID";
                dgvPeopleInfo.Columns[1].HeaderText = "National No";
                dgvPeopleInfo.Columns[2].HeaderText = "First Name";
                dgvPeopleInfo.Columns[3].HeaderText = "Second Name";
                dgvPeopleInfo.Columns[4].HeaderText = "Third Name";
                dgvPeopleInfo.Columns[5].HeaderText = "Last Name";
                dgvPeopleInfo.Columns[6].HeaderText = "Gender";
                dgvPeopleInfo.Columns[7].HeaderText = "Date Of Birth";
                dgvPeopleInfo.Columns[8].HeaderText = "Nationality";
                dgvPeopleInfo.Columns[9].HeaderText = "Phone";
                dgvPeopleInfo.Columns[10].HeaderText = "Email";
            }


        }

        private void cmbPersonFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilter.Visible = (cmbPersonFilter.SelectedIndex != 0);

            if(txtFilter.Visible )
            {
                txtFilter.Text = "";
                txtFilter.Focus();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void addNewPersonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddEditPerson frm = new frmAddEditPerson(-1);
            frm.ShowDialog();
            _RefreshPeopleList();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddEditPerson frm = new frmAddEditPerson((int)dgvPeopleInfo.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            _RefreshPeopleList();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PersonID = (int)dgvPeopleInfo.CurrentRow.Cells[0].Value;
            string ImagePath = "";

            if (MessageBox.Show($"Are you sure you want to delete person [{PersonID}]", "Confirm Delete", MessageBoxButtons.OKCancel, MessageBoxIcon.Information) == DialogResult.OK)
            {
                if(!clsPeople.IsPersonReferenced(PersonID))
                {
                    if(clsPeople.IsPersonExistByID(PersonID))
                    {
                        ImagePath = clsPeople.FindPersonInfoByID(PersonID).ImagePath;
                        if (clsPeople.DeletePerson(PersonID))
                        {
                            MessageBox.Show("Person Deleted Successfully.", "Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            File.Delete(ImagePath);
                        }

                    }
                    else
                    {
                            MessageBox.Show("Person was not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    }

                }
                else
                {
                        MessageBox.Show("Person Was not deleted because it has data linked to it.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }

            _RefreshPeopleList();

        }

        static DataView PeopleDataView = new DataView();
        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            if (txtFilter.Text == "")
            {
                PeopleDataView.RowFilter = "1=1";

            }
            else
            {
                switch (cmbPersonFilter.Text)
                {
                    case "Person ID":
                        {
                            PeopleDataView.RowFilter = $"PersonID = {Convert.ToInt32(txtFilter.Text)}";
                            break;
                        }
                    case "National No":
                        {
                            PeopleDataView.RowFilter = $"NationalNo Like '{txtFilter.Text}%'";
                            break;
                        }
                    case "First Name":
                        {
                            PeopleDataView.RowFilter = $"FirstName Like '{txtFilter.Text}%'";
                            break;
                        }
                    case "Second Name":
                        {
                            PeopleDataView.RowFilter = $"SecondName Like '{txtFilter.Text}%'";
                            break;
                        }
                    case "Third Name":
                        {
                            PeopleDataView.RowFilter = $"ThirdName Like '{txtFilter.Text}%'";
                            break;
                        }
                    case "Last Name":
                        {
                            PeopleDataView.RowFilter = $"LastName Like '{txtFilter.Text}%'";
                            break;
                        }
                    case "Nationality":
                        {
                            PeopleDataView.RowFilter = $"Nationality Like '{txtFilter.Text}%'";
                            break;
                        }
                    case "Gender":
                        {
                            PeopleDataView.RowFilter = $"Gender Like '{txtFilter.Text}%'";
                            break;
                        }
                    case "Phone":
                        {
                            PeopleDataView.RowFilter = $"Phone Like '{txtFilter.Text}%'";
                            break;
                        }
                    case "Email":
                        {
                            PeopleDataView.RowFilter = $"Email Like '{txtFilter.Text}%'";
                            break;
                        }


                }
            }

            
            lblCountRecords.Text = "#Records: " + dgvPeopleInfo.RowCount.ToString();
        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            switch(cmbPersonFilter.Text)
            {
                case "Person ID":
                    {
                        if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                            e.Handled = true; // prevent character BEFORE it appears
                        
                        break;
                    }
            }
        }

        private void sendEmailToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This Method has not impemented yet");
        }

        private void phoneCallToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This Method has not impemented yet");

        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPersonDetails frm = new frmPersonDetails((int)dgvPeopleInfo.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            _RefreshPeopleList();
        }
    }
}
