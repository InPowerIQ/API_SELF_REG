/*--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			        When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Vignesh AB , Theo T                         10-APR-2023              		    Initial
                    
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_SELF_REG.Models;

namespace BAL_SELF_REG.Services
{
    public interface  IDemographicsBAL
    {
        #region Self Registration Demographics
        public string ManageMyDemographics(DtoManageMyDemographicsInModel dtoManageMyDemographicsInModel);
        Tuple<string, DtoGetMyDemographicsOutModel> GetMyDemographics(DtoBaseInModel dtoBaseInModel);
        #endregion
    }
}
