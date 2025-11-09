/*--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			        When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Vignesh AB                                  10-APR-2023              		    Initial
                    
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_SELF_REG.Extension;
using DAL_SELF_REG.Models;
using DAL_SELF_REG.Services;

namespace BAL_SELF_REG.Services
{
    public class DependentBAL : IDependentBAL
    {
        private DependentDAL _dependentDAL;
        public DependentBAL()
        {
            _dependentDAL = new DependentDAL();
        }
        #region Self Registration Dependents

        public Tuple<string, IEnumerable<DtoGetMyDependentsOutModel>> GetMyDependents(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _dependentDAL.GetMyDependents(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        public string ManageMyDependents(DtoManageMyDependentsInModel dtoManageMyDependentsInModel)
        {
            try
            {
                return _dependentDAL.ManageMyDependents(dtoManageMyDependentsInModel);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoManageMyDependentsInModel.Token);
                return null;
            }
        }

        #endregion
    }
}
