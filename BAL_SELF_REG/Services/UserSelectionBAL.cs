/*--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			        When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Vignesh AB                                  10-APR-2023              		    Initial
Vignesh AB                                  05-SEP-2023              		    Added GetI9AttachmentTypes new method for I9 attachment.                      
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_SELF_REG.Extension;
using DAL_SELF_REG.Models;
using DAL_SELF_REG.Services;

namespace BAL_SELF_REG.Services
{
    public class UserSelectionBAL : IUserSelectionBAL
    {
        private UserSelectionDAL _userSelectionDAL;

        public UserSelectionBAL()
        {
            _userSelectionDAL = new UserSelectionDAL();
        }

        public Tuple<string, IEnumerable<DtoStateOutModel>> GetState(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _userSelectionDAL.GetState(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoBaseInModel.Token);
                return null;
            }
        }
       
        public Tuple<string, IEnumerable<DtoRelationshipTypesOutModel>> GetRelationshipTypes(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _userSelectionDAL.GetRelationshipTypes(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        public Tuple<string, IEnumerable<DtoGetBeneficiaryPlansOutModel>> GetBeneficiaryPlans(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _userSelectionDAL.GetBeneficiaryPlans(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        public Tuple<string, IEnumerable<DtoGetI9AttachmentTypesOutModel>> GetI9AttachmentTypes(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _userSelectionDAL.GetI9AttachmentTypes(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoBaseInModel.Token);
                return null;
            }
        }
    }
}
