/*------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                 When                                What 
------------------------------------------------------------------------------------------------------------------------------------------------------
MuthuPandi K                        30-JUN-2023                         Initial.
Padmanaban R                        21-MAY-2023              		    To maintain PII keys against Token in Static List.
                    
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_SELF_REG.Helper
{
    public static class StaticValues
    {
        public static Dictionary<string, string> TokenList = new Dictionary<string, string>();
        public static IDictionary<string, string> browPubKey = new Dictionary<string, string>();
        public static IDictionary<string, string> apiPvtKey = new Dictionary<string, string>();
    }

    public static class BusinessConstants
    {
        public const string applicationName = "API_SELF_REG";
    }
}
