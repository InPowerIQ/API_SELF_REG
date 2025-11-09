/*=======================================================================================================================================================================
---------------------------------------API Objects------------------------------------------------------------------------------------------------------------------------
Controller                              IBAL                         	BAL		 			            DAL		 			            Model                   
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
SelfRegTelerikReportController.cs       ISelfRegTelerikReportBAL.cs     SelfRegTelerikReportBAL.cs      SelfRegTelerikReportDAL.cs	    SelfRegTelerikReportModels.cs  
                           
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			        When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Muthupandi K                                10-APR-2023              		    Initial
                    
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
    public class SelfRegTelerikReportController : ControllerBase
    {
        private readonly ISelfRegTelerikReportBAL _selfRegTelerikReportBAL;
        private IWebHostEnvironment _webHostEnvironment { get; set; }

        public SelfRegTelerikReportController(ISelfRegTelerikReportBAL selfRegTelerikReportBAL, IWebHostEnvironment webHostEnvironment)
        {
            _selfRegTelerikReportBAL = selfRegTelerikReportBAL;
            _webHostEnvironment = webHostEnvironment;
        }

        [HttpPost]
        [Route("GetSelfRegReport")]
        public IActionResult GetSelfRegReport(DtoGetSelfRegReportInModel dtoGetSelfRegReportInModel)
        {
            try
            {
                var getSelfRegReportResponse = _selfRegTelerikReportBAL.GetSelfRegReport(dtoGetSelfRegReportInModel, _webHostEnvironment);
                if (getSelfRegReportResponse != null)
                {
                    if (getSelfRegReportResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getSelfRegReportResponse.Item2);
                        return Ok(getSelfRegReportResponse.Item2);                                                 // returns 200
                    }
                    else if (getSelfRegReportResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getSelfRegReportResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);                                // returns 500  
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoGetSelfRegReportInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);                                // returns 500  
            }

        }

        [HttpPost]
        [Route("GetReport")]
        public IActionResult GetReport(DtoGetReportInModel dtoGetReportInModel)
        {
            try
            {
                var getReportResponse = _selfRegTelerikReportBAL.GetReport(dtoGetReportInModel, _webHostEnvironment);
                if (getReportResponse != null)
                {
                    if (getReportResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getReportResponse.Item2);
                        return Ok(getReportResponse.Item2);                                                 // returns 200
                    }
                    else if (getReportResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getReportResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);                                // returns 500  
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoGetReportInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);                                // returns 500  
            }

        }
    }
}
