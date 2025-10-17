using OCCC_CitationImportWitnessList.Model;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NLog;
using System.Configuration;

namespace OCCC_CitationImportWitnessList.DAL
{
    public class GetActiveAgencies
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();
        public List<AgencyConfig> GetActiveAgencyConfigs()
        {
            logger.Info("Begin GetActiveAgencyConfigs");

            List<AgencyConfig> agencyConfigList = new List<AgencyConfig>();

            SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["OdyClerkInternal"].ConnectionString);

            string sqlCommand = "TrafficCitation_WitnessListGetActiveAgencyConfigs";

            using (conn)
            {
                try
                {
                    using (SqlDataAdapter da = new SqlDataAdapter())
                    {
                        da.SelectCommand = new SqlCommand(sqlCommand, conn);
                        da.SelectCommand.CommandType = CommandType.StoredProcedure;

                        DataSet ds = new DataSet();
                        da.Fill(ds, "AgencyConfigTable");

                        DataTable dt = ds.Tables["AgencyConfigTable"];

                        foreach (DataRow row in dt.Rows)
                        {
                            AgencyConfig newAgencyConfig = new AgencyConfig();

                            newAgencyConfig.RecordID = Convert.ToInt32(row["RecordID"]);
                            newAgencyConfig.VendorAgencyID = Convert.ToInt32(row["VendorAgencyID"]);
                            newAgencyConfig.AgencyName = row["AgencyName"].ToString();  
                            newAgencyConfig.CourtInfoPrefix = row["CourtInfoPrefix"].ToString();
                            newAgencyConfig.SourceFolder = row["SourceFolder"].ToString();
                            newAgencyConfig.TargetFolder = row["TargetFolder"].ToString();

                            agencyConfigList.Add(newAgencyConfig);
                        }
                    }
                }
                catch (Exception e)
                {
                    logger.Error(e, "Error has occurred retrieving Active Agency Configs");
                }
            }

            logger.Info("End GetActiveAgencyConfigs");

            return agencyConfigList;
        }
    }
}
