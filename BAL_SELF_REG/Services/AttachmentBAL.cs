/*------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                                What 
------------------------------------------------------------------------------------------------------------------------------------------------------------
Muthupandi K, Vignesh AB                10-APR-2023              		    Initial
Vignesh AB                              05-SEP-2024                         Added new methods for I9 document changes objects                       
----------------------------------------------------------------------------------------------------------------------------------------------------------*/

using DAL_SELF_REG.Extension;
using DAL_SELF_REG.Models;
using DAL_SELF_REG.Services;

namespace BAL_SELF_REG.Services
{
    public class AttachmentBAL : IAttachmentBAL
    {
        private AttachmentDAL _attachmentDAL;

        public AttachmentBAL()
        {
            _attachmentDAL = new AttachmentDAL();
        }

        #region Self registration attachment
        public Tuple<string, IEnumerable<DtoGetSelfRegAttachmentInfoOutModel>> GetSelfRegAttachmentInfo(DtoGetSelfRegAttachmentInfoInModel dtoGetSelfRegAttachmentInfoInModel)
        {
            try
            {
                return _attachmentDAL.GetSelfRegAttachmentInfo(dtoGetSelfRegAttachmentInfoInModel);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoGetSelfRegAttachmentInfoInModel.Token);
                return null;
            }
        }

        public  string ImportFileSelfRegAttachment(DtoImportFileSelfRegAttachmentInModel dtoImportFileSelfRegAttachmentInModel)
        {
            try
            {
                return _attachmentDAL.ImportFileSelfRegAttachment(dtoImportFileSelfRegAttachmentInModel);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoImportFileSelfRegAttachmentInModel.Token);
                return null;
            }
        }

        public Tuple<string, DtoSelfRegExportFileOutModel> ExportFileSelfRegAttachment(DtoExportFileSelfRegAttachmentInModel dtoExportFileSelfRegAttachmentInModel)
        {
            try
            {
                return _attachmentDAL.ExportFileSelfRegAttachment(dtoExportFileSelfRegAttachmentInModel);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoExportFileSelfRegAttachmentInModel.Token);
                return null;
            }
        }

        public  string UpdateSelfRegAttDesc(DtoUpdateSelfRegAttDescInModel dtoUpdateSelfRegAttDescInModel)
        {
            try
            {
                return _attachmentDAL.UpdateSelfRegAttDesc(dtoUpdateSelfRegAttDescInModel);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoUpdateSelfRegAttDescInModel.Token);
                return null;
            }
        }

        public string DeleteSelfRegAtt(DtoDeleteSelfRegAttInModel dtoDeleteSelfRegAttInModel)
        {
            try
            {
                return _attachmentDAL.DeleteSelfRegAtt(dtoDeleteSelfRegAttInModel);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoDeleteSelfRegAttInModel.Token);
                return null;
            }
        }
        #endregion

        #region Self Registration i9-attachment
        public Tuple<string, IEnumerable<DtoGetSelfRegI9AttachmentInfoOutModel>> GetSelfRegI9AttachmentInfo(DtoGetSelfRegI9AttachmentInfoInModel dtoGetSelfRegI9AttachmentInfoInModel)
        {
            try
            {
                return _attachmentDAL.GetSelfRegI9AttachmentInfo(dtoGetSelfRegI9AttachmentInfoInModel);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoGetSelfRegI9AttachmentInfoInModel.Token);
                return null;
            }
        }

        public string ImportSelfRegI9Attachment(DtoImportSelfRegI9AttachmentInModel dtoImportSelfRegI9AttachmentInModel)
        {
            try
            {
                return _attachmentDAL.ImportSelfRegI9Attachment(dtoImportSelfRegI9AttachmentInModel);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoImportSelfRegI9AttachmentInModel.Token);
                return null;
            }
        }

        #endregion
    }
}
