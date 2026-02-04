using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVD_ORD.Models
{
    public class EmployeeCaseAssignment
    {
        public int EmployeeCaseID { get; set; }
        public int EmployeeID { get; set; }
        public int CaseID { get; set; }
        public string RoleInCase { get; set; }
    }
}

