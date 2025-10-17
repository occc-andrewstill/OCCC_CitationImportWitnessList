using NLog;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OCCC_CitationImportWitnessList.Model;

namespace OCCC_CitationImportWitnessList.DAL
{
    public class WriteWitnessListDocs
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();
        public void WriteDocsToDB(List<WitnessListDoc> witnessListDocs)
        {
            logger.Info("Begin WriteDocsToDB");

            SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["OdyClerkInternal"].ConnectionString);
            string sql = "TrafficCitation_WitnessListDocInsert";

            using (conn)
            {
                foreach (WitnessListDoc witnessListDoc in witnessListDocs)
                {
                    try
                    {

                        conn.Open();

                        SqlCommand cmd = new SqlCommand(sql, conn);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@VendorAgencyID", SqlDbType.Int).Value = Convert.ToInt32(witnessListDoc.VendorAgencyID);
                        cmd.Parameters.Add("@CitationNumber", SqlDbType.VarChar, 50).Value = witnessListDoc.CitationNumber;
                        cmd.Parameters.Add("@SourceFile", SqlDbType.NVarChar, -1).Value = witnessListDoc.SourceFile;
                        cmd.Parameters.Add("@TargetFile", SqlDbType.NVarChar, -1).Value = witnessListDoc.TargetFile;
                        cmd.Parameters.Add("@DocName", SqlDbType.NVarChar, -1).Value = witnessListDoc.DocName;

                        cmd.ExecuteNonQuery();                     

                        conn.Close();
                    }

                    catch (Exception e)
                    {
                        logger.Error(e, "Error has occurred writing Witness List Docs to DB");
                    }
                }
            }

            logger.Info("End WriteDocsToDB");
        }
    }
}
