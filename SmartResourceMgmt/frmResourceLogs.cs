using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;
using SmartResourceMgmt.Models;
using SmartResourceMgmt.Helpers;
using SmartResourceMgmt.Services;

namespace SmartResourceMgmt
{
    public partial class frmResourceLogs : Form
    {
        private readonly int _currentUserId;
        private readonly ResourceLogService _logService;
        private readonly DepartmentService _deptService;
        private readonly ResourceTypeService _resTypeService;

        public frmResourceLogs(int currentUserId)
        {
            InitializeComponent();

            _currentUserId = currentUserId; // Pass the logged-in user ID from login

            var dbHelper = new AccessDbHelper(); //object db class
            _logService = new ResourceLogService(dbHelper); //passed to services 
            _deptService = new DepartmentService(dbHelper);
            _resTypeService = new ResourceTypeService(dbHelper);

            LoadDepartments();
            LoadResourceTypes();
            LoadLogs();
        }

        public frmResourceLogs()
        {
        }
        /// <summary>
        /// load departments into department combo box
        /// </summary>
        private void LoadDepartments()
        {
            cmbDepartment.DataSource = _deptService.GetAllDepartments(); //calls the service methods basiclaly and returns as list of dept objects
            cmbDepartment.DisplayMember = "DeptName"; 
            cmbDepartment.ValueMember = "Id";
        }

        /// <summary>
        /// load resource types into resource type combo box
        /// </summary>
        private void LoadResourceTypes()
        {
            cmbResourceType.DataSource = _resTypeService.GetAllTypes();
            cmbResourceType.DisplayMember = "TypeName";
            cmbResourceType.ValueMember = "Id";
        }

        /// <summary>
        /// load all resource logs into data grid
        /// </summary>
        private void LoadLogs()
        {
            dgvLogs.DataSource = _logService.GetAllLogs(); //reads tapos get method form service tapos returns a list of obj
        }


        /// <summary>
        /// add a new resource log entry
        /// validates input and calls resource log service
        /// </summary>
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbDepartment.SelectedValue == null || cmbResourceType.SelectedValue == null)
            {
                MessageBox.Show("Select Department and Resource Type");
                return;
            }

            if (!double.TryParse(txtAmount.Text.Trim(), out double amount))
            {
                MessageBox.Show("Enter a valid number for Amount");
                return;
            }

            var log = new ResourceLog
            {
                DepartmentId = Convert.ToInt32(cmbDepartment.SelectedValue),
                ResourceTypeId = Convert.ToInt32(cmbResourceType.SelectedValue),
                Amount = amount,
                LoggedAt = dtpDate.Value,
                CreatedBy = _currentUserId, // logged-in user
                Notes = txtNotes.Text.Trim()
            };

            if (_logService.AddLog(log)) //we call log swrvice here which is an object of resourc elog servce
            {
                MessageBox.Show("Log added successfully!"); 
                LoadLogs();
                ClearFields();
            }
            else
            {
                MessageBox.Show("Failed to add log.");
            }
        }



        //priv para only this class can gamit ng methods 

        private void btnBack_Click(object sender, EventArgs e)
        {
            frmDashboard dashboard = new frmDashboard(_currentUserId);
            dashboard.Show();
            this.Hide();
        }


        /// <summary>
        /// delete selected resource log entry
        /// confirms before deletion
        /// </summary>
        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            if (dgvLogs.CurrentRow != null) //just checking
            {                           //because datagrid storee cell values as object not direct
                int id = Convert.ToInt32(dgvLogs.CurrentRow.Cells["Id"].Value); //get selected log sa grid yung actual data na naka store
                if (_logService.DeleteLog(id))                      //value returns an object type 
                {
                    MessageBox.Show("Log deleted successfully!");
                    LoadLogs();
                }
                else
                {
                    MessageBox.Show("Failed to delete log.");
                } //else it wont delete any to prevent error
            }
        }

        //so what happen s in delete is that first it chekc sofc ondiiton is met and
        //then convert the objec tinto an int to be able to get the id of the selected matching row
        //and then the if else is basically accesisng the mthod from reosurc elog s ervice and
        //we passed the current id that was selcted and if theres no matching it will show an erorr
        private void ClearFields() // just a helper method that resets input 
        {
            txtAmount.Clear();
            txtNotes.Clear();
            cmbDepartment.SelectedIndex = 0;
            cmbResourceType.SelectedIndex = 0;
            dtpDate.Value = DateTime.Now;
        }
        private void cmbDepartment_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dtpDate_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dgvLogs_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        /// <summary>
        /// open monthly report form
        /// passes current user id
        /// </summary>
        private void btnMonthlyReport_Click(object sender, EventArgs e)
        {
            frmMonthlyReport reportForm = new frmMonthlyReport(_currentUserId); // pass current user if needed
            reportForm.Show();
        }

        private void frmResourceLogs_Load(object sender, EventArgs e)
        {

        }
    }
}

