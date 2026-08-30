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
    public partial class frmManageUsers : Form
    {
        public frmManageUsers()
        {
            InitializeComponent();
        }

        static DataView UsersDataView = new DataView();
        private void _RefershUsersList()
        {
            DataTable dt = clsUsers.GetAllUsers();
            UsersDataView = dt.DefaultView;
            dgvUsersInfo.DataSource = UsersDataView;
            lblTotalRecordCount.Text = $"# Records: {dgvUsersInfo.RowCount.ToString()}";
        }
        private void frmManageUsers_Load(object sender, EventArgs e)
        {
            cmbFilterUsers.Items.Add("None");
            cmbFilterUsers.Items.Add("User ID");
            cmbFilterUsers.Items.Add("UserName");
            cmbFilterUsers.Items.Add("Person ID");
            cmbFilterUsers.Items.Add("Full Name");
            cmbFilterUsers.Items.Add("Is Active");
            cmbFilterUsers.SelectedIndex = 0;

            cmbFilterIsActive.Items.Add("All");
            cmbFilterIsActive.Items.Add("Yes");
            cmbFilterIsActive.Items.Add("No");
            cmbFilterIsActive.SelectedIndex = 0;

            _RefershUsersList();

            if(dgvUsersInfo.Rows.Count > 0 )
            {
                dgvUsersInfo.Columns[0].HeaderText = "User ID";
                dgvUsersInfo.Columns[1].HeaderText = "Person ID";
                dgvUsersInfo.Columns[2].HeaderText = "Full Name";
                dgvUsersInfo.Columns[3].HeaderText = "User Name";
                dgvUsersInfo.Columns[4].HeaderText = "Is Active";
            }

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAdddNewUser_Click(object sender, EventArgs e)
        {
            frmAddEditUser frm = new frmAddEditUser(-1);
            frm.ShowDialog();
            _RefershUsersList();
        }

        private void cmbFilterUsers_SelectedIndexChanged(object sender, EventArgs e)
        {

            UsersDataView.RowFilter = "";
            txtFilterUsers.Text = "";
            
            if (cmbFilterUsers.SelectedIndex == 5)
            {
                txtFilterUsers.Visible = false;
                cmbFilterIsActive.Visible = true;
                cmbFilterIsActive.Focus();
                cmbFilterIsActive.SelectedIndex = 0;

            }
            else
            {
                
                txtFilterUsers.Visible = (cmbFilterUsers.Text != "None");
                cmbFilterIsActive.Visible = false;

                txtFilterUsers.Focus();

            }

            


        }

        private void txtFilterUsers_TextChanged(object sender, EventArgs e)
        {
            if(txtFilterUsers.Text == "" || cmbFilterUsers.Text == "None")
            {
                UsersDataView.RowFilter = "";
            }
            else
            {
                switch(cmbFilterUsers.Text)
                {
                    case "User ID":
                        {
                            UsersDataView.RowFilter = $"UserID = {Convert.ToInt32(txtFilterUsers.Text)}";
                            break;
                        }
                    case "UserName":
                        {
                            UsersDataView.RowFilter = $"UserName LIKE '{txtFilterUsers.Text}%'";
                            break;
                        }
                    case "Person ID":
                        {
                            UsersDataView.RowFilter = $"PersonID = {Convert.ToInt32(txtFilterUsers.Text)}";
                            break;
                        }
                    case "Full Name":
                        {
                            UsersDataView.RowFilter = $"FullName LIKE '{txtFilterUsers.Text}%'";
                            break ;
                        }
                    

                }
            }

            lblTotalRecordCount.Text = $"# Records: {dgvUsersInfo.RowCount.ToString()}";
        }

        private void cmbFilterIsActive_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cmbFilterIsActive.Text == "All")
            {
                UsersDataView.RowFilter = "1=1";
            }
            else if(cmbFilterIsActive.Text == "Yes")
            {
                UsersDataView.RowFilter = $"IsActive = 1";
            }
            else
            {
                UsersDataView.RowFilter = $"IsActive = 0";
            }
            lblTotalRecordCount.Text = $"# Records: {dgvUsersInfo.RowCount.ToString()}";

        }

        private void txtFilterUsers_KeyPress(object sender, KeyPressEventArgs e)
        {
            switch(cmbFilterUsers.Text)
            {
                case "Person ID":
                    {
                        if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                            e.Handled = true; // prevent character BEFORE it appears

                        break;
                    }
                case "User ID":
                    {
                        if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                            e.Handled = true; // prevent character BEFORE it appears

                        break;
                    }
            }
        }

        private void addNewUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddEditUser frm = new frmAddEditUser(-1);
            frm.ShowDialog();
            _RefershUsersList();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddEditUser frm = new frmAddEditUser((int)dgvUsersInfo.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            _RefershUsersList(); // or frmfrmManageUsers_Load(null, null)
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(clsUsers.DeleteUser((int)dgvUsersInfo.CurrentRow.Cells[0].Value))
            {
                MessageBox.Show("User Deleted Successfully", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("User Is Not Deleted due data conected to it.", "Faild", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            _RefershUsersList();

        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmChangePassword frm = new frmChangePassword((int)dgvUsersInfo.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUserInfo frm = new frmUserInfo((int)dgvUsersInfo.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }
    }
}
