/*--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			        When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Kasi Priyanka V, Muthupandi K               10-APR-2023              		    Initial
Padmanaban R                     
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_SELF_REG.Models;

namespace BAL_SELF_REG.Services
{
    public interface ITFASelfRegBAL
    {
        #region Self Registration and New User TFA methods
        Tuple<string, string> UserVerifiedlogin(DtoTFALoginInModel dtoTFALoginInModel);

        Tuple<string, DtoTFAContactInfoOutModel> GetTFAContactInfo(DtoTFAContactInfoInModel dtoTFAContactInfoInModel);

        Tuple<string, DtoTFASelAccessCodeOutModel> SendTFASelAccCode(DtoTFASelAccessCodeInModel dtoTFASelAccessCodeInModel);

        Tuple<string, DtoValAccCodeOutModel> ValTFASelAccCode(DtoValAccCodeInModel dtoValAccCodeInModel);

        #endregion

        #region New User Registration and Forget password users

        Tuple<string, string> NewUserVerification(DtoNewUserVerificationInModel dtoNewUserVerificationInModel);
        Tuple<string, GetUserNameOutModel> GetUserName(DtoBaseInModel dtoBaseInModel);

        #endregion

    }
}
