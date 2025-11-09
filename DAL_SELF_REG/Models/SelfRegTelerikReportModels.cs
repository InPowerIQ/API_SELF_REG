/*--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			        When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Muthupandi K                                10-APR-2023              		    Initial
                    
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_SELF_REG.Helper;
using System.ComponentModel.DataAnnotations;

namespace DAL_SELF_REG.Models
{
    public class DtoSelfRegTelerikReportInModel : DtoBaseInModel
    {
        [OrchrRequired]
        public string reportName { get; set; }

        [OrchrRequired]
        public List<string[]> paramList { get; set; }

        [OrchrRequired]
        public string destFileFormat { get; set; }

    }
    public class DtoSelfRegTelerikReportOutModel
    {
        public byte[]? OutFile { get; set; }
        public string? OutFileName { get; set; }
        public string? errMsg { get; set; }
        public string? FileName { get; set; }
    }

    public class DtoGetSelfRegReportInModel : DtoBaseInModel
    {
        [OrchrRequired]
        [OrchrStringLength(80)]
        public string SelfRegInvHdrID { get; set; }

    }

    public class DtoGetSelfRegReportOutModel
    {
        [Required]
        public byte[]? DocumentBytes { get; set; }
        [Required]
        public string? DocumentName { get; set; }
        [Required]
        public string? MimeType { get; set; }
        [Required]
        public string? Extension { get; set; }
    }

    public class DtoGetReportInModel : DtoBaseInModel
    {
        [OrchrRequired]
        [IDORStrLength]
        public string SelfRegInvDtlID { get; set; }

    }

    public class DtoGetReportOutModel
    {
        [Required]
        public byte[]? DocumentBytes { get; set; }
        [Required]
        public string? DocumentName { get; set; }
        [Required]
        public string? MimeType { get; set; }
        [Required]
        public string? Extension { get; set; }
    }
}
