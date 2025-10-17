using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OCCC_CitationImportWitnessList.Model
{
    public class AgencyConfig
    {
        public int RecordID { get; set; }
        public int VendorAgencyID { get; set; }
        public string AgencyName { get; set; }  
        public string CourtInfoPrefix { get; set; }
        public string SourceFolder { get; set; }
        public string TargetFolder { get; set; }
        public bool Active { get; set; }
    }
}
