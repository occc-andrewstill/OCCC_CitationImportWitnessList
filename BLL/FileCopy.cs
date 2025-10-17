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
    public class FileCopy
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();
        public List<WitnessListDoc> CopyFilesToWitnessListFolder(List<string> courtInfoFilesToCopy, AgencyConfig currentAgencyConfig)
        {
            logger.Info("Begin CopyFilesToWitnessListFolder");

            List<WitnessListDoc> witnessListDocs = new List<WitnessListDoc>();

            string sourcePath = currentAgencyConfig.SourceFolder;
            string targetPath = currentAgencyConfig.TargetFolder;
            string fileName, citationNumber = "";

            try
            {
                foreach (string fileToCopy in courtInfoFilesToCopy)
                {
                    WitnessListDoc currentWitnessListDoc = new WitnessListDoc();

                    fileName = Path.GetFileName(fileToCopy);
                    string destFile = Path.Combine(targetPath, fileName);

                    File.Copy(fileToCopy, destFile, true);

                    citationNumber = fileName.Replace(".pdf", "");
                    citationNumber = citationNumber.Replace(currentAgencyConfig.CourtInfoPrefix, "");

                    currentWitnessListDoc.VendorAgencyID = currentAgencyConfig.VendorAgencyID;
                    currentWitnessListDoc.CitationNumber = citationNumber;
                    currentWitnessListDoc.SourceFile = fileToCopy;
                    currentWitnessListDoc.TargetFile = destFile;
                    currentWitnessListDoc.DocName = fileName;

                    witnessListDocs.Add(currentWitnessListDoc);
                }
            }
            catch (Exception e)
            {
                logger.Error(e, "Error has occurred copying files to Witness List folder");
            }

            logger.Info("End CopyFilesToWitnessListFolder");

            return witnessListDocs;
        }
    }
}
