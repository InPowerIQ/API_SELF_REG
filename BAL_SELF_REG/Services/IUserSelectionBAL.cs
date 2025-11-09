/*--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			        When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Vignesh AB                                  10-APR-2023              		    Initial
Vignesh AB                                  05-SEP-2023              		    Added GetI9AttachmentTypes new method for I9 attachment.                      
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_SELF_REG.Models;

namespace BAL_SELF_REG.Services
{
    public interface IUserSelectionBAL
    {
        Tuple<string, IEnumerable<DtoStateOutModel>> GetState(DtoBaseInModel dtoBaseInModel);
    
        public Tuple<string, IEnumerable<DtoRelationshipTypesOutModel>> GetRelationshipTypes(DtoBaseInModel dtoBaseInModel);

        public Tuple<string, IEnumerable<DtoGetBeneficiaryPlansOutModel>> GetBeneficiaryPlans(DtoBaseInModel dtoBaseInModel);

        public Tuple<string, IEnumerable<DtoGetI9AttachmentTypesOutModel>> GetI9AttachmentTypes(DtoBaseInModel dtoBaseInModel);
    }

}
