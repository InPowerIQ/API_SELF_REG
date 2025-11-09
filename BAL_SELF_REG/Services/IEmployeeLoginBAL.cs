/*--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			        When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Muthupandi K, Vignesh AB                    10-APR-2023              		    Initial
Padmanaban R                    
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using DAL_SELF_REG.Models;

namespace BAL_SELF_REG.Services
{
    public interface IEmployeeLoginBAL
    {
        IConfiguration Configuration { get; set; }
        IHttpContextAccessor CurrentHttpContext { get; set; }

        public Tuple<string, DtoSelfRegUserPasswordVerificationOutModel> GetSelfRegUserPasswordVerification(DtoSelfRegUserPasswordVerificationInModel dtoSelfRegUserPasswordVerificationInModel);
        
        public string selfRegForgetPassword(DtoBaseInModel DtoBaseInModel);
        
        public string MNGSelfRegToken(DtoMNGSelfRegTokenInModel dtoMNGSelfRegTokenInModel);
        
        public string GetSelfRegTokenStatus(DtoMNGSelfRegTokenInModel dtoMNGSelfRegTokenInModel);
        
        public string SelfRegLogout(DtoBaseInModel dtoBaseInModel);
    }
}
