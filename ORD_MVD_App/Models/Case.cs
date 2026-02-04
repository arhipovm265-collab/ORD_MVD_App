using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVD_ORD.Models
{
    public class Case
    {
        public int CaseID { get; set; }
        public string CaseNumber { get; set; }
        public string CaseType { get; set; }
        public string CaseStatus { get; set; }
        public string Description { get; set; }
        public DateTime OpenDate { get; set; }
        public DateTime? CloseDate { get; set; }
    }
}

