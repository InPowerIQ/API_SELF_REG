/*=======================================================================================================================================================================
---------------------------------------API Objects------------------------------------------------------------------------------------------------------------------------
Controller                              IBAL                         	BAL		 			            DAL		 			            Model                   
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
EmployeeVerificationController.cs       IEmployeeVerificationBAL.cs     EmployeeVerificationBAL.cs      EmployeeVerificationDAL.cs	    EmployeeVerificationModels.cs  
                           
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			        When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Muthupandi K, Vignesh AB                    10-APR-2023              		    Initial

Santhosh S                                  27-MAY-2024                         Removing Controller suffix in application log.                    
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
using API_SELF_REG.JWT;
using BAL_SELF_REG.Services;
using DAL_SELF_REG.Extension;
using DAL_SELF_REG.Helper;
using DAL_SELF_REG.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DAL_SELF_REG.AES_Services;

namespace API_SELF_REG.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeVerificationController : ControllerBase
    {
        private readonly IEmployeeVerificationBAL _employeeVerificationBAL;
        public IConfiguration _configuration { get; set; }
        private readonly IJWTRepository _jwtManager;

        public EmployeeVerificationController(
            IEmployeeVerificationBAL VerificationService,
            IConfiguration configuration,
            IJWTRepository jwtManager)
        {
            _employeeVerificationBAL = VerificationService;
            this._jwtManager = jwtManager;
            _configuration = configuration;
            EncodeHelper.SetConfiguration(configuration);
        }
        [AllowAnonymous]
        [HttpPost]
        [Route("GetSelfRegUrlVerification")]
        public IActionResult GetSelfRegUrlVerification(DtoSelfRegUrlVerificationInModel dtoSelfRegUrlVerificationInModel)
        {
            string? referer = Request.Headers["Referer"].FirstOrDefault();
            string? sourceAppName = Request.Headers["SourceAppName"].FirstOrDefault();
            string? userAgentInfo = Request.Headers["User-Agent"].FirstOrDefault();
            string? aspSessionID = Request.Headers["AspSessionID"].FirstOrDefault();

            if (userAgentInfo == null || userAgentInfo == "")
            {
                return BadRequest();  // returns 400
            }

            if (referer != null)
            {

                var response = _employeeVerificationBAL.GetSelfRegUrlVerification(dtoSelfRegUrlVerificationInModel, userAgentInfo, sourceAppName, aspSessionID);
                string? portSessionID = response.Item2.TfaportsessionID;
                try
                {
                    if (response != null)
                    {
                        if (response.Item1 == "UNAUTHORIZED")
                        {
                            return Unauthorized();
                        }
                        else if (response.Item1 == "SUCCESS")
                        {

                            string tFAPortPortSessionID = response.Item2.TfaportsessionID;
                            using (AESEncrypt aESEncrypt = new(response.Item2.EncryptKey, "Token"))
                            {
                                response.Item2.TfaportsessionID = aESEncrypt.ToEnc(response.Item2.TfaportsessionID);
                            }
                            //Generate Token
                            var Token = _jwtManager.GenerateToken(response.Item2.TfaportsessionID, userAgentInfo, response.Item2.EncryptKey);
                            if (Token == null)
                            {
                                return BadRequest();  // returns 400
                            }
                            else
                            {
                                DtoMNGSelfRegTokenInModel dtoMNGSelfRegTokenInModel = new DtoMNGSelfRegTokenInModel()
                                {
                                    Token = Token,
                                    TfaportsessionID = tFAPortPortSessionID
                                };
                                var message = _employeeVerificationBAL.MNGSelfRegToken(dtoMNGSelfRegTokenInModel);
                                if (message != "SUCCESS")
                                {
                                    SelfRegLogs.AddSelfRegTFALog("GetSelfRegUrlVerification", "EmployeeVerification", "API_SELF_REG", "Problem in insert the Token details in Active_User_Details table.", "", tFAPortPortSessionID);
                                }
                                else
                                {
                                    response.Item2.Token = Token;
                                }
                            }
                            StaticValues.TokenList.Add(response.Item2.Token, response.Item2.EncryptKey);
                            return Ok(response.Item2); // returns 200

                        }
                        else if (response.Item1 == "CANCELLED" || response.Item1 == "READYTOSYNC" || response.Item1 == "REJECTED" || response.Item1 == "SUBMITTED"
                                    || response.Item1 == "REINVITED" || response.Item1 == "EXPIRED" || response.Item1 == "LOCKED" || response.Item1 == "SESSION_RUNNING")
                        {
                            //return Ok(response.Item2); // returns 406
                            return StatusCode(StatusCodes.Status406NotAcceptable, response.Item1);
                        }
                        else if (response.Item1 == "USER_NOT_FOUND")
                        {
                            //return Ok(response.Item2); // returns 200
                            return StatusCode(StatusCodes.Status406NotAcceptable, response.Item1);
                        }
                        else if (response.Item1 != "SUCCESS")
                        {
                            //return Ok(response.Item2); // returns 200
                            return StatusCode(StatusCodes.Status500InternalServerError, response.Item1);
                        }
                        else
                        {
                            return Ok(response.Item2); // returns 200
                        }
                    }
                }
                catch (Exception ex)
                {
                    SelfRegLogs.AddLogForLogin(ex, portSessionID);
                    return StatusCode(StatusCodes.Status500InternalServerError);
                }

            }
            return BadRequest();


        }
    }
}
