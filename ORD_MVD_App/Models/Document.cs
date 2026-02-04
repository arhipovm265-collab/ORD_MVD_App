using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVD_ORD.Models
{
    public class Document
    {
        public int DocumentID { get; set; }
        public int CaseID { get; set; }
        public string DocumentType { get; set; }
        public string FilePath { get; set; }
        public DateTime UploadDate { get; set; }
    }
}

