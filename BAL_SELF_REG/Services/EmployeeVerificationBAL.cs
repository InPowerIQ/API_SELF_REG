/*--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			        When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Muthupandi K, Vignesh AB                    10-APR-2023              		    Initial
                    
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/

using DAL_SELF_REG.Extension;
using DAL_SELF_REG.Models;
using DAL_SELF_REG.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace BAL_SELF_REG.Services
{
    public class EmployeeVerificationBAL : IEmployeeVerificationBAL
    {
        public IHttpContextAccessor CurrentHttpContext { get; set; }
        public IConfiguration Configuration { get; set; }
        private EmployeeVerificationDAL _employeeVerificationDAL;

        public EmployeeVerificationBAL(IHttpContextAccessor CurrentHttpContext, IConfiguration Configuration)
        {
            _employeeVerificationDAL = new EmployeeVerificationDAL(CurrentHttpContext,Configuration);
        }

        public Tuple<string,DtoSelfRegUrlVerificationOutModel> GetSelfRegUrlVerification(DtoSelfRegUrlVerificationInModel dtoSelfRegUrlVerificationInModel, string userAgentInfo, string sessionsource, string aspSessionID)
        {
            try
            {
                return _employeeVerificationDAL.GetSelfRegUrlVerification(dtoSelfRegUrlVerificationInModel, userAgentInfo, sessionsource,aspSessionID);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddSelfRegTFALog("GetSelfRegUrlVerification", "EmployeeVerificationBAL", "API_SELF_REG", ex.Message + " &-& " + ex.StackTrace, "", "");                
                return null;
            }
        }

        public string MNGSelfRegToken(DtoMNGSelfRegTokenInModel dtoMNGSelfRegTokenInModel)
        {
            try
            {
                return _employeeVerificationDAL.MNGSelfRegToken(dtoMNGSelfRegTokenInModel);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoMNGSelfRegTokenInModel.Token);                
                return null;
            }
        }
    }
}
