/* --------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                         When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Vignesh AB                                  10-APR-2023              		    Initial
                    
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_SELF_REG.Extension;
using DAL_SELF_REG.Models;
using DAL_SELF_REG.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace BAL_SELF_REG.Services
{
    public class SelfRegStepperBAL : ISelfRegStepperBAL
    {
        public IHttpContextAccessor CurrentHttpContext { get; set; }
        public IConfiguration Configuration { get; set; }

        private SelfRegStepperDAL _selfRegStepperDAL;

        public SelfRegStepperBAL(IConfiguration Configuration)
        {
            _selfRegStepperDAL = new SelfRegStepperDAL(Configuration);
        }

        public Tuple<string, IEnumerable<DtoSelfRegStepperOutModel>> GetSelfRegStepper(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _selfRegStepperDAL.GetSelfRegStepper(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        
        public Tuple<string, IEnumerable<DtoEmpSubmitOutModel>> SelfRegEmpSubmit(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _selfRegStepperDAL.SelfRegEmpSubmit(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        public string ManageSelfRegSubmit(DtoManageSelfRegSubmitInModel dtoManageSelfRegSubmitInModel)
        {
            try
            {
                return _selfRegStepperDAL.ManageSelfRegSubmit(dtoManageSelfRegSubmitInModel);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoManageSelfRegSubmitInModel.Token);
                return null;
            }
        }

        public Tuple<string, DtoGetGroupLogoOutModel> GetGroupLogo(DtoBaseInModel dtoGetGroupLogoInModel)
        {
            try
            {
                return _selfRegStepperDAL.GetGroupLogo(dtoGetGroupLogoInModel);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoGetGroupLogoInModel.Token);
                return null;
            }
        }
    }
}
