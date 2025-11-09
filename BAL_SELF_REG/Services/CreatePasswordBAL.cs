/*                         
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			        When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Muthupandi K, Vignesh AB                    10-APR-2023              		    Initial
Thangadurai A                               27-sep-2024              		    Added SourceType column in DtoManageSelfRegPasswordOutModel for myORCHR app.
                    
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_SELF_REG.Extension;
using DAL_SELF_REG.Models;
using DAL_SELF_REG.Services;

namespace BAL_SELF_REG.Services
{
    public class CreatePasswordBAL : ICreatePasswordBAL
    {
        private CreatePasswordDAL _createPasswordDAL;

        public CreatePasswordBAL()
        {
            _createPasswordDAL = new CreatePasswordDAL();
        }

        public Tuple<string, DtoManageSelfRegPasswordOutModel> ManageSelfRegPassword(DtoManageSelfRegPasswordInModel dtoSelfRegPasswordSettingsInModel, string SuccessLoginURL)
        {
            try
            {
                return _createPasswordDAL.ManageSelfRegPassword(dtoSelfRegPasswordSettingsInModel, SuccessLoginURL);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoSelfRegPasswordSettingsInModel.Token);
                return null;
            }
        }        
    }
}
