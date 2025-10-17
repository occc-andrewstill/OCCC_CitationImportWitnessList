using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NLog;
using OCCC_CitationImportWitnessList.Model;
using OCCC_CitationImportWitnessList.DAL;

namespace OCCC_CitationImportWitnessList.BLL
{
    public class TaskManager
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();

        public void Run()
        {
            Console.WriteLine("The Witness List Application is running...");

            logger.Info("Begin Witness List Application");

            FileCopy fileTransfer = new FileCopy();
            GetFilesToCopy getFilesToCopy = new GetFilesToCopy();   

            List<AgencyConfig> activeAgencyConfigList = new GetActiveAgencies().GetActiveAgencyConfigs();

            logger.Info($"Number of active agencies to process: {activeAgencyConfigList.Count}");

            foreach (AgencyConfig currentAgencyConfig in activeAgencyConfigList)
            {                
                logger.Info($"Processing agency: {currentAgencyConfig.AgencyName}");

                try
                {
                    List<string> courtInfoFilesToCopy = getFilesToCopy.FindCourtInfoDocs(currentAgencyConfig.SourceFolder, currentAgencyConfig.CourtInfoPrefix);
                    courtInfoFilesToCopy = getFilesToCopy.RemoveDuplicateCourtInfoDocs(courtInfoFilesToCopy, currentAgencyConfig.TargetFolder);

                    logger.Debug($"Number of files to copy for agency {currentAgencyConfig.AgencyName}: {courtInfoFilesToCopy.Count}");

                    List<WitnessListDoc> currentAgencyWitnessListDocs = fileTransfer.CopyFilesToWitnessListFolder(courtInfoFilesToCopy, currentAgencyConfig);   
                    
                    if (currentAgencyWitnessListDocs.Count > 0)
                    {
                        WriteWitnessListDocs writeWitnessListDocs = new WriteWitnessListDocs();
                        writeWitnessListDocs.WriteDocsToDB(currentAgencyWitnessListDocs);
                    }
                    else
                    {
                        logger.Info($"No files found to process for agency: {currentAgencyConfig.AgencyName}");
                    }
                }
                catch (Exception ex)
                {
                    logger.Error(ex, $"An error has occurred processing agency: {currentAgencyConfig.AgencyName}");
                }
            }

            Console.WriteLine("Done!");
            Console.ReadLine();
        }
    }
}
