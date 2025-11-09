/*--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			        When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Kasi Priyanka V, Muthupandi K               10-APR-2023              		    Initial
Padmanaban R                     
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_SELF_REG.Extension;
using DAL_SELF_REG.Models;
using DAL_SELF_REG.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace BAL_SELF_REG.Services
{
    public class TFASelfRegBAL : ITFASelfRegBAL
    {
        private TFASelRegDAL _tfaSelRegDAL;

        public TFASelfRegBAL(IHttpContextAccessor CurrentHttpContext, IConfiguration Configuration)
        {
            _tfaSelRegDAL = new TFASelRegDAL();
        }

        #region Self Registration and New User TFA methods
        public Tuple<string, string> UserVerifiedlogin(DtoTFALoginInModel dtoTFALoginInModel)
        {
            try
            {
                return _tfaSelRegDAL.UserVerifiedlogin(dtoTFALoginInModel);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoTFALoginInModel.Token);
                return null;
            }
        }
        public Tuple<string, DtoTFAContactInfoOutModel> GetTFAContactInfo(DtoTFAContactInfoInModel dtoTfaContactInfoInModel)
        {

            try
            {
                return _tfaSelRegDAL.GetTFAContactInfo(dtoTfaContactInfoInModel);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoTfaContactInfoInModel.Token);
                return null;
            }
        }

        public Tuple<string, DtoTFASelAccessCodeOutModel> SendTFASelAccCode(DtoTFASelAccessCodeInModel dtoTFASelAccessCodeInModel)
        {
            try
            {
                return _tfaSelRegDAL.SendTFASelAccCode(dtoTFASelAccessCodeInModel);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoTFASelAccessCodeInModel.Token);
                return null;
            }
        }

        public Tuple<string, DtoValAccCodeOutModel> ValTFASelAccCode(DtoValAccCodeInModel dtoValAccCodeInModel)
        {

            try
            {
                return _tfaSelRegDAL.ValTFASelAccCode(dtoValAccCodeInModel);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoValAccCodeInModel.Token);
                return null;
            }
        }
        #endregion

        #region New users and Forget password users

        public Tuple<string, string> NewUserVerification(DtoNewUserVerificationInModel dtoNewUserVerificationInModel)
        {
            try
            {
                return _tfaSelRegDAL.NewUserVerification(dtoNewUserVerificationInModel);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoNewUserVerificationInModel.Token);
                return null;
            }
        }

        public Tuple<string, GetUserNameOutModel> GetUserName(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _tfaSelRegDAL.GetUserName(dtoBaseInModel);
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