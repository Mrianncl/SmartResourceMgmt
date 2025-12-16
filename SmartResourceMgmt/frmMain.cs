using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SmartResourceMgmt.Services;
using SmartResourceMgmt.Models;
using SmartResourceMgmt;
using SmartResourceMgmt.Helpers;



namespace SmartResourceMgmt
{
    public partial class frmMain : Form       //sa baba cllas and fields 
    {
        private readonly AccessDbHelper _dbHelper;
        private readonly DepartmentService _deptService;
        private readonly int _currentUserId;

        /// <summary>
        /// initializes the main form
        /// stores the current user id
        /// creates an instance of accessdbhelper for database connection
        /// creates an instance of departmentservice for department operations
        /// </summary>
        public frmMain(int userId) //constructor
        {
            InitializeComponent();  //this is just for setting up form controls
            _currentUserId = userId; //for storing 
            _dbHelper = new AccessDbHelper();          // create db helper instance
            _deptService = new DepartmentService(_dbHelper); // pass db helper sa service
        }
         private void FrmMain_Load(object sender, EventArgs e)
        {
            LoadDepartments();
        }
        private void LoadDepartments()
        {
            try
            {
                var departments = _deptService.GetAllDepartments();
                dgvDepartments.DataSource = departments;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading departments: " + ex.Message);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void btnLoadDepartments_Click(object sender, EventArgs e)
        {
            LoadDepartments();
        }

        /// <summary>
        /// adds a new department to the database using input from the user
        /// reloads the department list after successful addition
        /// </summary>
        private void btnAddDepartment_Click(object sender, EventArgs e)
        {
            string name = Microsoft.VisualBasic.Interaction.InputBox("Enter Department Name:", "Add Department");
            string desc = Microsoft.VisualBasic.Interaction.InputBox("Enter Description:", "Add Department");

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Department name cannot be empty!");
                return;
            }

            try
            {
                Department dept = new Department { DeptName = name, Description = desc };
                _deptService.AddDepartment(dept);
                MessageBox.Show("Department added successfully!");
                LoadDepartments();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding department: " + ex.Message);
            }
        }

        /// <summary>
        /// edits the selected department in the datagridview
        /// updates the database and reloads the list
        /// </summary>
        private void btnEditDepartment_Click(object sender, EventArgs e)
        {
            if (dgvDepartments.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a row to edit.");
                return;
            }
            int id = Convert.ToInt32(dgvDepartments.SelectedRows[0].Cells["Id"].Value);
            string currentName = dgvDepartments.SelectedRows[0].Cells["DeptName"].Value.ToString();
            string currentDesc = dgvDepartments.SelectedRows[0].Cells["Description"].Value.ToString();
            string newName = Microsoft.VisualBasic.Interaction.InputBox("Edit Department Name:", "Edit Department", currentName);
            string newDesc = Microsoft.VisualBasic.Interaction.InputBox("Edit Description:", "Edit Department", currentDesc);

            if (string.IsNullOrEmpty(newName))
            {
                MessageBox.Show("Name cannot be empty!");
                return;
            }

            try
            {
                Department dept = new Department { Id = id, DeptName = newName, Description = newDesc };
                _deptService.UpdateDepartment(dept);
                MessageBox.Show("Department updated successfully!");
                LoadDepartments();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating department: " + ex.Message);
            }
        }

        /// <summary>
        /// deletes the selected department from the database
        /// reloads the department list after deletion
        /// </summary>
        private void btnDeleteDepartment_Click(object sender, EventArgs e)
        {
            if (dgvDepartments.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a row to delete.");
                return;
            }

            int id = Convert.ToInt32(dgvDepartments.SelectedRows[0].Cells["Id"].Value);
            DialogResult dr = MessageBox.Show("Are you sure you want to delete this department?", "Delete", MessageBoxButtons.YesNo);
            if (dr == DialogResult.No) return;

            try
            {
                _deptService.DeleteDepartment(id);
                MessageBox.Show("Department deleted successfully!");
                LoadDepartments();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting department: " + ex.Message);
            }
        }


        /// <summary>
        /// navigates back to the dashboard form
        /// </summary>
        private void button1_Click(object sender, EventArgs e)
        {
            frmDashboard dashboardForm = new frmDashboard(_currentUserId); // pass current user
            dashboardForm.Show();
            this.Hide();

        }

        private void frmMain_Load_1(object sender, EventArgs e)
        {

        }
    }
}


