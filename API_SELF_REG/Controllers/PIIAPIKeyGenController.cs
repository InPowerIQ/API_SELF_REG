/*=======================================================================================================================================================================
---------------------------------------API Objects------------------------------------------------------------------------------------------------------------------------
Controller                              IBAL                         	BAL		 			            DAL		 			            Model                   
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
PIIAPIKeyGenController.cs               IPIIAPIKeyGenBAL.cs             PIIAPIKeyGenBAL.cs              PIIAPIKeyGenDAL.cs	            PIIAPIKeyGenModels.cs  
                           
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			        When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Padmanaban R                                10-APR-2023              		    Initial
                    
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
    public class PIIAPIKeyGenController : ControllerBase
    {
        private readonly IPIIAPIKeyGenBAL _pIIAPIKeyGenBAL;
        public PIIAPIKeyGenController(IPIIAPIKeyGenBAL pIIAPIKeyGenBAL)
        {
            _pIIAPIKeyGenBAL = pIIAPIKeyGenBAL;
        }
        #region PII Key Generation
        [HttpPost("PiiApiKeyGen")]
        public IActionResult PiiApiKeyGen([FromBody] PIIBrowKeyInModel pIIBrowKeyInModel)
        {
            try
            {
                var PiiApiKeyGenResponse = _pIIAPIKeyGenBAL.PiiApiKeyGen(pIIBrowKeyInModel);
                if (PiiApiKeyGenResponse != null)
                {
                    if (PiiApiKeyGenResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(PiiApiKeyGenResponse.Item2);
                        return Ok(PiiApiKeyGenResponse.Item2);                                                  // returns 200
                    }
                    else if (PiiApiKeyGenResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, PiiApiKeyGenResponse.Item1);    // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);                                    // returns 500
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, pIIBrowKeyInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);                                    // returns 500  
            }
        }
        #endregion
    }
}
