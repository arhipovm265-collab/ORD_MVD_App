using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVD_ORD.Models
{
    public class ActionLog
    {
        public int LogID { get; set; }
        public DateTime ActionDate { get; set; }
        public string ActionDescription { get; set; }
        public int? EmployeeID { get; set; }
        public int CaseID { get; set; }
    }
}

