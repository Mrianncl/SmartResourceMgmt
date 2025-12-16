using System;
using System.Windows.Forms;
using System.Data.OleDb;
using SmartResourceMgmt.Helpers;
using SmartResourceMgmt.Models;
using SmartResourceMgmt.Services;


namespace SmartResourceMgmt
{
    public partial class frmRegister : Form
    {
        private readonly frmLogin _loginForm;
        private readonly UserService _userService;


        /// <summary>
        /// initializes the register form
        /// sets up reference to the login form for navigation
        /// creates an instance of user service for database operations
        /// populates role combo box with default values
        /// </summary>
        public frmRegister(frmLogin callingForm)
        {
            InitializeComponent();
            _loginForm = callingForm;
            _userService = new UserService(new AccessDbHelper());

            cmbRole.Items.Add("Admin");
            cmbRole.Items.Add("User");
            cmbRole.SelectedIndex = 0;
        }
       

        private void cmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtFullName_TextChanged(object sender, EventArgs e)
        {

        }

      
        private void btnRegister_Click(object sender, EventArgs e)
        {
         
        }

        /// <summary>
        /// handle user registration
        /// validates input and calls user service register method
        /// </summary>
        private void btnRegister_Click_1(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            string fullName = txtFullName.Text.Trim();
            string role = cmbRole.SelectedItem.ToString();

            if (_userService.Register(username, password, fullName, role))
            {
                MessageBox.Show("Registration successful!");
                this.Hide();
                _loginForm.Show(); // optional: go back to login
            }
            else
            {
                MessageBox.Show("Registration failed!");
            }
        }

        private void frmRegister_Load(object sender, EventArgs e)
        {

        }
    }
}



