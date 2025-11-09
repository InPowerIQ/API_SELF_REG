/*                         
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			        When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Muthupandi K, Vignesh AB                    10-APR-2023              		    Initial
Thangadurai A                               27-sep-2024              		    Added SourceType column in DtoManageSelfRegPasswordOutModel for myORCHR app.
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/

using DAL_SELF_REG.Models;
using System.Collections.ObjectModel;
using Oracle.ManagedDataAccess.Client;
using System.Data;
using DAL_SELF_REG.Extension;
using DAL_SELF_REG.PII_Services;
using DAL_SELF_REG.AES_Services;
using DAL_SELF_REG.OracleConnectionServices;

namespace DAL_SELF_REG.Services
{
    public class CreatePasswordDAL
    {
        public Tuple<string, DtoManageSelfRegPasswordOutModel> ManageSelfRegPassword(DtoManageSelfRegPasswordInModel dtoManageSelfRegPasswordInModel, string SuccessLoginURL)
        {
            try
            {
                DtoManageSelfRegPasswordOutModel dtoManageSelfRegPasswordOutModel = new();
                string message = "";
                string decHdrId = string.Empty;

                using (OracleDB oracle = new OracleDB())
                {
                    using (PIIDecryption pII = new(AESEncrypt.getPIIKeys(dtoManageSelfRegPasswordInModel.Token).apiPvtKey, dtoManageSelfRegPasswordInModel.Token))
                    {
                        oracle.oraCmd = new OracleCommand(Procedures.MNG_SEL_REG_USER_PWD, oracle.oraCon);
                        oracle.oraCmd.BindByName = true;
                        oracle.oraCmd.CommandType = CommandType.StoredProcedure;
                        oracle.oraCmd.Parameters.Add("P_TFA_TOKEN", OracleDbType.Varchar2).Value = dtoManageSelfRegPasswordInModel.Token;
                        oracle.oraCmd.Parameters.Add("P_PASSWORD", OracleDbType.Varchar2, 40).Value = dtoManageSelfRegPasswordInModel.Password;
                        oracle.oraCmd.Parameters.Add("P_BASE_URL", OracleDbType.Varchar2, 60).Value = SuccessLoginURL;
                        oracle.oraCmd.Parameters.Add("P_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                        oracle.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                        oracle.oraCmd.CommandTimeout = 0;
                        oracle.oraAdp = new OracleDataAdapter(oracle.oraCmd);
                        oracle.oraAdp.Fill(oracle.dt);
                        message = oracle.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                    }
                    if (message == "SUCCESS")
                    {
                        if (oracle.dt.Rows.Count > 0)
                        {
                            dtoManageSelfRegPasswordOutModel.URL = oracle.dt.Rows[0]["URL"] == DBNull.Value ? null : oracle.dt.Rows[0]["URL"].ToString();
                            dtoManageSelfRegPasswordOutModel.SourceType = oracle.dt.Rows[0]["source_type"] == DBNull.Value ? null : oracle.dt.Rows[0]["source_type"].ToString();
                        }
                    }
                }
                return new Tuple<string, DtoManageSelfRegPasswordOutModel>(message, dtoManageSelfRegPasswordOutModel);

            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoManageSelfRegPasswordInModel.Token);
                return null;
            }
        }
    }
}
