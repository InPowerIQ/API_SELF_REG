/* --------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                         When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Vignesh AB                                  10-APR-2023              		    Initial
                    
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using DAL_SELF_REG.Models;
using Microsoft.AspNetCore.Hosting;

namespace BAL_SELF_REG.Services
{
    public interface ISelfRegStepperBAL
    {
        IConfiguration Configuration { get; set; }
        IHttpContextAccessor CurrentHttpContext { get; set; }

        public Tuple<string, IEnumerable<DtoSelfRegStepperOutModel>> GetSelfRegStepper(DtoBaseInModel dtoBaseInModel);
        
        public Tuple<string, IEnumerable<DtoEmpSubmitOutModel>> SelfRegEmpSubmit(DtoBaseInModel dtoBaseInModel);

        public string ManageSelfRegSubmit(DtoManageSelfRegSubmitInModel dtoManageSelfRegSubmitInModel);
       
        public Tuple<string, DtoGetGroupLogoOutModel> GetGroupLogo(DtoBaseInModel dtoGetGroupLogoInModel);

    }
}
