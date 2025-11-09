/*=======================================================================================================================================================================
---------------------------------------API Objects------------------------------------------------------------------------------------------------------------------------
Controller                              IBAL                         	BAL		 			            DAL		 			            Model                   
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
AttachmentController.cs                 IAttachmentBAL.cs               AttachmentBAL.cs                AttachmentDAL.cs	            AttachmentModels.cs  
                           
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			        When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Muthupandi K, Vignesh AB                    10-APR-2023              		    Initial
Vignesh AB                                  05-SEP-2024                         Added new methods for I9 document changes objects                     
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
    public class AttachmentController : ControllerBase
    {
        private readonly IAttachmentBAL _attachmentBAL;
        public AttachmentController(IAttachmentBAL attachmentBAL)
        {
            _attachmentBAL = attachmentBAL;
        }

        #region Self Registration Attachment
        [HttpPost("GetSelfRegAttachmentInfo")]
        public IActionResult GetSelfRegAttachmentInfo(DtoGetSelfRegAttachmentInfoInModel dtoGetSelfRegAttachmentInfoInModel)
        {
            try
            {
                var getSelfRegAttachmentInfoResponse = _attachmentBAL.GetSelfRegAttachmentInfo(dtoGetSelfRegAttachmentInfoInModel);
                if (getSelfRegAttachmentInfoResponse != null)
                {
                    if (getSelfRegAttachmentInfoResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getSelfRegAttachmentInfoResponse.Item2);
                        return Ok(getSelfRegAttachmentInfoResponse.Item2);
                    }                                                                                                       // returns 200
                    else if (getSelfRegAttachmentInfoResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getSelfRegAttachmentInfoResponse.Item1);    // returns 500  
                }
                return StatusCode(StatusCodes.Status500InternalServerError);                                                // returns 500  
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoGetSelfRegAttachmentInfoInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);                                                // returns 500  
            }
        }

        [HttpPost("ImportFileSelfRegAttachment")]
        public IActionResult ImportFileSelfRegAttachment(DtoImportFileSelfRegAttachmentInModel dtoImportFileSelfRegAttachmentInModel)
        {
            try
            {
                var importFileSelfRegAttachmentResponse = _attachmentBAL.ImportFileSelfRegAttachment(dtoImportFileSelfRegAttachmentInModel);
                if (importFileSelfRegAttachmentResponse != null)
                {
                    if (importFileSelfRegAttachmentResponse == "SUCCESS")
                    {
                        return Ok(importFileSelfRegAttachmentResponse);                                                     // returns 200
                    }
                    else if (importFileSelfRegAttachmentResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, importFileSelfRegAttachmentResponse);       // returns 500  
                }
                return StatusCode(StatusCodes.Status500InternalServerError);                                                // returns 500  
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoImportFileSelfRegAttachmentInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);                                                // returns 500  
            }
        }

        [HttpPost("ExportFileSelfRegAttachment")]
        public IActionResult ExportFileSelfRegAttachment(DtoExportFileSelfRegAttachmentInModel dtoExportFileSelfRegAttachmentInModel)
        {
            try
            {
                var exportFileSelfRegAttachmentResponse = _attachmentBAL.ExportFileSelfRegAttachment(dtoExportFileSelfRegAttachmentInModel);
                if (exportFileSelfRegAttachmentResponse != null)
                {
                    if (exportFileSelfRegAttachmentResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(exportFileSelfRegAttachmentResponse.Item2);
                        return Ok(exportFileSelfRegAttachmentResponse.Item2);                                               // returns 200
                    }
                    else if (exportFileSelfRegAttachmentResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, exportFileSelfRegAttachmentResponse.Item1); // returns 500  
                }
                return StatusCode(StatusCodes.Status500InternalServerError);                                                // returns 500  
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoExportFileSelfRegAttachmentInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);                                                // returns 500  
            }
        }

        [HttpPost("UpdateSelfRegAttDesc")]
        public IActionResult UpdateSelfRegAttDesc(DtoUpdateSelfRegAttDescInModel dtoUpdateSelfRegAttDescInModel)
        {
            try
            {
                var updateSelfRegAttDescResponse = _attachmentBAL.UpdateSelfRegAttDesc(dtoUpdateSelfRegAttDescInModel);
                if (updateSelfRegAttDescResponse != null)
                {
                    if (updateSelfRegAttDescResponse == "SUCCESS")
                    {
                        return Ok(updateSelfRegAttDescResponse);
                    }                                                                                                       // returns 200
                    else if (updateSelfRegAttDescResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, updateSelfRegAttDescResponse);              // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);                                                // returns 500
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoUpdateSelfRegAttDescInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);                                                // returns 500  
            }
        }

        [HttpPost("DeleteSelfRegAtt")]
        public IActionResult DeleteSelfRegAtt(DtoDeleteSelfRegAttInModel dtoDeleteSelfRegAttInModel)
        {
            try
            {
                var deleteSelfRegAttResponse = _attachmentBAL.DeleteSelfRegAtt(dtoDeleteSelfRegAttInModel);
                if (deleteSelfRegAttResponse != null)
                {
                    if (deleteSelfRegAttResponse == "SUCCESS")
                    {
                        return Ok(deleteSelfRegAttResponse);
                    }                                                                                                       // returns 200
                    else if (deleteSelfRegAttResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, deleteSelfRegAttResponse);                  // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);                                                // returns 500
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoDeleteSelfRegAttInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);                                                // returns 500  
            }
        }
        #endregion

        #region Self Registration i9-attachment
        [HttpPost("GetSelfRegI9AttachmentInfo")]
        public IActionResult GetSelfRegI9AttachmentInfo(DtoGetSelfRegI9AttachmentInfoInModel dtoGetSelfRegI9AttachmentInfoInModel)
        {
            try
            {
                var getSelfRegI9AttachmentInfoResponse = _attachmentBAL.GetSelfRegI9AttachmentInfo(dtoGetSelfRegI9AttachmentInfoInModel);
                if (getSelfRegI9AttachmentInfoResponse != null)
                {
                    if (getSelfRegI9AttachmentInfoResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getSelfRegI9AttachmentInfoResponse.Item2);
                        return Ok(getSelfRegI9AttachmentInfoResponse.Item2);
                    }                                                                                                       // returns 200
                    else if (getSelfRegI9AttachmentInfoResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getSelfRegI9AttachmentInfoResponse.Item1);    // returns 500  
                }
                return StatusCode(StatusCodes.Status500InternalServerError);                                                // returns 500  
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoGetSelfRegI9AttachmentInfoInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);                                                // returns 500  
            }
        }

        [HttpPost("ImportSelfRegI9Attachment")]
        public IActionResult ImportSelfRegI9Attachment(DtoImportSelfRegI9AttachmentInModel dtoImportSelfRegI9AttachmentInModel)
        {
            try
            {
                var importSelfRegI9AttachmentResponse = _attachmentBAL.ImportSelfRegI9Attachment(dtoImportSelfRegI9AttachmentInModel);
                if (importSelfRegI9AttachmentResponse != null)
                {
                    if (importSelfRegI9AttachmentResponse == "SUCCESS")
                    {
                        return Ok(importSelfRegI9AttachmentResponse);                                                     // returns 200
                    }
                    else if (importSelfRegI9AttachmentResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, importSelfRegI9AttachmentResponse);       // returns 500  
                }
                return StatusCode(StatusCodes.Status500InternalServerError);                                                // returns 500  
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoImportSelfRegI9AttachmentInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);                                                // returns 500  
            }
        }
        #endregion
    }
}
