/*--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			        When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Vignesh AB , Theo T                         10-APR-2023              		    Initial
                    
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_SELF_REG.Helper;
using System.ComponentModel.DataAnnotations;

namespace DAL_SELF_REG.Models
{

    public class DtoManageMyDemographicsInModel : DtoBaseInModel
    {
        [SSN("PIIDec","12")]
        public string? SSN { get; set; }
        [OrchrStringLength(100)]
        [AntiXssText("PIIDec","40")]
        public string? FirstName { get; set; }
        [OrchrStringLength(100)]
        [AntiXssText("PIIDec", "40")]
        public string? LastName { get; set; }
        [OrchrStringLength(100)]
        [AntiXssText("PIIDec", "10")]
        public string? MiddleInitial { get; set; }
        [OrchrStringLength(100)]
        [AntiXssText]
        public string? Suffix { get; set; }
        public DateTime? BirthDate { get; set; }
        [OrchrStringLength(1)]
        [Gender]
        public string? Gender { get; set; }
        [OrchrStringLength(100)]
        [AntiXssText("PIIDec", "12")]
        public string? MaritalStatus { get; set; }
        [OrchrStringLength(100)]
        [AntiXssText("PIIDec", "60")]
        public string? Address1 { get; set; }
        [OrchrStringLength(100)]
        [AntiXssText("PIIDec", "60")]
        public string? Address2 { get; set; }
        [OrchrStringLength(30)]
        [AntiXssText]
        public string? City { get; set; }
        [OrchrStringLength(2)]
        [AntiXssText]
        public string? State { get; set; }
        [OrchrStringLength(10)]
        [ZIP]
        public string? Zip { get; set; }
        [OrchrStringLength(100)]
        [Email("PIIDec", "60")]
        public string? Email { get; set; }
        [OrchrStringLength(100)]
        [PhoneNum("PIIDec", "20")]
        public string? HomePhone { get; set; }
        [OrchrStringLength(100)]
        [PhoneNum("PIIDec", "20")]
        public string? CellPhone { get; set; }
        [OrchrStringLength(100)]
        [PhoneNum("PIIDec", "20")]
        public string? WorkPhone { get; set; }
    }
    
    public class DtoGetMyDemographicsOutModel
    {
        [StringLength(100)]
        public string? SSN { get; set; }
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
        [StringLength(100)]
        public string? MaritalStatus { get; set; }
        [StringLength(100)]
        public string? Address1 { get; set; }
        [StringLength(100)]
        public string? Address2 { get; set; }
        [StringLength(30)]
        public string? City { get; set; }
        [StringLength(2)]
        public string? State { get; set; }
        [StringLength(10)]
        public string? Zip { get; set; }
        [StringLength(100)]
        public string? Email { get; set; }
        [StringLength(100)]
        public string? HomePhone { get; set; }
        [StringLength(100)]
        public string? CellPhone { get; set; }
        [StringLength(100)]
        public string? WorkPhone { get; set; }
        [DataType(DataType.DateTime)]
        public DateTime HireDate { get; set; }
    }
}
