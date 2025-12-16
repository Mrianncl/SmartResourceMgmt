using System;
using System.Data;
using System.Data.OleDb;
using System.Security.Cryptography;
using System.Text;
using System.Data;
using System.Data.OleDb;


namespace SmartResourceMgmt.Helpers
{
    public class AccessDbHelper
    {
        private readonly string _connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\vanesa\Downloads\Smart campus resource.accdb;Persist Security Info=False;"; //information ab where my database os 
                                                                                                                                                                                         // this is the connection string for the Access database, we followed lab 9

        /// <summary>
        /// creates and returns a new database connection.
        /// </summary>
        /// <returns>an oledbconnection object</returns>
        public OleDbConnection GetConnection() //connection object created and opened
        {
            return new OleDbConnection(_connectionString); //this is the connection object using the connections tring set above
        }

        /// <summary>
        /// hashes a plain-text password using sha256.
        /// used to securely store user passwords.
        /// </summary>
        /// <param name="password">the plain text password</param>
        /// <returns>sha256 hashed password in lowercase string</returns>
        public string HashPassword(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(password);
                byte[] hash = sha.ComputeHash(bytes);
                return BitConverter.ToString(hash).Replace("-", "").ToLower();
            }
        }
        /// <summary>
        /// executes a select query (read operation) and returns the results as a datatable.
        /// </summary>
        /// <param name="query">the sql select statement</param>
        /// <returns>datatable containing the retrieved records</returns>
        public DataTable ExecuteQuery(string query) //retreive data from database select 
        {
            using (var conn = GetConnection())//we created the connection using the object above and opened it by calling the conn.open below
            {
                conn.Open();
                using (var cmd = new OleDbCommand(query, conn))
                {
                    using (var adapter = new OleDbDataAdapter(cmd)) //oled data adapter to bridge the database and my data table
                    {
                        var dt = new DataTable();
                        adapter.Fill(dt); //to execute the sql
                        return dt;
                    }
                }
            }
        }

        /// <summary>
        /// executes an insert, update, or delete query (create / update / delete operations).
        /// </summary>
        /// <param name="query">the sql statement to modify data</param>
        /// <returns>number of rows affected</returns>
        public int ExecuteNonQuery(string query) //modify data in database like insert/update/delete
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new OleDbCommand(query, conn))
                {
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// executes a select query with parameters (safe read operation to prevent sql injection).
        /// </summary>
        /// <param name="query">the sql select statement</param>
        /// <param name="parameters">array of oledbparameter to safely pass values to the query</param>
        /// <returns>datatable containing the retrieved records</returns>
        public DataTable ExecuteQuery(string query, OleDbParameter[] parameters) //to retrieve data safely using parameters
        {
            DataTable dt = new DataTable(); //we create new objec

            using (OleDbConnection conn = new OleDbConnection(_connectionString))
            {
                conn.Open();
                using (OleDbCommand cmd = new OleDbCommand(query, conn))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);

                    using (OleDbDataAdapter da = new OleDbDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            return dt;
        }










    }
}
