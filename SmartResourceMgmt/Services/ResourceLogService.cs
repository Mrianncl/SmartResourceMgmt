using SmartResourceMgmt.Helpers;
using SmartResourceMgmt.Models;
using System;
using System.Collections.Generic;
using System.Data;

namespace SmartResourceMgmt.Services
{
    public class ResourceLogService
    {
        private readonly AccessDbHelper _db; //holds the database helper object only

        public ResourceLogService(AccessDbHelper dbHelper) //intiializes db variable with the helper class passed in
        {
            _db = dbHelper;
        }

        public List<ResourceLog> GetAllLogs() // public method 1
        {
            var dt = _db.ExecuteQuery("SELECT * FROM ResourceLogs"); //runs sql query
            var list = new List<ResourceLog>();
            foreach (DataRow row in dt.Rows) //here it loops through each rown in database
            {
                list.Add(new ResourceLog //create new resource log object for each row
                {
                    Id = int.Parse(row["Id"].ToString()),
                    DepartmentId = int.Parse(row["DepartmentId"].ToString()),
                    ResourceTypeId = int.Parse(row["ResourceTypeId"].ToString()),
                    Amount = double.Parse(row["Amount"].ToString()),
                    LoggedAt = DateTime.Parse(row["LoggedAt"].ToString()),
                    CreatedBy = int.Parse(row["CreatedBy"].ToString() == "" ? "0" : row["CreatedBy"].ToString()),
                    Notes = row["Notes"].ToString()
                });
            }
            return list;
        }

        public bool AddLog(ResourceLog log) //method 2; access modifier bec other classes can add 
        {
            string q = $"INSERT INTO ResourceLogs (DepartmentId, ResourceTypeId, Amount, LoggedAt, CreatedBy, Notes) " +
                       $"VALUES ({log.DepartmentId}, {log.ResourceTypeId}, {log.Amount}, #{log.LoggedAt}#, {log.CreatedBy}, '{log.Notes}')";
            return _db.ExecuteNonQuery(q) > 0; 
        } //here it will be used later in resource log form for inserting 

        public bool DeleteLog(int id) //method 3
        {
            string q = $"DELETE FROM ResourceLogs WHERE Id={id}";
            return _db.ExecuteNonQuery(q) > 0;
        }
    }
}
