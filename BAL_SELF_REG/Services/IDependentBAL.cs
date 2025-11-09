/*--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			        When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Vignesh AB                                  10-APR-2023              		    Initial
                    
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_SELF_REG.Models;

namespace BAL_SELF_REG.Services
{
    public interface IDependentBAL
    {
        #region Self Registration Dependents

        public Tuple<string, IEnumerable<DtoGetMyDependentsOutModel>> GetMyDependents(DtoBaseInModel dtoBaseInModel);

        public string ManageMyDependents(DtoManageMyDependentsInModel dtoManageMyDependentsInModel);
        #endregion
    }
}
