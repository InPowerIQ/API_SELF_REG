/*=======================================================================================================================================================================
---------------------------------------API Objects------------------------------------------------------------------------------------------------------------------------
Controller                              IBAL                         	BAL		 			            DAL		 			            Model                   
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
TFASelRegController.cs                  ITFASelRegBAL.cs                TFASelRegBAL.cs                 TFASelRegDAL.cs	                TFASelRegModels.cs  
                           
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			        When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Kasi Priyanka V, Muthupandi K               10-APR-2023              		    Initial
Padmanaban R                     
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
using BAL_SELF_REG.Services;
using DAL_SELF_REG.Extension;
using DAL_SELF_REG.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_SELF_REG.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class TFASelfRegController : ControllerBase
    {
        private readonly ITFASelfRegBAL _tfaSelfRegBAL;

        public TFASelfRegController(ITFASelfRegBAL tFASelfRegBAL)
        {
            _tfaSelfRegBAL = tFASelfRegBAL;
        }

        #region Self Registration and New User TFA methods
        [HttpPost("UserVerifiedlogin")]
        public IActionResult UserVerifiedlogin(DtoTFALoginInModel dtoTFALoginInModel)
        {
            try
            {
                var userVerifiedloginResponse = _tfaSelfRegBAL.UserVerifiedlogin(dtoTFALoginInModel);
                if (userVerifiedloginResponse != null)
                {
                    if (userVerifiedloginResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(userVerifiedloginResponse.Item2);
                        return Ok(userVerifiedloginResponse.Item2);
                    }                                                                                                   // returns 200 
                    else if (userVerifiedloginResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, userVerifiedloginResponse.Item1);       // returns 500 
                }
                return StatusCode(StatusCodes.Status500InternalServerError);                                            // returns 500  
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoTFALoginInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);                                            // returns 500  
            }

        }

        [HttpPost("GetTFAContactInfo")]
        public IActionResult GetTFAContactInfo([FromBody] DtoTFAContactInfoInModel dtoTFAContactInfoInModel)
        {
            try
            {
                var getTFAContactInfoResponse = _tfaSelfRegBAL.GetTFAContactInfo(dtoTFAContactInfoInModel);
                if (getTFAContactInfoResponse != null)
                {
                    if (getTFAContactInfoResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getTFAContactInfoResponse.Item2);
                        return Ok(getTFAContactInfoResponse.Item2);
                    }                                                                                                   // returns 200 
                    else if (getTFAContactInfoResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getTFAContactInfoResponse.Item1);       // returns 500 
                }
                return StatusCode(StatusCodes.Status500InternalServerError);                                            // returns 500  
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoTFAContactInfoInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);                                            // returns 500  
            }
        }

        [HttpPost("SendTFASelAccCode")]
        public IActionResult SendTFASelAccCode([FromBody] DtoTFASelAccessCodeInModel dtoTFASelAccessCodeInModel)
        {
            try
            {
                var sendTFASelAccCodeResponse = _tfaSelfRegBAL.SendTFASelAccCode(dtoTFASelAccessCodeInModel);
                if (sendTFASelAccCodeResponse != null)
                {
                    if (sendTFASelAccCodeResponse.Item1 == "SUCCESS")
                    {
                        return Ok(sendTFASelAccCodeResponse.Item2);
                    }                                                                                                   // returns 200 
                    else if (sendTFASelAccCodeResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, sendTFASelAccCodeResponse.Item1);       // returns 500 
                }
                return StatusCode(StatusCodes.Status500InternalServerError);                                            // returns 500  
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoTFASelAccessCodeInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);                                            // returns 500  
            }
        }


        [HttpPost("ValTFASelAccCode")]
        public IActionResult ValTFASelAccCode([FromBody] DtoValAccCodeInModel dtoValAccCodeInModel)
        {            
            try
            {
                var valTFASelAccCodeResponse = _tfaSelfRegBAL.ValTFASelAccCode(dtoValAccCodeInModel);
                if (valTFASelAccCodeResponse != null)
                {
                    if (valTFASelAccCodeResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(valTFASelAccCodeResponse.Item2);
                        return Ok(valTFASelAccCodeResponse.Item2);
                    }                                                                                                   // returns 200 
                    else if (valTFASelAccCodeResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, valTFASelAccCodeResponse.Item1);        // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);                                            // returns 500  
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoValAccCodeInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);                                            // returns 500  
            }
        }
        #endregion

        #region For New User and Forget User's methods

        [HttpPost("NewUserVerification")]
        public IActionResult NewUserVerification(DtoNewUserVerificationInModel dtoNewUserVerificationInModel)
        {
            try
            {
                var newUserVerificationResponse = _tfaSelfRegBAL.NewUserVerification(dtoNewUserVerificationInModel);
                if (newUserVerificationResponse != null)
                {
                    if (newUserVerificationResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(newUserVerificationResponse.Item2);
                        return Ok(newUserVerificationResponse.Item2);
                    }                                                                                                   // returns 200
                    else if (newUserVerificationResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, newUserVerificationResponse.Item1);     // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);                                            // returns 500  
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoNewUserVerificationInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);                                            // returns 500  
            }
        }

        [HttpPost("GetUserName")]
        public IActionResult GetUserName(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                var getUserNameResponse = _tfaSelfRegBAL.GetUserName(dtoBaseInModel);
                if (getUserNameResponse != null)
                {
                    if (getUserNameResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getUserNameResponse.Item2);
                        return Ok(getUserNameResponse.Item2);                                                           // returns 200
                    }
                    else if (getUserNameResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getUserNameResponse.Item1);             // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);                                            // returns 500
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);                                            // returns 500  
            }
        }
        #endregion
    }
}