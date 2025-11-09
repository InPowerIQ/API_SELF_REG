/*--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			        When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Muthupandi K                                10-APR-2023              		    Initial
                    
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_SELF_REG.Extension;
using DAL_SELF_REG.Models;
using DAL_SELF_REG.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace BAL_SELF_REG.Services
{
    public class SelfRegTelerikreportBAL : ISelfRegTelerikReportBAL
    {
        public IHttpContextAccessor CurrentHttpContext { get; set; }
        public IConfiguration Configuration { get; set; }
        private ReportHandlerDAL _reportHandlerDAL;

        public SelfRegTelerikreportBAL(IConfiguration Configuration)
        {
            _reportHandlerDAL = new ReportHandlerDAL(Configuration, CurrentHttpContext);
        }

        public Tuple<string, DtoGetSelfRegReportOutModel> GetSelfRegReport(DtoGetSelfRegReportInModel dtoGetSelfRegReportInModel, IWebHostEnvironment webHostEnvironment)
        {
            try
            {
                return _reportHandlerDAL.GetSelfRegReport(dtoGetSelfRegReportInModel, webHostEnvironment);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoGetSelfRegReportInModel.Token);
                return null;
            }
        }
        public Tuple<string, DtoGetReportOutModel> GetReport(DtoGetReportInModel dtoGetReportInModel, IWebHostEnvironment webHostEnvironment)
        {
            try
            {
                return _reportHandlerDAL.GetReport(dtoGetReportInModel, webHostEnvironment);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoGetReportInModel.Token);
                return null;
            }
        }
    }
}
