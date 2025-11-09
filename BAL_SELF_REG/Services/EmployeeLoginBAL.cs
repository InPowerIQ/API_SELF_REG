/*--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			        When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Muthupandi K, Vignesh AB                    10-APR-2023              		    Initial
Padmanaban R                    
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/

using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using DAL_SELF_REG.Models;
using DAL_SELF_REG.Services;
using DAL_SELF_REG.Extension;

namespace BAL_SELF_REG.Services
{
    public class EmployeeLoginBAL : IEmployeeLoginBAL
    {
        public IHttpContextAccessor CurrentHttpContext { get; set; }
        public IConfiguration Configuration { get; set; }
        private EmployeeLoginDAL _employeeLoginDAL;

        public EmployeeLoginBAL(IConfiguration Configuration)
        {
            _employeeLoginDAL = new EmployeeLoginDAL(Configuration);
        }

        public Tuple<string, DtoSelfRegUserPasswordVerificationOutModel> GetSelfRegUserPasswordVerification(DtoSelfRegUserPasswordVerificationInModel dtoSelfRegUserPasswordVerificationInModel)
        {
            try
            {
                return _employeeLoginDAL.GetSelfRegUserPasswordVerification(dtoSelfRegUserPasswordVerificationInModel);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoSelfRegUserPasswordVerificationInModel.Token);
                return null;
            }
        }
        
        public string selfRegForgetPassword(DtoBaseInModel DtoBaseInModel)
        {
            try
            {
                return _employeeLoginDAL.selfRegForgetPassword(DtoBaseInModel);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, DtoBaseInModel.Token);
                return null;
            }
        }        
        
        public string MNGSelfRegToken(DtoMNGSelfRegTokenInModel dtoMNGSelfRegTokenInModel)
        {
            try
            {
                return _employeeLoginDAL.MNGSelfRegToken(dtoMNGSelfRegTokenInModel);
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
                return _employeeLoginDAL.GetSelfRegTokenStatus(dtoMNGSelfRegTokenInModel);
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
                return _employeeLoginDAL.SelfRegLogout(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoBaseInModel.Token);
                return null;
            }
        }
    }
}
