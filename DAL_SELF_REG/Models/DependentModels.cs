/*--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			        When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Vignesh AB                                  10-APR-2023              		    Initial
                    
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_SELF_REG.Helper;
using System.ComponentModel.DataAnnotations;

namespace DAL_SELF_REG.Models
{
    #region Self Registration Dependents

    public class DtoGetMyDependentsOutModel
    {
        [IDORStrLength]
        public string? SelfRegDepID { get; set; }

        [IDORStrLength]
        public string? RelationTypeID { get; set; }

        [StringLength(60)]
        public string? RelationDesc { get; set; }

        [StringLength(100)]
        public string? DepSSN { get; set; }

        [StringLength(100)]
        public string? FirstName { get; set; }

        [StringLength(100)]
        public string? LastName { get; set; }

        [StringLength(100)]
        public string? MiddleInitial { get; set; }

        [StringLength(4)]
        public string? Suffix { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? BirthDate { get; set; }

        [StringLength(1)]
        public string? Gender { get; set; }
    }

    public class DtoManageMyDependentsInModel : DtoBaseInModel
    {
        [OrchrStringLength(10)]
        [AntiXssText]
        public string? Mode { get; set; }

        [IDORStrLength]
        public string? SelfRegDepID { get; set; }

        [OrchrStringLength(100)]
        [AntiXssText("PIIDec", "12")]
        public string? DepSSN { get; set; }
        [OrchrStringLength(100)]
        [AntiXssText("PIIDec", "40")]
        public string? FirstName { get; set; }
        [OrchrStringLength(100)]
        [AntiXssText("PIIDec", "40")]
        public string? LastName { get; set; }
        [OrchrStringLength(100)]
        [AntiXssText("PIIDec", "10")]
        public string? MiddleInitial { get; set; }

        [OrchrStringLength(4)]
        public string? Suffix { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? BirthDate { get; set; }

        [OrchrStringLength(1)]
        public string? Gender { get; set; }

        [IDORStrLength]
        public string? RelationTypeID { get; set; }
    }

    #endregion
}
