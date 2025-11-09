/*------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                 When                                What 
------------------------------------------------------------------------------------------------------------------------------------------------------
MuthuPandi K                      10-Apr-2023              		        Initial 
------------------------------------------------------------------------------------------------------------------------------------------------------*/

using DAL_SELF_REG;
using DAL_SELF_REG.AES_Services;
using DAL_SELF_REG.Extension;
using DAL_SELF_REG.Helper;
using DAL_SELF_REG.OracleConnectionServices;
using Oracle.ManagedDataAccess.Client;
using System.Data;
using System.Security.Claims;

namespace API_SELF_REG.Services
{
    public static class HttpContextExtentions
    {
        public static Boolean TokenVerifications(HttpContext context, string portSessionID, string Token)
        {
            string browserDetailsFromReq = context.Request.Headers.FirstOrDefault(s => s.Key.ToLower() == "user-agent").Value;
            string token = context.Request.Headers.Authorization.ToString().Split(' ')[1];
            try
            {
                if (Token != token)
                {
                    return false;
                }
                             
                if (!StaticValues.TokenList.Any(s => s.Key == token))
                {
                    return false;
                }
                string encryptKey = StaticValues.TokenList.FirstOrDefault(x => x.Key == token).Value;
                
                // Get Claim name from Token
                var identity = context.User.Identity as ClaimsIdentity;

                var portSessionId = identity.Claims.Where(c => c.Type == "Info1")
                      .Select(c => c.Value).SingleOrDefault();

                var BrowserDet = identity.Claims.Where(c => c.Type == "Info2")
                                  .Select(c => c.Value).SingleOrDefault();

                string PortSessionIdInToken, decryptedPortalSessionId, browserDetailsInToken = String.Empty;
                using (AESEncrypt aESEncrypt = new(encryptKey, token))
                {
                    decryptedPortalSessionId = aESEncrypt.ToDec(portSessionID);
                    PortSessionIdInToken = aESEncrypt.ToDec(portSessionId);
                    browserDetailsInToken = aESEncrypt.ToDec(BrowserDet);
                }
                
                //Verify PortSessionId
                if (PortSessionIdInToken != decryptedPortalSessionId)
                {
                    return false;
                }

                // Verify browser details 
                if (browserDetailsFromReq != browserDetailsInToken)
                {
                    return false;
                }

                // Verify Port SessionId is active
                string isValidSession = "";               
                using (OracleDB oracle = new OracleDB())
                {
                    try
                    {
                        oracle.oraCmd = new OracleCommand(Procedures.SEL_REG_TOKEN_STATUS, oracle.oraCon);
                        oracle.oraCmd.CommandType = CommandType.StoredProcedure;
                        oracle.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = token;
                        oracle.oraCmd.Parameters.Add("P_SEL_REG_PORT_SESSION_ID", OracleDbType.Int64).Value = Convert.ToInt64(decryptedPortalSessionId);
                        oracle.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                        oracle.oraCmd.CommandTimeout = 0;
                        oracle.oraCmd.ExecuteNonQuery();
                        isValidSession = oracle.oraCmd.Parameters["P_MESSAGE"].Value.ToString();

                    }
                    catch (Exception ex)
                    {
                        SelfRegLogs.AddLogForToken(ex, Token);                        
                       return false;
                    }
                }              

                if (isValidSession == "VALID")
                {
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, Token);                
                return false;
            }
        }
    }
}
