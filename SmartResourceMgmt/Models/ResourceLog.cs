using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SmartResourceMgmt.Models;

namespace SmartResourceMgmt.Models
{
    public class ResourceLog
    {
        public int Id { get; set; }
        public int DepartmentId { get; set; }
        public int ResourceTypeId { get; set; }
        public double Amount { get; set; }
        public DateTime LoggedAt { get; set; }
        public int CreatedBy { get; set; }
        public string Notes { get; set; }

    }
}
