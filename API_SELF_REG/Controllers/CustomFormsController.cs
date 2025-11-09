/*=======================================================================================================================================================================
---------------------------------------API Objects------------------------------------------------------------------------------------------------------------------------
Controller                              IBAL                         	BAL		 			            DAL		 			            Model                   
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
CustomFormsController.cs                ICustomFormsBAL.cs              CustomFormsBAL.cs               CustomFormsDAL.cs	            CustomFormsModels.cs  
                           
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			        When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Theo T, Santhosh S, MuthuPandi K            10-APR-2023              		    Initial
                    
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
    public class CustomFormsController : ControllerBase
    {
        private readonly ICustomFormsBAL _customFormsBAL;
       
        public CustomFormsController(ICustomFormsBAL customFormsService)
        {
            _customFormsBAL = customFormsService;
        }

        [HttpPost]
        [Route("GetCustomForms")]
        public IActionResult GetCustomForms(GetCustomFormInModel getCustomFormInModel)
        {
            try
            {
                var getCustomFormsResponse = _customFormsBAL.GetCustomForms(getCustomFormInModel);
                if (getCustomFormsResponse != null)
                {
                    if (getCustomFormsResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getCustomFormsResponse.Item2);
                        return Ok(getCustomFormsResponse.Item2);                                                    // returns 200
                    }
                    else if (getCustomFormsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getCustomFormsResponse.Item1);      // returns 500 
                }
                return StatusCode(StatusCodes.Status500InternalServerError);                                        // returns 500 
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, getCustomFormInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }


        [HttpPost]
        [Route("GetSaveUpdateAnswer")]
        public IActionResult GetSaveUpdateAnswer(SaveCustomFormsInModel saveCustomFormsInModel)
        {
            try
            {
                var getSaveUpdateAnswerResponse = _customFormsBAL.GetSaveUpdateAnswer(saveCustomFormsInModel);
                if (getSaveUpdateAnswerResponse != null)
                {
                    if (getSaveUpdateAnswerResponse == "SUCCESS")
                    {
                        return Ok(getSaveUpdateAnswerResponse);                                                 // returns 200
                    }
                    else if (getSaveUpdateAnswerResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getSaveUpdateAnswerResponse);   // returns 500 
                }
                return StatusCode(StatusCodes.Status500InternalServerError);                                    // returns 500 
            }
            catch (Exception ex)
            {
                 SelfRegLogs.AddLogForToken(ex, saveCustomFormsInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     
            }
        }

        [HttpPost]
        [Route("GetAutoSaveUpdateAnswer")]
        public IActionResult GetAutoSaveUpdateAnswer(SaveAutoCFInModel saveCustomFormsInModel)
        {
            try
            {
                var getCustomFormsResponse = _customFormsBAL.GetAutoSaveUpdateAnswer(saveCustomFormsInModel);
                if (getCustomFormsResponse != null)
                {
                    if (getCustomFormsResponse.Item1 == "SUCCESS")
                    {
                        if (getCustomFormsResponse.Item2 != null)
                        {
                            TryValidateModel(getCustomFormsResponse.Item2);
                        }
                        return Ok(getCustomFormsResponse);                                                    // returns 200
                    }
                    else if (getCustomFormsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getCustomFormsResponse.Item1);      // returns 500 
                }
                return StatusCode(StatusCodes.Status500InternalServerError);                                        // returns 500 
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, saveCustomFormsInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
    }
}
