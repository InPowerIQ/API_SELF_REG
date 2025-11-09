/*=======================================================================================================================================================================
---------------------------------------API Objects------------------------------------------------------------------------------------------------------------------------
Controller                              IBAL                         	BAL		 			            DAL		 			            Model                   
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
EmployeeLoginController.cs              IEmployeeLoginBAL.cs            EmployeeLoginBAL.cs             EmployeeLoginDAL.cs	            EmployeeLoginModels.cs  
                           
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			        When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Muthupandi K, Vignesh AB                    10-APR-2023              		    Initial
Padmanaban R 

Santhosh S                                  27-MAY-2024                         Removing Controller suffix in application log.
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
using API_SELF_REG.JWT;
using BAL_SELF_REG.Services;
using DAL_SELF_REG.AES_Services;
using DAL_SELF_REG.Extension;
using DAL_SELF_REG.Helper;
using DAL_SELF_REG.Models;
using DAL_SELF_REG.OracleConnectionServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Oracle.ManagedDataAccess.Client;
using System.Data;
using System.Security.Claims;

namespace API_SELF_REG.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeLoginController : ControllerBase
    {
        private readonly IEmployeeLoginBAL _employeeLoginBAL;
        private readonly IJWTRepository _jwtRepository;
        public IConfiguration _configuration { get; set; }

        private IHttpContextAccessor _httpContextAccessor { get; set; }

        public EmployeeLoginController(
            IEmployeeLoginBAL ApproveService,
            IConfiguration configuration,
            IJWTRepository jwtRepository,
            IHttpContextAccessor httpContextAccessor)
        {
            _employeeLoginBAL = ApproveService;
            _configuration = configuration;
            _jwtRepository = jwtRepository;
            this._httpContextAccessor = httpContextAccessor;
        }

        [HttpPost("GetSelfRegUserPasswordVerification")]
        public IActionResult GetSelfRegUserPasswordVerification(DtoSelfRegUserPasswordVerificationInModel dtoSelfRegUserPasswordVerificationInModel)
        {
            try
            {
                var getSelfRegUserPasswordVerificationResponse = _employeeLoginBAL.GetSelfRegUserPasswordVerification(dtoSelfRegUserPasswordVerificationInModel);
                if (getSelfRegUserPasswordVerificationResponse != null)
                {
                    if (getSelfRegUserPasswordVerificationResponse.Item1 == "SUCCESS")
                    {
                        return Ok(getSelfRegUserPasswordVerificationResponse.Item2);
                    }                                                                                                               // returns 200
                    else if (getSelfRegUserPasswordVerificationResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getSelfRegUserPasswordVerificationResponse.Item1);  // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);                                                        // returns 500  
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoSelfRegUserPasswordVerificationInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);                                                        // returns 500  
            }
        }

        [HttpPost("selfRegForgetPassword")]
        public IActionResult selfRegForgetPassword(DtoBaseInModel DtoBaseInModel)
        {
            try
            {
                var selfRegForgetPasswordResponse = _employeeLoginBAL.selfRegForgetPassword(DtoBaseInModel);
                if (selfRegForgetPasswordResponse != null)
                {
                    if (selfRegForgetPasswordResponse == "SUCCESS")
                    {
                        return Ok(selfRegForgetPasswordResponse);                                                                   // returns 200
                    }
                    else if (selfRegForgetPasswordResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    else if (selfRegForgetPasswordResponse == "ACCOUNT_LOCKED")                                                     // returns 406
                    {
                        return StatusCode(StatusCodes.Status406NotAcceptable, "ACCOUNT_LOCKED");
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, selfRegForgetPasswordResponse);                     // returns 500
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, DtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);                                                        // returns 500  
            }
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("Refresh")]
        public IActionResult Refresh(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                if (!StaticValues.TokenList.Any(s => s.Key == dtoBaseInModel.Token))
                {
                    return Unauthorized();  // returns 401
                }
                //Verify the Token is Valid
                bool isValidToken = _jwtRepository.VerifyValidToken(dtoBaseInModel.Token);
                if (isValidToken)
                {
                    return Ok(dtoBaseInModel.Token);  // returns 401
                }


                //Verify the Token is expired and it expied within 15mins
                bool isTokenExpired = _jwtRepository.VerifyExpiredToken(dtoBaseInModel.Token);
                if (!isTokenExpired)
                {
                    return Unauthorized("TokenExpired");  // returns 401
                }

                // Get Browser Details
                string? browserDetailsFromReq = Request.Headers["User-Agent"].FirstOrDefault();

                string? sessionIDFromReq = Request.Headers["AspSessionID"].FirstOrDefault();

                DtoMNGSelfRegTokenInModel dtoMNGSelfRegTokenInModel = new DtoMNGSelfRegTokenInModel();


                string encryptKey = StaticValues.TokenList.FirstOrDefault(x => x.Key == dtoBaseInModel.Token).Value;
                string browPubKey = StaticValues.browPubKey.FirstOrDefault(x => x.Key == dtoBaseInModel.Token).Value;
                string apiPvtKey = StaticValues.apiPvtKey.FirstOrDefault(x => x.Key == dtoBaseInModel.Token).Value;
                string portSessionIDFromReq = "";
                using (AESEncrypt aesEncrypt = new(encryptKey, dtoBaseInModel.Token))
                {
                    portSessionIDFromReq = aesEncrypt.ToDec(dtoBaseInModel.PortSessionID);
                }

                // Get Claims from Expired Token
                var principal = _jwtRepository.GetPrincipalFromExpiredToken(dtoBaseInModel.Token, portSessionIDFromReq);
                var identity = principal.Identity as ClaimsIdentity;

                var claimEncryptedPortSessionID = identity?.Claims.Where(c => c.Type == "Info1")
               .Select(c => c.Value).SingleOrDefault();

                var claimEncryptedBrowserDetails = identity?.Claims.Where(c => c.Type == "Info2")
                      .Select(c => c.Value).SingleOrDefault();

                var claimEncryptedSessionID = identity?.Claims.Where(c => c.Type == "Info3")
                      .Select(c => c.Value).SingleOrDefault();

                string browserDetailsInToken = "";
                string portSessionIDInToken = "";
                string sessionIDInToken = "";

                using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                {
                    browserDetailsInToken = aesEncrypt.ToDec(claimEncryptedBrowserDetails.ToString());
                    portSessionIDInToken = aesEncrypt.ToDec(claimEncryptedPortSessionID.ToString());
                    sessionIDInToken = aesEncrypt.ToDec(claimEncryptedSessionID.ToString());
                }
               
                if (!string.Equals(portSessionIDFromReq, portSessionIDInToken) || !string.Equals(browserDetailsFromReq, browserDetailsInToken) || !string.Equals(sessionIDFromReq, sessionIDInToken))
                {
                    return Unauthorized();  // returns 401
                }

                // Verify Port Session Id is active
                string isValidSession = "";
                using (OracleDB oracle = new OracleDB())
                {
                    oracle.oraCmd = new OracleCommand(Procedures.SELF_REG_TOKEN_STATUS, oracle.oraCon);
                    oracle.oraCmd.BindByName = true;
                    oracle.oraCmd.CommandType = CommandType.StoredProcedure;
                    oracle.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoBaseInModel.Token;
                    oracle.oraCmd.Parameters.Add("P_SEL_REG_PORT_SESSION_ID", OracleDbType.Int64).Value = Convert.ToInt64(portSessionIDFromReq);
                    oracle.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    oracle.oraCmd.CommandTimeout = 0;
                    oracle.oraCmd.ExecuteNonQuery();
                    isValidSession = oracle.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                }
                if (isValidSession != "VALID")
                {
                    return Unauthorized();
                }

                // Generate New Token
                string token = _jwtRepository.GenerateToken(claimEncryptedPortSessionID, browserDetailsFromReq, encryptKey);
                if (token == null && token == "")
                {
                    return Unauthorized();                                                                              // returns 401
                }
                else
                {

                    dtoMNGSelfRegTokenInModel.Token = token;
                    dtoMNGSelfRegTokenInModel.TfaportsessionID = portSessionIDFromReq;
                    var message = _employeeLoginBAL.MNGSelfRegToken(dtoMNGSelfRegTokenInModel);
                    if (message != "SUCCESS")
                    {
                        SelfRegLogs.AddSelfRegTFALog("Refresh", "EmployeeLogin", "API_SELF_REG", "Problem in insert the request details in Active_User_Details table.", dtoBaseInModel.Token, "");
                    }
                }

                StaticValues.TokenList.Remove(dtoBaseInModel.Token);
                StaticValues.TokenList.Add(token, encryptKey);
                StaticValues.browPubKey.Remove(dtoBaseInModel.Token);
                StaticValues.browPubKey.Add(token, browPubKey);
                StaticValues.apiPvtKey.Remove(dtoBaseInModel.Token);
                StaticValues.apiPvtKey.Add(token, apiPvtKey);
                return Ok(token);

            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);                                                // returns 500             
            }
        }

        [HttpPost]
        [Route("Logout")]
        public IActionResult Logout(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string encryptKey = StaticValues.TokenList.FirstOrDefault(x => x.Key == dtoBaseInModel.Token).Value;
                string portSessionIDFromReq = "";
                using (AESEncrypt aesEncrypt = new(encryptKey, dtoBaseInModel.Token))
                {
                    portSessionIDFromReq = aesEncrypt.ToDec(dtoBaseInModel.PortSessionID);
                }
                string logoutResult = "";
                //Get Token from browser Request
                using (OracleDB oracle = new OracleDB())
                {
                    oracle.oraCmd = new OracleCommand(Procedures.SELF_REG_VALIDATE_LOGOUT, oracle.oraCon);
                    oracle.oraCmd.BindByName = true;
                    oracle.oraCmd.CommandType = CommandType.StoredProcedure;
                    oracle.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoBaseInModel.Token;
                    oracle.oraCmd.Parameters.Add("P_LOGOUT_REASON", OracleDbType.Varchar2).Value = "";
                    oracle.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    oracle.oraCmd.Parameters.Add("P_RESULT", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    oracle.oraCmd.CommandTimeout = 0;
                    oracle.oraCmd.ExecuteNonQuery();
                    logoutResult = oracle.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                }
                if (logoutResult == "SUCCESS")
                {
                    StaticValues.TokenList.Remove(dtoBaseInModel.Token);
                    StaticValues.browPubKey.Remove(dtoBaseInModel.Token);
                    StaticValues.apiPvtKey.Remove(dtoBaseInModel.Token);
                    var message = SelfRegLogs.AddSelRegActivity("api/Login/Logout", JsonConvert.SerializeObject(dtoBaseInModel), portSessionIDFromReq, dtoBaseInModel.Token, 200, "");
                    if (message.Item1 != "SUCCESS")
                    {
                        SelfRegLogs.AddSelfRegTFALog("Logout", "EmployeeLogin", "API_SELF_REG", "Problem in insert the request details in Active_User_Details table.", dtoBaseInModel.Token, "");
                    }
                    //return Content("Logout Succeed", logoutResult.Item2);                                                         // returns 200
                    return Ok(logoutResult);                                                                                        // returns 200
                }
                return BadRequest("Logout Failed");                                                                                 // returns 400
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);                                                        // returns 500             
            }
        }

    }
}
