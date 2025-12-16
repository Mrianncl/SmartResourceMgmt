using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SmartResourceMgmt.Services;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace SmartResourceMgmt
{
    public partial class frmDashboard : Form
    {
        private int _currentUserId;
        public frmDashboard(int userId)
        {
            InitializeComponent();
            _currentUserId = userId;
        
        }

        private void frmDashboard_Load(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
        }

        private void button2_Click(object sender, EventArgs e)
        {
            frmResourceType resTypeForm = new frmResourceType(_currentUserId);
            resTypeForm.Show();
            this.Hide();
        }

        private void btnDepartments_Click(object sender, EventArgs e)
        {
            frmMain deptForm = new frmMain(_currentUserId);
            deptForm.Show();
            this.Hide();
        }

        private void btnResourceLogs_Click(object sender, EventArgs e)
        {
            frmResourceLogs logsForm = new frmResourceLogs(_currentUserId);
            logsForm.Show();
            this.Hide();
        }
    }
}
