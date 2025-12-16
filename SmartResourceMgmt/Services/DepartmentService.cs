using SmartResourceMgmt.Helpers;
using SmartResourceMgmt.Models;
using System.Collections.Generic;
using System.Data;

namespace SmartResourceMgmt.Services
{
    public class DepartmentService
    {
        private readonly AccessDbHelper _db; //inside class only dept service can use this 

        public DepartmentService(AccessDbHelper dbHelper)  //initializing so it cna be called by methods later
        {
            _db = dbHelper; //object of my helper class accessdbhelper initializing was done so the crud can use all the methods inside; encapsulation
        }

        /// <summary>
        /// read operation: retrieves all departments from the database.
        /// </summary>
        /// <returns>list of department objects</returns>
        public List<Department> GetAllDepartments() //method 1
        {
            var dt = _db.ExecuteQuery("SELECT * FROM Departments");
            var list = new List<Department>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new Department //converts database rows into objects
                {
                    Id = int.Parse(row["Id"].ToString()),
                    DeptName = row["DeptName"].ToString(),
                    Description = row["Description"].ToString()
                });
            }
            return list;
        }



        /// <summary>
        /// create operation: adds a new department to the database.
        /// </summary>
        /// <param name="dept">department object to add</param>
        /// <returns>true if insert succeeded, false otherwise</returns>
        public Department GetById(int id) //method 2
        {
            return GetAllDepartments().Find(d => d.Id == id);
        }    //validates and organizes data

        public bool AddDepartment(Department dept) //ADD method 3
        { //here builds sql query
            string q = $"INSERT INTO Departments (DeptName, Description) VALUES ('{dept.DeptName}', '{dept.Description}')";
            return _db.ExecuteNonQuery(q) > 0;
        }
        /// <summary>
        /// update operation: updates an existing department in the database.
        /// </summary>
        /// <param name="dept">department object with updated values</param>
        /// <returns>true if update succeeded, false otherwise</returns>
        public bool UpdateDepartment(Department dept) //UPDATE method 4
        {
            string q = $"UPDATE Departments SET DeptName='{dept.DeptName}', Description='{dept.Description}' WHERE Id={dept.Id}";
            return _db.ExecuteNonQuery(q) > 0; 
        }

        /// <summary>
        /// delete operation: deletes a department from the database.
        /// </summary>
        /// <param name="id">id of the department to delete</param>
        /// <returns>true if delete succeeded, false otherwise</returns>
        public bool DeleteDepartment(int id) //DELETE method 5
        {
            string q = $"DELETE FROM Departments WHERE Id={id}";
            return _db.ExecuteNonQuery(q) > 0;
        }
    }
}


// pag open nasa access db helper class lang pero i can still call the database c onnection overall sa other sevrices since i dont want my forms to handle complex logic so we put servcie sas our middle layer