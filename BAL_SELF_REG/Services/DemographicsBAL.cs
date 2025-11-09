/*--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			        When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Vignesh AB , Theo T                         10-APR-2023              		    Initial
                    
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_SELF_REG.Extension;
using DAL_SELF_REG.Models;
using DAL_SELF_REG.Services;

namespace BAL_SELF_REG.Services
{
    public  class DemographicsBAL : IDemographicsBAL
    {
        private DemographicsDAL _demographicsDAL;

        public DemographicsBAL()
        {
            _demographicsDAL = new DemographicsDAL();
        }

        #region Self Registration Demographics

        public string ManageMyDemographics(DtoManageMyDemographicsInModel dtoManageMyDemographicsInModel)
        {
            try
            {
                return _demographicsDAL.ManageMyDemographics(dtoManageMyDemographicsInModel);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoManageMyDemographicsInModel.Token);
                return null;
            }
        }
        
        public Tuple<string, DtoGetMyDemographicsOutModel> GetMyDemographics(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _demographicsDAL.GetMyDemographics(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        #endregion
    }
}
