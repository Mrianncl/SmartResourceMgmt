using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartResourceMgmt.Models
{
    public class ResourceType
    {
        public int Id { get; set; }
        public string TypeName { get; set; }
        public override string ToString() => TypeName;
    }
}
