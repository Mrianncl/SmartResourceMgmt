using System;
using System.Data;
using System.Data.OleDb;
using SmartResourceMgmt.Helpers;

namespace SmartResourceMgmt.Services
{
    public class ReportService
    {
        private readonly AccessDbHelper _db; //db is just an object of accessdb helper

        public ReportService(AccessDbHelper db)
        {
            _db = db; //this costructor is for initializing the helper object _db
        }
        /// <summary>
        /// read operation: retrieves monthly report for resource usage per department and resource type.
        /// </summary>
        public DataTable GetMonthlyReport(int month, int year) //method 1 below is our SWL query to calculates total resource usage per resource type
        { 
            string query = @"
                SELECT 
                    d.DeptName AS Department,
                    rt.TypeName AS ResourceType,
                    SUM(rl.Amount) AS TotalUsage
                FROM 
                    (ResourceLogs rl 
                    INNER JOIN Departments d ON rl.DepartmentID = d.ID) 
                    INNER JOIN ResourceTypes rt ON rl.ResourceTypeID = rt.ID
                WHERE 
                    DatePart('m', rl.LoggedAt) = ? 
                    AND DatePart('yyyy', rl.LoggedAt) = ?
                GROUP BY 
                    d.DeptName, rt.TypeName
            ";
            // uses parameterized query to prevent SQL injection and allow reuse for any month/year
            //uses inner join  for combining 3 tables
            //used sum for the gagregate funciton
            //group  by for filtering which
            //and where for the condition filter by month and year

            OleDbParameter[] parameters =
            {
                new OleDbParameter("?", month),
                new OleDbParameter("?", year)
            };

            //so this is just a safe way to pass the values from the method get monthly report to the database
            //we used a placeholder for it

            return _db.ExecuteQuery(query, parameters); //execute wuery because this is at the end and no crud is done it only needs select sql
        }
    }
}
