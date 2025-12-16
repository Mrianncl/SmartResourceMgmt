using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;


/// <summary>
/// represents a department in the system.
/// we used public setters and getters in order to integrate encapsulation 
/// encapsulation is applied to the properties which providing access to the department’s data while hiding the internal details.
/// polymorphism is applied in the override of toString to return the department name.
/// </summary>
namespace SmartResourceMgmt.Models
{
    public class Department
    {
        public int Id { get; set; }
        public string DeptName { get; set; } //encapsulation is applied to properties
        public string Description { get; set; }
        public override string ToString() => DeptName;//polymorphism is applied here because it overrides to reutrn deptname 
    }
}