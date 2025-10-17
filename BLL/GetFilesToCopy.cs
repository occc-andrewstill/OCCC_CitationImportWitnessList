using NLog;
using OCCC_CitationImportWitnessList.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OCCC_CitationImportWitnessList.BLL
{
    public class GetFilesToCopy
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();

        public List<String> FindCourtInfoDocs(string localPath, string courtInfoPrefix)
        {
            logger.Info("Begin FindCourtInfoDocs");
            logger.Debug($"Local Path: {localPath}  Court Info Prefix: {courtInfoPrefix}");

            string[] fileEntries = Directory.GetFiles(localPath);
            List<string> filesToCopy = new List<string>();

            foreach (string entry in fileEntries) 
            { 
                if (entry.Contains(courtInfoPrefix))
                {
                    filesToCopy.Add(entry);                    
                }
            }

            logger.Info("End FindCourtInfoDocs");

            return filesToCopy;
        }

        public List<String> RemoveDuplicateCourtInfoDocs(List<string> courtInfoDocs, string remotePath)
        {
            logger.Info("Begin RemoveDuplicateCourtInfoDocs");

            string[] fileEntries = Directory.GetFiles(remotePath);

            foreach (string entry in courtInfoDocs)
            {
                if (fileEntries.Contains(entry))
                {
                    courtInfoDocs.Remove(entry);
                }
            }

            logger.Info("End RemoveDuplicateCourtInfoDocs");

            return courtInfoDocs;
        }
    }
}
