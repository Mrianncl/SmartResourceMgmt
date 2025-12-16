using SmartResourceMgmt.Helpers;
using SmartResourceMgmt.Models;
using System.Collections.Generic;
using System.Data;

namespace SmartResourceMgmt.Services
{
    public class UserService
    {
        private readonly AccessDbHelper _db;

        public UserService(AccessDbHelper dbHelper)
        {
            _db = dbHelper;
        }

        // LOGIN
        /// <summary>
        /// login operation: verifies user credentials
        ///  centralizes db logic for reusability and easy maintenance
        /// </summary>
        public bool Login(string username, string password, out string role, out string fullName)
        {
            role = "";  //initialize out parameters empty values
            fullName = "";

            // make sure  AccessDbHelper has HashPassword method
            // hash password for security and this has always been a security standard to avoid storing plain passwords
            string hashedPassword = _db.HashPassword(password);
            string query = $"SELECT * FROM Users WHERE Username='{username}' AND Password='{hashedPassword}'";
            //string interpolation 
            DataTable dt = _db.ExecuteQuery(query); //then it runs the quwry

            if (dt.Rows.Count > 0)
            {
                role = dt.Rows[0]["UserRole"].ToString();
                fullName = dt.Rows[0]["FullName"].ToString();
                return true;
            }

            return false;
        }

        // REGISTER
        /// <summary>
        /// create operation: registers a new user in the database.
        /// </summary>
        /// <param name="username">username input</param>
        /// <param name="password">password input</param>
        /// <param name="fullName">full name input</param>
        /// <param name="userRole">role of the user</param>
        /// <returns>true if registration succeeded, false otherwise</returns>
        public bool Register(string username, string password, string fullName, string userRole)
        {
            string hashedPassword = _db.HashPassword(password);

            string query = $"INSERT INTO Users ([Username], [Password], [FullName], [UserRole]) " +
                           $"VALUES ('{username}', '{hashedPassword}', '{fullName}', '{userRole}')";

            return _db.ExecuteNonQuery(query) > 0;
        }

        // GET ALL USERS
        /// <summary>
        /// read operation: retrieves all users from the database.
        /// </summary>
        /// <returns>list of user objects</returns>
        public List<User> GetAllUsers()
        {
            var dt = _db.ExecuteQuery("SELECT * FROM Users");
            var list = new List<User>();

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new User
                {
                    Id = int.Parse(row["Id"].ToString()),
                    Username = row["Username"].ToString(),
                    Password = row["Password"].ToString(),
                    FullName = row["FullName"].ToString(),
                    UserRole = row["UserRole"].ToString()
                });
            }

            return list;
        }

        // GET USER ID (optional, for logging)
        public int GetUserId(string username)
        {
            var dt = _db.ExecuteQuery($"SELECT Id FROM Users WHERE Username='{username}'");
            if (dt.Rows.Count > 0)
                return int.Parse(dt.Rows[0]["Id"].ToString());
            return 0;
        }
    }
}
