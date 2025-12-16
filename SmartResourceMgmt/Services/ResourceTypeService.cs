using SmartResourceMgmt.Helpers;
using SmartResourceMgmt.Models;
using System;
using System.Collections.Generic;
using System.Data;

namespace SmartResourceMgmt.Services
{
    public class ResourceTypeService //here public because other class can create an object OF THIS CLASS using var type service = new typeservice (helper) example
    {
        private readonly AccessDbHelper _db; //only for internal use and can only be set once

        public ResourceTypeService(AccessDbHelper dbHelper)
        {
            _db = dbHelper;
        }

        /// <summary>
        /// read operation: retrieves all resource types from the database.
        /// </summary>
        /// <returns>list of resource type objects</returns>
        public List<ResourceType> GetAllTypes() //publci method 1; galing sa database
        {
            var dt = _db.ExecuteQuery("SELECT * FROM ResourceTypes"); //runs sql
            var list = new List<ResourceType>();  //empty list for collection
            foreach (DataRow row in dt.Rows) //loop
            {
                list.Add(new ResourceType //create new object for each row; like obj1 obj 2 
                {
                    Id = Convert.ToInt32(row["Id"]), // c# cannot assign an object to an int
                    TypeName = row["TypeName"].ToString() //para match ung model type
                });
            }
            return list;
        }
        /// <summary>
        /// create operation: adds a new resource type to the database.
        /// </summary>
        /// <param name="type">resource type object to add</param>
        /// <returns>true if insert succeeded, false otherwise</returns>
        public bool AddResourceType(ResourceType type) //public method 
        {
            string query = $"INSERT INTO ResourceTypes (TypeName) VALUES ('{type.TypeName}')";
            return _db.ExecuteNonQuery(query) > 0;
        }

        /// <summary>
        /// update operation: updates an existing resource type in the database.
        /// </summary>
        /// <param name="type">resource type object with updated values</param>
        /// <returns>true if update succeeded, false otherwise</returns>
        public bool UpdateResourceType(ResourceType type)
        {
            string query = $"UPDATE ResourceTypes SET TypeName='{type.TypeName}' WHERE Id={type.Id}";
            return _db.ExecuteNonQuery(query) > 0;
        }
        /// <summary>
        /// delete operation: deletes a resource type from the database.
        /// </summary>
        /// <param name="id">id of the resource type to delete</param>
        /// <returns>true if delete succeeded, false otherwise</returns>
        public bool DeleteResourceType(int id)
        {
            string query = $"DELETE FROM ResourceTypes WHERE Id={id}";
            return _db.ExecuteNonQuery(query) > 0;
        }
    }
}
