using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace MVD_ORD.Models
{
    public class Figure
    {
        public int FigureID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string RoleInCase { get; set; }
        public int CaseID { get; set; }
    }
}

