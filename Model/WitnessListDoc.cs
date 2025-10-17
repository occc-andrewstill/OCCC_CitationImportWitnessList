using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OCCC_CitationImportWitnessList.Model
{
    public class WitnessListDoc
    {
        public int RecordID { get; set; }
        public int VendorAgencyID { get; set; }
        public string CitationNumber { get; set; }
        public string CaseNumber { get; set; }
        public string SourceFile { get; set; }
        public string TargetFile { get; set; }
        public string DocName { get; set; }
    }
}
