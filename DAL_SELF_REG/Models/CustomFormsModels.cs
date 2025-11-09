/*                          
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			        When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Theo T, Santhosh S, MuthuPandi K            10-APR-2023              		    Initial
                    
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/

using DAL_SELF_REG.Helper;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System.ComponentModel.DataAnnotations;

namespace DAL_SELF_REG.Models
{
    public class DtoGetPotentialAnswersOutModel
    {
        [Range(0, int.MaxValue)]
        public long cust_pot_ans_id { get; set; }
        [StringLength(255)]
        public string? PotAnsDesc { get; set; }
        [StringLength(int.MaxValue)]
        public string? cust_form_ques_id { get; set; }
        [StringLength(1)]
        public string? gather_detail_ans_req_flag { get; set; }
        [Range(0, int.MaxValue)]
        public long display_seq { get; set; }
        [Range(0, float.MaxValue)]
        public decimal Maxlength { get; set; }
    }

    public class DtoSaveAnswerInModel : DtoBaseInModel
    {
        public List<DtoSaveCustomForms>? P_CUST_FORM_DATA_XML { get; set; }
        [OrchrStringLength(80)]
        public string? P_SELF_REG_INV_DTL_ID { get; set; }
    }

    public class SectionOutModel
    {
        [StringLength(4000)]
        public string? MainControlID { get; set; }
        [StringLength(4000)]
        public string? DetailAnsControlID { get; set; }
        [Range(0, int.MaxValue)]
        public long? QuesSequenceNumber { get; set; }
        [StringLength(20)]        
        public string? AnswerType { get; set; }
        [StringLength(1)]
        public string? GatherDetailAnsFlag { get; set; }
        [StringLength(int.MaxValue)]
        public string? CustFormQuesID { get; set; }
        [StringLength(4000)]
        public string? QuestionText { get; set; }
        [StringLength(10)]
        public string? QuestionNumber { get; set; }

        [Range(0, int.MaxValue)]
        public long? Decimals { get; set; }
        [StringLength(1)]
        public string? PanelReqFlag { get; set; }

        [Range(0, int.MaxValue)]
        public long? CustFormSecID { get; set; }
        [StringLength(4000)]
        public string? SectionText { get; set; }
        [Range(0, float.MaxValue)]
        public decimal? QuesLength { get; set; }
        [Range(0, int.MaxValue)]
        public long? CustFormPanelID { get; set; }
        [StringLength(1)]
        public string? RequiredFlag { get; set; }
        [StringLength(1)]
        public string? GatherDetailAnsReqFlag { get; set; }
        [StringLength(1)]
        public string? LeaveLineBeforeFlag { get; set; }
        [StringLength(4000)]
        public string? SectionHintText { get; set; }
        [StringLength(4000)]
        public string? HelpText { get; set; }
        [StringLength(4000)]
        public string? HintText { get; set; }
        [StringLength(60)]
        public string? PanelDesc { get; set; }
        [Range(0, float.MaxValue)]
        public decimal? SectionCount { get; set; }
        [StringLength(int.MaxValue)]
        public string? CusAnsID { get; set; }
        [StringLength(int.MaxValue)]
        public string? CusAnsText { get; set; }
        [StringLength(4000)]
        public string? CusDetailAnsText { get; set; }
        [StringLength(4000)]
        public string? AnsSelections { get; set; }
    }

    public class GetCustomFormsOutModel
    {
        public List<SectionOutModel> dtoSectionOutModel { get; set; }
        public List<DtoGetPotentialAnswersOutModel> dtoGetPotentialAnswersOutModel { get; set; }

        public GetInviteDetailModel getInviteDetailModel { get; set; }
    }
    public class GetInviteDetailModel
    {
        public long? StepperNumber { get; set; }
        [OrchrStringLength(80)]
        public string? CustomFormID { get; set; }
        [OrchrStringLength(60)]
        public string? InviteDesc { get; set; }
        [OrchrStringLength(20)]
        public string? FormType { get; set; }
    }

    public class GetCustomFormInModel : DtoBaseInModel
    {
        [OrchrStringLength(80)]
        public string? detail_ID_CustForm { get; set; }
    }

    [OracleCustomTypeMapping("selfregowner.SELF_REG_CUST_FORM_TAB_TYPE")]
    public class DtoSaveCustomFormsList : IOracleCustomType, INullable, IOracleCustomTypeFactory, IOracleArrayTypeFactory
    {
        [OracleArrayMapping()]
        public DtoSaveCustomForms[] objTrmtQr;
        private bool ObjectIsNull;
        public void FromCustomObject(OracleConnection con, object udt)
        {
            OracleUdt.SetValue(con, udt, 0, objTrmtQr);
        }
        public void ToCustomObject(OracleConnection con, object udt)
        {
            objTrmtQr = (DtoSaveCustomForms[])OracleUdt.GetValue(con, udt, 0);
        }
        IOracleCustomType IOracleCustomTypeFactory.CreateObject()
        {
            return new DtoSaveCustomForms();
        }
        Array IOracleArrayTypeFactory.CreateArray(int numElems)
        {
            return new DtoSaveCustomForms[numElems];
        }
        Array IOracleArrayTypeFactory.CreateStatusArray(int numElems)
        {
            return null;
        }
        public bool IsNull
        {
            get { return ObjectIsNull; }
        }
        public static DtoSaveCustomFormsList Null
        {
            get
            {
                DtoSaveCustomFormsList obj = new DtoSaveCustomFormsList();
                obj.ObjectIsNull = true;
                return obj;
            }
        }
    }

    public class SaveCustomFormsInModel : DtoBaseInModel
    {
        public List<SaveCustomForms>? P_CUST_FORM_DATA_XML { get; set; }
        [OrchrStringLength(80)]
        public string? P_SELF_REG_INV_DTL_ID { get; set; }

    }

    public class SaveCustomForms
    {
        [OrchrStringLength(int.MaxValue)]
        public string? QuestionID { get; set; }
        [OrchrStringLength(int.MaxValue)]
        public string? AnswerText { get; set; }
        [OrchrStringLength(4000)]
        public string? DetailAnswerText { get; set; }
        [OrchrStringLength(4000)]
        public string? PotentialAnswerID { get; set; }
        [OrchrStringLength(int.MaxValue)]
        public string? AnswerID { get; set; }
    }


    [OracleCustomTypeMapping("selfregowner.SELF_REG_CUST_FORM_REC_TYPE")]
    public class DtoSaveCustomForms : IOracleCustomType, IOracleCustomTypeFactory, INullable
    {
        private bool _isNull;
        [OracleObjectMapping("CUST_FORM_QUES_ID")]
        public int? QuestionID { get; set; }
        [OracleObjectMapping("SELF_REG_CF_ANS_ID")]
        public long? AnswerID { get; set; }
        [OracleObjectMapping("ANSWER_TEXT")]
        public string? AnswerText { get; set; }
        [OracleObjectMapping("DETAILED_ANSWER_TEXT")]
        public string? DetailAnswerText { get; set; }
        [OracleObjectMapping("POTENTIAL_ANSWER_ID_LIST")]
        public string? PotentialAnswerID { get; set; }


        public void FromCustomObject(Oracle.ManagedDataAccess.Client.OracleConnection con, object udt)
        {

            OracleUdt.SetValue(con, udt, "CUST_FORM_QUES_ID", QuestionID);
            OracleUdt.SetValue(con, udt, "SELF_REG_CF_ANS_ID", AnswerID);
            OracleUdt.SetValue(con, udt, "ANSWER_TEXT", AnswerText);
            OracleUdt.SetValue(con, udt, "DETAILED_ANSWER_TEXT", DetailAnswerText);
            OracleUdt.SetValue(con, udt, "POTENTIAL_ANSWER_ID_LIST", PotentialAnswerID);
        }
        public void ToCustomObject(Oracle.ManagedDataAccess.Client.OracleConnection con, object udt)
        {
            QuestionID = (int)OracleUdt.GetValue(con, udt, "CUST_FORM_QUES_ID");
            AnswerID = (long)OracleUdt.GetValue(con, udt, "SELF_REG_CF_ANS_ID");
            AnswerText = (string)OracleUdt.GetValue(con, udt, "ANSWER_TEXT");
            DetailAnswerText = (string)OracleUdt.GetValue(con, udt, "DETAILED_ANSWER_TEXT");
            PotentialAnswerID = (string)OracleUdt.GetValue(con, udt, "POTENTIAL_ANSWER_ID_LIST");
        }
        public bool IsNull
        {
            get { return this._isNull; }
        }
        IOracleCustomType IOracleCustomTypeFactory.CreateObject()
        {
            return new DtoSaveCustomForms();
        }
    }

    public class SaveAutoCFInModel : DtoBaseInModel
    {
        [OrchrStringLength(80)]
        public string? DetailID { get; set; }
        [OrchrStringLength(int.MaxValue)]
        [AntiXssESign]
        public string? AnswerText { get; set; }
        [OrchrStringLength(4000)]
        [AntiXssText]
        public string? DetailAnswerText { get; set; }
        [OrchrStringLength(4000)]
        [AntiXssText]
        public string? PotAns { get; set; }
        [OrchrStringLength(80)]
        public string? QuesID { get; set; }
        [OrchrStringLength(80)]
        public string? AnsID { get; set; }
    }
}
