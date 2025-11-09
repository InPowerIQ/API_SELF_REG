/*--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			        When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Vignesh AB                                  10-APR-2023              		    Initial
Vignesh AB                                  05-SEP-2023              		    Added GetI9AttachmentTypes new method for I9 attachment.                      
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_SELF_REG.Helper;
using System.ComponentModel.DataAnnotations;

namespace DAL_SELF_REG.Models
{
    public class DtoStateOutModel
    {
        [IDORStrLength]
        public string? StateID { get; set; }
        [StringLength(42)]
        public string? StateName { get; set; }
        [StringLength(2)]
        public string? StateCode { get; set; }
    }

    public class DtoRelationshipTypesOutModel
    {
        [IDORStrLength]
        public string? RelationTypeID { get; set; }
        [StringLength(10)]
        public string? RelationCode { get; set; }
        [StringLength(60)]
        public string? RelationDesc { get; set; }
    }

    public class DtoGetBeneficiaryPlansOutModel
    {
        [IDORStrLength]
        public string? PlanID { get; set; }

        [StringLength(10)]
        public string? PlanNumber { get; set; }

        [StringLength(60)]
        public string? PlanDesc { get; set; }
    }

    public class DtoGetI9AttachmentTypesOutModel
    {
        [IDORStrLength]
        public string? SelfRegI9AttTypID { get; set; }
        [StringLength(10)]
        public string? I9AttTypCode { get; set; }
        [StringLength(4000)]
        public string? I9AttDesc { get; set; }
        [StringLength(30)]
        public string? ListType { get; set; }
    }
}