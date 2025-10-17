using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OCCC_CitationImportWitnessList.BLL;

namespace OCCC_CitationImportWitnessList
{
    class Program
    {
        static void Main(string[] args)
        {
            TaskManager taskManager = new TaskManager();
            taskManager.Run();
        }
    }
}
