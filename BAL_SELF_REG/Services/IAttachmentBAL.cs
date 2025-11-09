/*------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                                What 
------------------------------------------------------------------------------------------------------------------------------------------------------------
Muthupandi K, Vignesh AB                10-APR-2023              		    Initial
Vignesh AB                              05-SEP-2024                         Added new methods for I9 document changes objects                       
----------------------------------------------------------------------------------------------------------------------------------------------------------*/

using DAL_SELF_REG.Models;

namespace BAL_SELF_REG.Services
{

    public interface IAttachmentBAL
    {
        #region Self registration attachment
        public Tuple<string, IEnumerable<DtoGetSelfRegAttachmentInfoOutModel>> GetSelfRegAttachmentInfo(DtoGetSelfRegAttachmentInfoInModel dtoSelfRegAttachmentInfoInModel);
        public string ImportFileSelfRegAttachment(DtoImportFileSelfRegAttachmentInModel dtoImportFileSelfRegAttachmentInModel);
        public Tuple<string, DtoSelfRegExportFileOutModel> ExportFileSelfRegAttachment(DtoExportFileSelfRegAttachmentInModel dtoExportFileSelfRegAttachmentInModel);
        public string UpdateSelfRegAttDesc(DtoUpdateSelfRegAttDescInModel dtoUpdateSelfRegAttDescInModel);
        public string DeleteSelfRegAtt(DtoDeleteSelfRegAttInModel dtoDeleteSelfRegAttInModel);
        #endregion

        #region Self Registration i9-attachment
        public Tuple<string, IEnumerable<DtoGetSelfRegI9AttachmentInfoOutModel>> GetSelfRegI9AttachmentInfo(DtoGetSelfRegI9AttachmentInfoInModel dtoSelfRegI9AttachmentInfoInModel);
        public string ImportSelfRegI9Attachment(DtoImportSelfRegI9AttachmentInModel dtoImportSelfRegI9AttachmentInModel);
        #endregion
    }
}
