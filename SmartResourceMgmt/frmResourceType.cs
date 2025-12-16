using System;
using System.Data;
using System.Windows.Forms;
using System.Data.OleDb;
using SmartResourceMgmt.Helpers;
using SmartResourceMgmt.Services;
using SmartResourceMgmt.Models;

namespace SmartResourceMgmt
{
    public partial class frmResourceType : Form
    {                   //object ng service class 
        private readonly ResourceTypeService _resTypeService; //clas sand objects as usual
        private readonly int _currentUserId;

        //for stability
        public frmResourceType(int currentUserId) //user id is passed for idenitfication
        {
            InitializeComponent(); //below is to create an object of accessdb helper class
            var dbHelper = new AccessDbHelper(); //var is for automatically setting the type and this object is needed especially for database conneciton
            _resTypeService = new ResourceTypeService(dbHelper); //which is why dbhelper is passed to constructor of sresource type service
            LoadResourceTypes();
        }
        

        private void frmResourceType_Load(object sender, EventArgs e)
        {
            LoadResourceTypes(); //autiomtically called when run
        }

        /// <summary>
        /// load all resource types into data grid
        /// </summary>
        private void LoadResourceTypes()
        {
            dataGridView1.DataSource = _resTypeService.GetAllTypes(); //calls the method 1 from resource type services
        }
        private void button4_Click(object sender, EventArgs e)
        {
            frmDashboard dashboardForm = new frmDashboard(_currentUserId);
            dashboardForm.Show();
            this.Hide();
        }
        
        /// <summary>
        /// add a new resource type to the database
        /// </summary>
        private void btnAddResourceType_Click(object sender, EventArgs e)
        {
            string typeName = Microsoft.VisualBasic.Interaction.InputBox("Enter Resource Type:", "Add");
            if (string.IsNullOrEmpty(typeName)) return;

            _resTypeService.AddResourceType(new ResourceType { TypeName = typeName });
            LoadResourceTypes();
        }

        /// <summary>
        /// update the selected resource type in the database
        /// </summary>
        private void tnEditResourceType_Click(object sender, EventArgs e)
        {

            if (dataGridView1.SelectedRows.Count == 0) return;

            int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Id"].Value);
            string currentType = dataGridView1.SelectedRows[0].Cells["TypeName"].Value.ToString();

            string newType = Microsoft.VisualBasic.Interaction.InputBox("Edit Resource Type:", "Edit", currentType);
            if (!string.IsNullOrEmpty(newType))
            {
                _resTypeService.UpdateResourceType(new ResourceType { Id = id, TypeName = newType });
                LoadResourceTypes();
            }
            }
        /// <summary>
        /// delete the selected resource type from the database
        /// </summary>
        private void btnDeleteResourceType_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0) return;

            int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Id"].Value);
            _resTypeService.DeleteResourceType(id);
            LoadResourceTypes();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                txtTypeName.Text = dataGridView1.CurrentRow.Cells["TypeName"].Value.ToString();
            }
        }
    }   
}
