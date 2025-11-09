/*--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			        When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Uma Maheswari K                             02-Nov-2023              		    Initial

BharatiSenthil Kumar.C                      26-Nov-2024                         Changed for Encrypted Appsettings.json                     
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
using API_SELF_REG.Services;
using DAL_SELF_REG.AES_Services;
using DAL_SELF_REG.Extension;
using DAL_SELF_REG.Helper;
using DAL_SELF_REG.Models;
using DAL_SELF_REG.OracleConnectionServices;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Oracle.ManagedDataAccess.Client;
using System.Data;
using Telerik.Reporting;
namespace DAL_SELF_REG.Services
{
    public class ReportHandlerDAL
    {
        public IConfiguration _configuration { get; set; }
        public IHttpContextAccessor _currentHttpContext { get; set; }
        public ReportHandlerDAL(IConfiguration configuration, IHttpContextAccessor httpContextAccessor)
        {
            _configuration = configuration;
            _currentHttpContext = httpContextAccessor;
        }

        #region GetSelfRegReport
        public Tuple<string, DtoGetSelfRegReportOutModel> GetSelfRegReport(DtoGetSelfRegReportInModel dtoSelfRegPrintInModel, IWebHostEnvironment webHostEnvironment)
        {
            try
            {                
                var urlDecodedSelfRegInvHdrId = Uri.UnescapeDataString(dtoSelfRegPrintInModel.SelfRegInvHdrID);
                var decHdrId = string.Empty;
                if (urlDecodedSelfRegInvHdrId.ToString().Contains("_"))
                {
                    using (URLDec _URLDec = new())
                    {
                        decHdrId = _URLDec.ToDec(urlDecodedSelfRegInvHdrId.ToString());
                    }
                }
                DtoGetSelfRegReportOutModel dtoSelfRegPrintOutModel = new DtoGetSelfRegReportOutModel();
                var reportProcessor = new Telerik.Reporting.Processing.ReportProcessor();
                var reportSource = new Telerik.Reporting.UriReportSource();
                var deviceInfo = new System.Collections.Hashtable();
                reportSource.Uri = Path.Combine(webHostEnvironment.WebRootPath, "Reports", "SelfRegistration.trdx");
                string ConnStr = Environment.GetEnvironmentVariable("SelfRegConn:ConnectionString");
                var connectionString = ConnStr;
                var connectionStringHandler = new ReportConnectionStringManager(connectionString);
                var reportSource1 = connectionStringHandler.UpdateReportSource(reportSource);

                reportSource1.Parameters.Add(new Telerik.Reporting.Parameter("P_SELF_REG_INV_HDR_ID", decHdrId));
                reportSource1.Parameters.Add(new Telerik.Reporting.Parameter("P_APPROVE_FLAG", "N"));
                Telerik.Reporting.Processing.RenderingResult result = reportProcessor.RenderReport("PDF", reportSource1, null);
                    if (!result.HasErrors)
                {
                    dtoSelfRegPrintOutModel.DocumentBytes = result.DocumentBytes;
                    dtoSelfRegPrintOutModel.MimeType = result.MimeType;
                    dtoSelfRegPrintOutModel.Extension = result.Extension;
                    dtoSelfRegPrintOutModel.DocumentName = result.DocumentName;
                    return new Tuple<string, DtoGetSelfRegReportOutModel>("SUCCESS", dtoSelfRegPrintOutModel);
                }
                return new Tuple<string, DtoGetSelfRegReportOutModel>("SUCCESS", dtoSelfRegPrintOutModel);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoSelfRegPrintInModel.Token);
                return null;
            }
        }
        #endregion GetSelfRegReport

        #region GetReport
        public Tuple<string, DtoGetReportOutModel> GetReport(DtoGetReportInModel dtoGetReportInModel, IWebHostEnvironment webHostEnvironment)
        {
            try
            {
                string reportType = "", encryptKey = "", reportID = "";
                DtoGetReportOutModel dtoGetReportOutModel = new DtoGetReportOutModel();
                encryptKey = AESEncrypt.getEncryptKey(dtoGetReportInModel.Token);
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt objAESEncrypt = new AESEncrypt(encryptKey, dtoGetReportInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_REPORT_TYPE, oracleDB.oraCon);
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.Parameters.Add("P_SELF_REG_INV_DTL_ID", OracleDbType.Int64).Value = objAESEncrypt.ToDec(dtoGetReportInModel.SelfRegInvDtlID);
                            oracleDB.oraCmd.Parameters.Add("retVal", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.ReturnValue;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraCmd.ExecuteNonQuery();
                            string ConnStr = Environment.GetEnvironmentVariable("SelfRegConn:ConnectionString");

                            reportType = oracleDB.oraCmd.Parameters["retVal"].Value.ToString();
                            if (!string.IsNullOrEmpty(reportType))
                            {
                               
                                var reportProcessor = new Telerik.Reporting.Processing.ReportProcessor();
                                var reportSource = new Telerik.Reporting.UriReportSource();
                                var deviceInfo = new System.Collections.Hashtable();
                                var connectionString = ConnStr;
                                var connectionStringHandler = new ReportConnectionStringManager(connectionString);

                                reportSource.Uri = Path.Combine(webHostEnvironment.WebRootPath, "Reports", reportType + ".trdx");
                               var  reportSource1 = connectionStringHandler.UpdateReportSource(reportSource);

                                if (reportType == "HR_FI9")
                                {
                                    reportSource1.Parameters.Add(new Telerik.Reporting.Parameter("P_PREVIEW_FLAG", "Y"));
                                }
                                reportSource1.Parameters.Add(new Telerik.Reporting.Parameter("P_SELF_REG_INV_DTL_ID", objAESEncrypt.ToDec(dtoGetReportInModel.SelfRegInvDtlID)));

                                Telerik.Reporting.Processing.RenderingResult result = reportProcessor.RenderReport("PDF", reportSource1, null);
                                if (!result.HasErrors)
                                {
                                    dtoGetReportOutModel.DocumentBytes = result.DocumentBytes;
                                    dtoGetReportOutModel.MimeType = result.MimeType;
                                    dtoGetReportOutModel.Extension = result.Extension;
                                    dtoGetReportOutModel.DocumentName = result.DocumentName;
                                    return new Tuple<string, DtoGetReportOutModel>("SUCCESS", dtoGetReportOutModel);
                                }
                            }
                            return null;
                        }
                    }
                }
                else
                {
                    reportType = "UNAUTHORIZED";
                }
                return null;
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoGetReportInModel.Token);
                return null;
            }
        }
        #endregion GetReport
    }
}
