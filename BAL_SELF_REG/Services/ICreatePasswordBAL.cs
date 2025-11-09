/*--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			        When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Muthupandi K, Vignesh AB                    10-APR-2023              		    Initial
Thangadurai A                               27-sep-2024              		    Added SourceType column in DtoManageSelfRegPasswordOutModel for myORCHR app.         
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_SELF_REG.Models;

namespace BAL_SELF_REG.Services
{
    public interface ICreatePasswordBAL
    {
        public Tuple<string, DtoManageSelfRegPasswordOutModel> ManageSelfRegPassword(DtoManageSelfRegPasswordInModel dtoManageSelfRegPasswordInModel, string SuccessLoginURL);

    }
}
