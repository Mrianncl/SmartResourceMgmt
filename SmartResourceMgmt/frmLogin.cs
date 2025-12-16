using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SmartResourceMgmt.Helpers;
using SmartResourceMgmt.Services;

namespace SmartResourceMgmt
{
    public partial class frmLogin : Form
    {
        private readonly UserService _userService;
        private readonly AccessDbHelper _dbHelper; //Class and field modifiers
        public frmLogin()
        {
            InitializeComponent(); //to setup and create the helper and user manager objects
            _dbHelper = new AccessDbHelper();
            _userService = new UserService(_dbHelper);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string password = txtPass.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter username and password!");
                return;
            }

            if (_userService.Login(username, password, out string role, out string fullName))
            {
                
                int userId = _userService.GetUserId(username); //fetch users id from database
                frmDashboard dashboard = new frmDashboard(userId); //creates 
                dashboard.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid username or password!");
            }
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            frmRegister registerForm = new frmRegister(this); //reference to the login form
            registerForm.Show();
            this.Hide();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {

        }
    }
}
