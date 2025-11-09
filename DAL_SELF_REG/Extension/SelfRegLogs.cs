/*------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                 When                                What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Santhosh S, MuthuPandi K            01-Jun-2023             Initial 

Suresh Kannan R                     06-Mar-2024             Changed AddActivityLog for logging errorMessage with 401 status code.

Santhosh S                          27-MAY-2024             Spliting Controller and method name changes.
------------------------------------------------------------------------------------------------------------------------------------------------------*/

using DAL_SELF_REG.AES_Services;
using DAL_SELF_REG.Helper;
using DAL_SELF_REG.OracleConnectionServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Server.IIS;
using Newtonsoft.Json;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_SELF_REG.Extension
{
    public class SelfRegLogs
    {
        public static void AddSelfRegTFALog(string methodName, string controllerName, string ApiName, string exception, string tfatoken, string portsessionID)
        {

            using (OracleDB oracle = new OracleDB())
            {
                oracle.oraCmd = new OracleCommand(Procedures.SR_TFA_LOG_VALS, oracle.oraCon);
                oracle.oraCmd.BindByName = true;
                oracle.oraCmd.CommandType = CommandType.StoredProcedure;
                if (tfatoken != null && tfatoken != "" && tfatoken != "null")
                {
                    oracle.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = tfatoken;
                }
                //P_SELF_REG_PORT_SESSION_ID
                else if (portsessionID != null && portsessionID != "" && portsessionID != "null")
                {
                    oracle.oraCmd.Parameters.Add("P_SELF_REG_PORT_SESSION_ID", OracleDbType.Int64).Value = Convert.ToInt64(portsessionID);
                }
                oracle.oraCmd.Parameters.Add("P_API_NAME", OracleDbType.Varchar2).Value = ApiName;
                oracle.oraCmd.Parameters.Add("P_CONTROL_NAME", OracleDbType.Varchar2).Value = controllerName;
                oracle.oraCmd.Parameters.Add("P_METHOD_NAME", OracleDbType.Varchar2).Value = methodName;
                oracle.oraCmd.Parameters.Add("P_ERROR_MSG", OracleDbType.Varchar2).Value = exception;
                oracle.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                oracle.oraCmd.CommandTimeout = 0;
                oracle.oraCmd.ExecuteNonQuery();
                string result = oracle.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
            }
        }

        public static void AddLogForLogin(Exception ex, string portSessionId)
        {
            StackTrace trace = new StackTrace(ex, true);
            var st = trace.GetFrames()[trace.FrameCount - 1];
            string controllerName = st.GetMethod().DeclaringType.Name;
            string methodName = st.GetMethod().Name;
            string exception = ex.Message + " &-& " + ex.StackTrace;
            var ApiName = st.GetMethod().DeclaringType.Assembly.GetName().Name;

            using (OracleDB oracle = new OracleDB())
            {
                oracle.oraCmd = new OracleCommand(Procedures.SR_TFA_LOG_VALS, oracle.oraCon);
                oracle.oraCmd.BindByName = true;
                oracle.oraCmd.CommandType = CommandType.StoredProcedure;
                oracle.oraCmd.Parameters.Add("P_SELF_REG_PORT_SESSION_ID", OracleDbType.Int64).Value = Convert.ToInt64(portSessionId);
                oracle.oraCmd.Parameters.Add("P_API_NAME", OracleDbType.Varchar2).Value = ApiName;
                oracle.oraCmd.Parameters.Add("P_CONTROL_NAME", OracleDbType.Varchar2).Value = controllerName;
                oracle.oraCmd.Parameters.Add("P_METHOD_NAME", OracleDbType.Varchar2).Value = methodName;
                oracle.oraCmd.Parameters.Add("P_ERROR_MSG", OracleDbType.Varchar2).Value = exception;
                oracle.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                oracle.oraCmd.CommandTimeout = 0;
                oracle.oraCmd.ExecuteNonQuery();
                string result = oracle.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
            }
        }

        public static void AddLogForToken(Exception ex, string token)
        {
            StackTrace trace = new StackTrace(ex, true);
            var st = trace.GetFrames()[trace.FrameCount - 1];
            string controllerName = st.GetMethod().DeclaringType.Name;
            string methodName = st.GetMethod().Name;
            string exception = ex.Message + " &-& " + ex.StackTrace;
            var ApiName = st.GetMethod().DeclaringType.Assembly.GetName().Name;

            using (OracleDB oracle = new OracleDB())
            {
                oracle.oraCmd = new OracleCommand(Procedures.SR_TFA_LOG_VALS, oracle.oraCon);
                oracle.oraCmd.BindByName = true;
                oracle.oraCmd.CommandType = CommandType.StoredProcedure;
                oracle.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = token;
                oracle.oraCmd.Parameters.Add("P_API_NAME", OracleDbType.Varchar2).Value = ApiName;
                oracle.oraCmd.Parameters.Add("P_CONTROL_NAME", OracleDbType.Varchar2).Value = controllerName;
                oracle.oraCmd.Parameters.Add("P_METHOD_NAME", OracleDbType.Varchar2).Value = methodName;
                oracle.oraCmd.Parameters.Add("P_ERROR_MSG", OracleDbType.Varchar2).Value = exception;
                oracle.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                oracle.oraCmd.CommandTimeout = 0;
                oracle.oraCmd.ExecuteNonQuery();
                string result = oracle.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
            }
        }

        public static Tuple<string, string> AddSelRegActivity(string urlPath, string request, string portalSessionID, string token, long statusCode, string errorMessage, string fromModelvalidation = "N")
        {
            string pmsg = "";
            string actLogID = "";
            string encryptedData = "";
            string controller = urlPath.Split('/')[2];
            string method = urlPath.Split('/')[3];

            try
            {
                if (portalSessionID != null)
                {
                    using (OracleDB oracle = new OracleDB())
                    {
                        oracle.oraCmd = new OracleCommand(Procedures.MNG_SEL_REG_ACT_LOGS, oracle.oraCon);
                        oracle.oraCmd.BindByName = true;
                        oracle.oraCmd.CommandType = CommandType.StoredProcedure;
                        //oracle.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = token;
                        oracle.oraCmd.Parameters.Add("P_URL_PATH", OracleDbType.Varchar2).Value = urlPath;
                        oracle.oraCmd.Parameters.Add("P_REQUEST", OracleDbType.Clob).Value = request;
                        oracle.oraCmd.Parameters.Add("P_SELF_REG_PORT_SESSION_ID", OracleDbType.Varchar2).Value = Convert.ToInt64(portalSessionID);
                        oracle.oraCmd.Parameters.Add("P_STATUS_CODE", OracleDbType.Varchar2).Value = statusCode;
                        if (statusCode == 400 || (fromModelvalidation == "Y" && statusCode == 401))
                        {
                            if (!string.IsNullOrWhiteSpace(errorMessage))
                            {
                                oracle.oraCmd.Parameters.Add("P_ERROR_MESSAGE", OracleDbType.Clob).Value = errorMessage;
                            }
                        }
                        else if (statusCode == 401)
                        {                           
                            oracle.oraCmd.Parameters.Add("P_ERROR_MESSAGE", OracleDbType.Clob).Value = "Unauthorized access to this method.";
                        }
                        oracle.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                        oracle.oraCmd.Parameters.Add("P_SELF_REG_ACT_LOG_ID", OracleDbType.Int64, 10).Direction = ParameterDirection.Output;
                        oracle.oraCmd.CommandTimeout = 0;
                        oracle.oraCmd.ExecuteNonQuery();
                        pmsg = oracle.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                        actLogID = oracle.oraCmd.Parameters["P_SELF_REG_ACT_LOG_ID"].Value.ToString();
                        return new Tuple<string, string>(pmsg, actLogID.ToString());

                    }
                }
                else
                {
                    return new Tuple<string, string>(pmsg, actLogID);
                }

                return new Tuple<string, string>(pmsg, actLogID);

            }

            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, token);
                SelfRegLogs.AddSelfRegTFALog(method, controller + "Controller", "API_SELF_REG", "Problem in insert the request details in SELF_REG_ACTIVITY_LOGS table.", "", portalSessionID);
                return null;
            }

        }

            
        /// <summary>
        /// This method logs in Activity Log table if model validation fails for each parameter
        /// </summary>
        /// <param name="ex"></param>
        /// <param name="tokenJWT"></param>
        /// <param name="portSessionID"></param>
        /// <param name="context"></param>
        /// <param name="requestedParameter"></param>
        /// <param name="urlPath"></param>
        /// <returns></returns>
        public static string AddLogForModelValidation(Exception ex, string tokenJWT, string portSessionID, ValidationContext context, string requestedParameter,string urlPath)
        {
            if (!string.IsNullOrWhiteSpace(tokenJWT))
            {
                string encryptKey = StaticValues.TokenList.FirstOrDefault(x => x.Key == tokenJWT).Value;
                string decryptedPortSessionId = String.Empty;
                using (AESEncrypt aesEncrypt = new(encryptKey, tokenJWT))
                {
                    decryptedPortSessionId = aesEncrypt.ToDec(portSessionID);
                }
                int statusCode = 401;
                var message = SelfRegLogs.AddSelRegActivity(urlPath, requestedParameter, decryptedPortSessionId, tokenJWT, statusCode, ex.Message, "Y");
                return message.Item2;
            }
            return string.Empty;
        }
    }
}
