/*--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			        When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Muthupandi K, Vignesh AB                    10-APR-2023              		    Initial
Padmanaban R                    
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/

using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using DAL_SELF_REG.Models;
using Oracle.ManagedDataAccess.Client;
using System.Data;
using DAL_SELF_REG.Extension;
using DAL_SELF_REG.PII_Services;
using DAL_SELF_REG.AES_Services;
using DAL_SELF_REG.OracleConnectionServices;

namespace DAL_SELF_REG.Services
{
    public class EmployeeLoginDAL
    {
        public IHttpContextAccessor CurrentHttpContext { get; set; }
        public IConfiguration Configuration { get; set; }
        public EmployeeLoginDAL(IConfiguration Configuration)
        {
            this.Configuration = Configuration;
        }

        public Tuple<string, DtoSelfRegUserPasswordVerificationOutModel> GetSelfRegUserPasswordVerification(DtoSelfRegUserPasswordVerificationInModel dtoSelfRegUserPasswordVerificationInModel)
        {
            try
            {
                string? message = "";
                DtoSelfRegUserPasswordVerificationOutModel dtoSelfRegUserPasswordVerificationOutModel = new DtoSelfRegUserPasswordVerificationOutModel();

                using (OracleDB oracle = new OracleDB())
                {
                    using (PIIDecryption pII = new(AESEncrypt.getPIIKeys(dtoSelfRegUserPasswordVerificationInModel.Token).apiPvtKey, dtoSelfRegUserPasswordVerificationInModel.Token))
                    {
                        oracle.oraCmd = new OracleCommand(Procedures.SEL_REG_USER_PWD_VER, oracle.oraCon);
                        oracle.oraCmd.BindByName = true;
                        oracle.oraCmd.CommandType = CommandType.StoredProcedure;
                        oracle.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoSelfRegUserPasswordVerificationInModel.Token;
                        oracle.oraCmd.Parameters.Add("P_PASSWORD", OracleDbType.Varchar2, 40).Value = dtoSelfRegUserPasswordVerificationInModel.Password;
                        oracle.oraCmd.Parameters.Add("P_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                        oracle.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                        oracle.oraCmd.CommandTimeout = 0;
                        oracle.oraAdp = new OracleDataAdapter(oracle.oraCmd);
                        oracle.oraAdp.Fill(oracle.ds);
                        message = oracle.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                    }
                    if (message == "SUCCESS")
                    {
                        if (oracle.ds.Tables.Count > 0)
                        {
                            dtoSelfRegUserPasswordVerificationOutModel.Message = oracle.ds.Tables[0].Rows[0]["Message"].ToString();
                        }
                    }
                    else
                    {
                        message = "UNAUTHORIZED";
                    }
                    return new Tuple<string, DtoSelfRegUserPasswordVerificationOutModel>(message, dtoSelfRegUserPasswordVerificationOutModel);
                }
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoSelfRegUserPasswordVerificationInModel.Token);
                return null;
            }
        }

        public string selfRegForgetPassword(DtoBaseInModel dtoSelfRegForgetPasswordInModel)
        {
            try
            {
                string message = "";
                using (OracleDB oracle = new OracleDB())
                {
                    oracle.oraCmd = new OracleCommand(Procedures.SELF_REG_PWD_RESET_REQ, oracle.oraCon);
                    oracle.oraCmd.BindByName = true;
                    oracle.oraCmd.CommandType = CommandType.StoredProcedure;
                    oracle.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2, 4000).Value = dtoSelfRegForgetPasswordInModel.Token;
                    oracle.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 200).Direction = ParameterDirection.Output;
                    oracle.oraCmd.CommandTimeout = 0;
                    oracle.oraCmd.ExecuteNonQuery();
                    message = oracle.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                }
                return new string(message);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoSelfRegForgetPasswordInModel.Token);
                return null;
            }
        }

        public string MNGSelfRegToken(DtoMNGSelfRegTokenInModel dtoMNGSelfRegTokenInModel)
        {
            try
            {
                using (OracleDB oracle = new OracleDB())
                {
                    oracle.oraCmd = new OracleCommand(Procedures.MNG_SEL_REG_REFRESH, oracle.oraCon);
                    oracle.oraCmd.BindByName = true;
                    oracle.oraCmd.CommandType = CommandType.StoredProcedure;
                    oracle.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoMNGSelfRegTokenInModel.Token;
                    oracle.oraCmd.Parameters.Add("P_PORT_SESSION_ID", OracleDbType.Int64).Value = Convert.ToInt64(dtoMNGSelfRegTokenInModel.TfaportsessionID);
                    oracle.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    oracle.oraCmd.CommandTimeout = 0;
                    oracle.oraCmd.ExecuteNonQuery();
                    return oracle.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoMNGSelfRegTokenInModel.Token);
                return null;
            }
        }

        public string GetSelfRegTokenStatus(DtoMNGSelfRegTokenInModel dtoMNGSelfRegTokenInModel)
        {
            try
            {
                using (OracleDB oracle = new OracleDB())
                {
                    oracle.oraCmd = new OracleCommand(Procedures.SELF_REG_TOKEN_STATUS, oracle.oraCon);
                    oracle.oraCmd.BindByName = true;
                    oracle.oraCmd.CommandType = CommandType.StoredProcedure;
                    oracle.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoMNGSelfRegTokenInModel.Token;
                    oracle.oraCmd.Parameters.Add("P_SEL_REG_PORT_SESSION_ID", OracleDbType.Int64).Value = Convert.ToInt64(dtoMNGSelfRegTokenInModel.TfaportsessionID);
                    oracle.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    oracle.oraCmd.CommandTimeout = 0;
                    oracle.oraCmd.ExecuteNonQuery();
                    return oracle.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoMNGSelfRegTokenInModel.Token);
                return null;
            }
        }

        public string SelfRegLogout(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                using (OracleDB oracle = new OracleDB())
                {
                    oracle.oraCmd = new OracleCommand(Procedures.SELF_REG_VALIDATE_LOGOUT, oracle.oraCon);
                    oracle.oraCmd.BindByName = true;
                    oracle.oraCmd.CommandType = CommandType.StoredProcedure;
                    oracle.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoBaseInModel.Token;
                    oracle.oraCmd.Parameters.Add("P_LOGOUT_REASON", OracleDbType.Varchar2).Value = "";
                    oracle.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    oracle.oraCmd.Parameters.Add("P_RESULT", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    oracle.oraCmd.CommandTimeout = 0;
                    oracle.oraCmd.ExecuteNonQuery();
                    return oracle.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoBaseInModel.Token);
                return null;
            }
        }
    }
}
