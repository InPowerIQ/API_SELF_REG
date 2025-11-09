/*--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			        When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Muthupandi K, Vignesh AB                    10-APR-2023              		    Initial

Dinesh Kumar M                              03-MAY-2024                         Made changes for read the IP Address from HttpRequest.
                    
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/

using DAL_SELF_REG.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Oracle.ManagedDataAccess.Client;
using System.Data;
using System.Text;
using DAL_SELF_REG.AES_Services;
using System.Security.Cryptography;
using DAL_SELF_REG.OracleConnectionServices;
using DAL_SELF_REG.Extension;
using DAL_SELF_REG.Helpers;

namespace DAL_SELF_REG.Services
{
    public class EmployeeVerificationDAL
    {
        public IHttpContextAccessor CurrentHttpContext { get; set; }
        public IConfiguration Configuration { get; set; }

        public EmployeeVerificationDAL( IHttpContextAccessor CurrentHttpContext, IConfiguration Configuration)
        {
            this.CurrentHttpContext = CurrentHttpContext;
            this.Configuration = Configuration;
        }

        public Tuple<string, DtoSelfRegUrlVerificationOutModel> GetSelfRegUrlVerification(DtoSelfRegUrlVerificationInModel dtoSelfRegUrlVerificationInModel, string userAgentInfo, string sessionsource, string aspSessionID)
        {
            try
            {
                string decHdrId = string.Empty;
                string session_Id = "";
                string message = "";
                string userType = string.Empty;
                string? ipAddress = CurrentHttpContext?.HttpContext?.Request.Headers["IPAddress"].FirstOrDefault();

                DtoSelfRegUrlVerificationOutModel dtoSelfRegUrlVerificationOutModel = new DtoSelfRegUrlVerificationOutModel();
                using (OracleDB oracle = new OracleDB())
                {
                    var urlDecodedSelfRegInvHdrId = Uri.UnescapeDataString(dtoSelfRegUrlVerificationInModel.SelfRegInvHdrID);
                    if (urlDecodedSelfRegInvHdrId.ToString().Contains("_"))
                    {
                        using (URLDec _URLDec = new())
                        {
                            decHdrId = _URLDec.ToDec(urlDecodedSelfRegInvHdrId.ToString());
                            if (decHdrId == "UNAUTHORIZED")
                            {
                                message = "UNAUTHORIZED";
                                ErrorLogHandler.LogErrorForLogin("EmployeeVerification", "GetSelfRegUrlVerification", dtoSelfRegUrlVerificationInModel.SelfRegInvHdrID, message.ToString());
                                return new Tuple<string, DtoSelfRegUrlVerificationOutModel>(message, dtoSelfRegUrlVerificationOutModel);
                            };
                            if (decHdrId.Contains("|")){
                                userType = decHdrId.Split("|")[0].ToString();
                                decHdrId = decHdrId.Split("|")[1].ToString();
                            }
                        }
                    }                  
                    var haskeyResult = GenerateHashKey(userAgentInfo);
                    if (!haskeyResult.Result.ToString().Contains("Error|"))
                    {
                        oracle.oraCmd = new OracleCommand(Procedures.SELF_REG_URL_VERIFY, oracle.oraCon);
                        oracle.oraCmd.BindByName = true;
                        oracle.oraCmd.CommandType = CommandType.StoredProcedure;
                        oracle.oraCmd.Parameters.Add("P_SELF_REG_INV_HDR_ID", OracleDbType.Int64).Value = Convert.ToInt64(decHdrId);
                        oracle.oraCmd.Parameters.Add("P_SESSION_SOURCE", OracleDbType.Varchar2, 80).Value = sessionsource;
                        oracle.oraCmd.Parameters.Add("P_IP_ADDRESS", OracleDbType.Varchar2, 45).Value = ipAddress.ToString().ToHTMLEncoded();
                        session_Id = Guid.NewGuid().ToString();
                        oracle.oraCmd.Parameters.Add("P_ASP_SESSION_ID", OracleDbType.Varchar2, 125).Value = aspSessionID;
                        if (sessionsource == "BO_PORTAL")
                        {
                            oracle.oraCmd.Parameters.Add("P_BROWSER_ID", OracleDbType.Varchar2, 255).Value = haskeyResult.Result.ToString().ToHTMLEncoded();

                        }
                        oracle.oraCmd.Parameters.Add("P_USER_AGENT", OracleDbType.Varchar2, 400).Value = userAgentInfo;
                        oracle.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                        oracle.oraCmd.Parameters.Add("P_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                        oracle.oraCmd.CommandTimeout = 0;
                        oracle.oraAdp = new OracleDataAdapter(oracle.oraCmd);
                        oracle.oraAdp.Fill(oracle.ds);
                        message = oracle.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                        if (message == "SUCCESS" && oracle.ds.Tables.Count > 0)
                        {
                            if (oracle.ds.Tables.Count > 0)
                            {
                                dtoSelfRegUrlVerificationOutModel.Status = oracle.ds.Tables[0].Rows[0]["Status"].ToString();
                                dtoSelfRegUrlVerificationOutModel.URLExpiryDate = oracle.ds.Tables[0].Rows[0]["URLExpiryDate"].ToString();
                                dtoSelfRegUrlVerificationOutModel.Result = oracle.ds.Tables[0].Rows[0]["Result"].ToString();
                                dtoSelfRegUrlVerificationOutModel.TfaportsessionID = oracle.ds.Tables[0].Rows[0]["Self_reg_port_session_id"].ToString();
                                dtoSelfRegUrlVerificationOutModel.EncryptKey = oracle.ds.Tables[0].Rows[0]["Encrypt_key"].ToString();
                                dtoSelfRegUrlVerificationOutModel.ErrorMessage = message;
                                dtoSelfRegUrlVerificationOutModel.InviteType = oracle.ds.Tables[0].Rows[0]["InviteType"].ToString();
                                dtoSelfRegUrlVerificationOutModel.IDType = oracle.ds.Tables[0].Rows[0]["id_type"].ToString();
                            }
                        }
                        else if (message == "USER_NOT_FOUND")
                        {
                            ErrorLogHandler.LogErrorForLogin("EmployeeVerification", "GetSelfRegUrlVerification", dtoSelfRegUrlVerificationInModel.SelfRegInvHdrID,"USER_NOT_FOUND");
                            dtoSelfRegUrlVerificationOutModel.ErrorMessage = message + "|" + userType; 
                        }
                        
                    }
                    else
                    {
                        message = haskeyResult.ToString();
                    }
                }
                return new Tuple<string, DtoSelfRegUrlVerificationOutModel>(message, dtoSelfRegUrlVerificationOutModel);
            }
            catch (Exception ex)
            {
                ErrorLogHandler.LogErrorForLoginException(ex, dtoSelfRegUrlVerificationInModel.SelfRegInvHdrID);                
                return null;
            }
        }

        private Task<string> GenerateHashKey(string userAgentInfo)
        {
            try
            {
                SHA256 sha = SHA256.Create();
                byte[] hashdata = sha.ComputeHash(Encoding.UTF8.GetBytes(userAgentInfo));
                return Task.FromResult(Convert.ToBase64String(hashdata));
            }
            catch (Exception ex)
            {
                return Task.FromResult("Error|Problem in Creating Session. Please contact Administrator.");
            }
        }

        public string MNGSelfRegToken(DtoMNGSelfRegTokenInModel dtoMNGSelfRegTokenInModel)
        {            
            try
            {
                using (OracleDB oracle = new OracleDB())
                {
                    oracle.oraCmd = new OracleCommand(Procedures.SELF_REG_CREATE_TOKEN, oracle.oraCon);
                    oracle.oraCmd.BindByName = true;
                    oracle.oraCmd.CommandType = CommandType.StoredProcedure;
                    oracle.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoMNGSelfRegTokenInModel.Token;
                    oracle.oraCmd.Parameters.Add("P_SELF_REG_PORT_SESSION_ID", OracleDbType.Int64).Value = dtoMNGSelfRegTokenInModel.TfaportsessionID;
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
    }
}
