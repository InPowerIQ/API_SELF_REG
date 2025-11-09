/*------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                                What 
------------------------------------------------------------------------------------------------------------------------------------------------------------
Muthupandi K, Vignesh AB                10-APR-2023              		    Initial
Vignesh AB                              05-SEP-2024                         Added new methods for I9 document changes objects                       
----------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_SELF_REG.Helper;
using System.ComponentModel.DataAnnotations;

namespace DAL_SELF_REG.Models
{
    public class DtoGetSelfRegAttachmentInfoInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? SelfRegInvDtlID { get; set; }
    }

    public class DtoGetSelfRegAttachmentInfoOutModel
    {
        [IDORStrLength]
        public string? AttID { get; set; }
        [StringLength(200)]
        public string? FileDesc { get; set; }
        [StringLength(60)]
        public string? FileName { get; set; }
        [IDORStrLength]
        public string? AttTypeID { get; set; }
        [StringLength(60)]
        public string? InviteDesc { get; set; }
        [StringLength(1)]
        public string? AllowMultipleFlag { get; set; }
        [StringLength(1)]
        public string? RequiredFlag { get; set; }
        [StringLength(20)]
        public string? FileType { get; set; }
        
    }

    public class DtoImportFileSelfRegAttachmentInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? SelfRegInvDtlID { get; set; }

        [OrchrStringLength(200)]
        [AntiXssText]
        public string? FileDesc { get; set; }

        [OrchrStringLength(60)]
        [AntiXssText]
        public string? FileName { get; set; }

        [OrchrStringLength(20)]
        [AntiXssText]
        public string? FileType { get; set; }
        public byte[] filebyte { get; set; }
    }

    public class DtoExportFileSelfRegAttachmentInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? SelfRegAttID { get; set; }
    }

    public class DtoExportFileSelfRegAttachmentOutModel
    {
        [StringLength(200)]
        public string? ExportFileName { get; set; }

    }
    public class DtoSelfRegExportFileOutModel
    {
        [StringLength(200)]
        public string? ExportFileName { get; set; }

        public byte[]? ExportFile { get; set; }
    }

    public class DtoUpdateSelfRegAttDescInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? SelfRegAttID { get; set; }

        [OrchrStringLength(200)]
        [AntiXssText]
        public string? FileDesc { get; set; }
    }

    public class DtoDeleteSelfRegAttInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? SelfRegAttID { get; set; }
    }

    public class DtoGetSelfRegI9AttachmentInfoInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? SelfRegInvDtlID { get; set; }
    }

    public class DtoGetSelfRegI9AttachmentInfoOutModel
    {
        [IDORStrLength]
        public string? AttID { get; set; }
        [StringLength(200)]
        public string? FileDesc { get; set; }
        [StringLength(60)]
        public string? FileName { get; set; }
        [IDORStrLength]
        public string? AttTypeID { get; set; }
        [StringLength(60)]
        public string? InviteDesc { get; set; }
        [StringLength(1)]
        public string? AllowMultipleFlag { get; set; }
        [StringLength(1)]
        public string? RequiredFlag { get; set; }
        [StringLength(20)]
        public string? FileType { get; set; }
        [StringLength(10)]
        public string? I9AttTypCode { get; set; }
        [StringLength(4000)]
        public string? I9AttDesc { get; set; }
        [StringLength(30)]
        public string? ListType { get; set; }
    }

    public class DtoImportSelfRegI9AttachmentInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? SelfRegInvDtlID { get; set; }

        [OrchrStringLength(200)]
        [AntiXssText]
        public string? FileDesc { get; set; }

        [OrchrStringLength(60)]
        [AntiXssText]
        public string? FileName { get; set; }

        [OrchrStringLength(20)]
        [AntiXssText]
        public string? FileType { get; set; }

        [StringLength(10)]
        public string? I9AttTypCode { get; set; }
        public byte[] filebyte { get; set; }
    }
}
