using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVD_ORD.Models
{
    public class Event
    {
        public int EventID { get; set; }
        public DateTime EventDate { get; set; }
        public string EventDescription { get; set; }
        public int CaseID { get; set; }
        public int? EmployeeID { get; set; }
    }
}

