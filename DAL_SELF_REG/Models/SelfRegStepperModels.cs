/* --------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                         When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Vignesh AB                                  10-APR-2023              		    Initial
                    
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_SELF_REG.Helper;
using System.ComponentModel.DataAnnotations;

namespace DAL_SELF_REG.Models
{
    public class DtoSelfRegStepperOutModel
    {
        [StringLength(20)]
        public string? SelfRegFormTypCode { get; set; }
        [StringLength(40)]
        public string? FormTypDesc { get; set; }
        [StringLength(80)]
        public string? AttTypID { get; set; }
        [StringLength(80)]
        public string? CustomFormID { get; set; }
        [StringLength(60)]
        public string? InviteDesc { get; set; }
        [StringLength(1)]
        public string? RequiredFlag { get; set; }
        [StringLength(80)]
        public string? SelfRegInvDtlID { get; set; }
        [StringLength(80)]
        public string? SelfRegImgID { get; set; }
        [StringLength(60)]
        public string? ImageDesc { get; set; }
        public long? StepperNumber { get; set; }
    }

    public class DtoEmpSubmitOutModel
    {
        
        public long? StepperNumber { get; set; }

        [StringLength(60)]
        public string? StepperDesc { get; set; }
        
        [StringLength(4000)]
        public string? ActionDetails { get; set; }
    }

    public class DtoManageSelfRegSubmitInModel : DtoBaseInModel
    {
        [OrchrStringLength(10)]
        public string? Status { get; set; }
    }

    public class DtoGetGroupLogoOutModel
    {
        [StringLength(105)]
        public string? EmpName { get; set; }

        public byte[]? LogoFile { get; set; }
    }

    public class DtoSelfRegReportInModel
    {
        public Int64? SelfRegInvDtlID { get; set; }
    }
    public class DtoSelfRegReportReportOutModel
    {
        public byte[]? OutFile { get; set; }

        [StringLength(200)]
        public string? OutFileName { get; set; }

    }
}
