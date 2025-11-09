/*------------------------------------------------------------------------------------------------------------------------------------------------------
      Who                        When                             What 
------------------------------------------------------------------------------------------------------------------------------------------------------
  Suresh Kannan R             01-Dec-2023         Initial- PII DEC, text and HTML encode, XSS Payloadc check implemented.

  Suresh Kannan R             11-Dec-2023         Base Model Token changes.

  Suresh Kannan R             13-Dec-2023         String Length check after PIIDec/PwdDec changes.

  Suresh Kannan R             02-feb-2024         Added ToESignEncoded function.
------------------------------------------------------------------------------------------------------------------------------------------------------*/

using DAL_SELF_REG.AES_Services;
using DAL_SELF_REG.Models;
using DAL_SELF_REG.PII_Services;
using Microsoft.Extensions.Configuration;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using System.Web;

namespace DAL_SELF_REG.Helper
{
    public static class EncodeHelper
    {
        private static IConfiguration _configuration;

        public static void SetConfiguration(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public static string ToPIIDec(string value, string? strLength, ValidationContext validationContext)
        {
            var dtoBaseInModel = validationContext.ObjectInstance as DtoBaseInModel;
            var token = dtoBaseInModel.Token.ToString();
            try
            {
                var encryptKey = AESEncrypt.getPIIKeys(token);
                using (PIIDecryption pII = new PIIDecryption(encryptKey.apiPvtKey, token))  //for PII Send keys from Static list
                {
                    string plainVal = pII.ToPIIDec(value.Trim());

                    long? length = strLength == null ? null : Convert.ToInt64(strLength);
                    long lengthOfInput = plainVal.Length;
                    if (length != null && lengthOfInput > length)
                    {
                        return "INVALID_STR_LENGTH";
                    }
                    return plainVal;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("DEC_FAILED", ex);
            }

        }

        public static string ToTextEncoded(string txt)
        {
            if (!string.IsNullOrEmpty(txt))
            {
                try
                {
                    if (HasXssPayload(txt))
                        return "INVALID_INPUT";

                    if (Regex.Matches(txt, @"<[^<\.\/]", RegexOptions.IgnoreCase) != null)
                    {
                        foreach (var a in Regex.Matches(txt, @"<[^<\.\/]", RegexOptions.IgnoreCase))
                            txt = txt.Replace(a.ToString(), a.ToString().Replace("<", "< "));
                    }

                    // Document - Method
                    if (Regex.Matches(txt, @"(document\.[^\s])", RegexOptions.IgnoreCase) != null)
                    {
                        foreach (var a in Regex.Matches(txt, @"(document\.[^\s])", RegexOptions.IgnoreCase))
                            txt = txt.Replace(a.ToString(), a.ToString().Replace("document.", "document. "));
                    }

                    // Restrict Single Quotes and Double Quotes
                   /* if (txt.Contains("\"") || txt.Contains("'"))
                    {
                        txt = txt.Replace("\"", "");
                        txt = txt.Replace("'", "");
                    }*/
                }
                catch (Exception ex)
                {
                    throw new Exception("TEXT_ENCODED", ex);

                }
            }
            return txt;
        }

        public static string ToHTMLEncoded(string txt)
        {
            if (!string.IsNullOrEmpty(txt))
            {
                try
                {
                    if (HasXssPayload(txt))
                        return "INVALID_INPUT";

                    foreach (var a in Regex.Matches(txt, @"</?(?(?=h1|h2|h3|h4|h5|h6|title|ul|ol|li|em|strong|span|font|br|p|div|span|section|style|a)notag|[a-zA-Z0-9]+)(?:\s[a-zA-Z0-9\-]+=?(?:(["",']?).*?\1?)?)*\s*/?>", RegexOptions.Multiline | RegexOptions.IgnoreCase))
                        txt = txt.Replace(a.ToString(), a.ToString().Replace("<", "< "));

                    txt = Regex.Replace(txt, "(<[\\s\\S]*?) on.*?=(['\"])[\\s\\S]*?\\2([\\s\\S]*?>)", match => string.Concat(match.Groups[1].Value, match.Groups[3].Value), RegexOptions.Compiled | RegexOptions.IgnoreCase);
                    var allowed = "accept|action|align|alt|autocapitalize|autocomplete|autopictureinpicture|autoplay|background|bgcolor|border|capture|cellpadding|cellspacing|";
                    allowed += "checked|cite|Class|clear|color|cols|colspan|controls|controlslist|coords|crossorigin|datetime|decoding|Default|dir|disabled|disablepictureinpicture|";
                    allowed += "disableremoteplayback|download|draggable|enctype|enterkeyhint|face|For|headers|height|hidden|high|href|hreflang|id|inputmode|integrity|ismap|";
                    allowed += "kind|label|lang|list|loading|Loop|low|max|maxlength|media|method|min|minlength|multiple|muted|name|nonce|noshade|novalidate|nowrap|open|optimum|";
                    allowed += "pattern|placeholder|playsinline|poster|preload|pubdate|radiogroup|ReadOnly|rel|required|rev|reversed|role|rows|rowspan|spellcheck|scope|selected|";
                    allowed += "shape|size|sizes|span|srclang|start|src|srcset|Step|style|summary|tabindex|title|translate|type|usemap|valign|value|width|xmlns|slot|target|";


                    var allList = Regex.Matches(txt, @"\s[a-zA-Z0-9]+\s*=\s*""|\s[a-zA-Z0-9]+\s*=\s*'", RegexOptions.Multiline | RegexOptions.IgnoreCase).Cast<Match>().Select(v => v.Value).ToArray();
                    var allowedList = Regex.Matches(txt, @"\s+(" + allowed + @")\s*=+\s*""|\s+(" + allowed + @")\s*=+\s*'", RegexOptions.Multiline | RegexOptions.IgnoreCase).Cast<Match>().Select(v => v.Value).ToArray();
                    char[] array1 = { '=' };

                    allList = allList.Distinct().Where(x => !allowedList.Distinct().Contains(x)).ToArray();

                    foreach (var a in allList)
                        return "INVALID_INPUT";
                }
                catch (Exception ex)
                {
                    throw new Exception("HTML_ENCODED", ex);
                }
            }
            return txt;
        }

        public static bool HasXssPayload(string txt)
        {
            try
            {
                while (txt.Contains("%25") | txt.Contains("%3"))
                    txt = HttpUtility.UrlDecode(txt);
            }
            catch (Exception ex)
            {
                throw new Exception("URL_DECODE", ex);
            }

            // Match-Script - Method
            if (Regex.Matches(txt, @"<script\b[^>]*>[\s\S]*?<\/script\b[^>]*>", RegexOptions.Multiline | RegexOptions.IgnoreCase).Count > 0)
                return true;

            // Match-Atrribute - Method
            if (Regex.Matches(txt, @"(<[\s\S]*?) on.*?\=[\s\S]*(['""]*)[\s\S]*?\2([\s\S]*?>)", RegexOptions.Multiline | RegexOptions.IgnoreCase).Count > 0)
                return true;

            // Prompt - Method
            if (Regex.Matches(txt, @"(prompt|eval|alert)\(", RegexOptions.IgnoreCase) != null)
            {
                foreach (var a in Regex.Matches(txt, @"(prompt|eval|alert)\(", RegexOptions.IgnoreCase))
                    return true;
            }

            // SRC - Method
            if (Regex.Matches(txt, @"(SRC.*\=|\=.*prompt)", RegexOptions.IgnoreCase) != null)
            {
                foreach (var a in Regex.Matches(txt, @"(SRC.*\=|\=.*prompt)", RegexOptions.IgnoreCase))
                    return true;
            }

            // XBC - Method
            if (Regex.Matches(txt, @"(\[\\xbc\]|\[\\xc0\]|\\x3C|\\x3E)", RegexOptions.IgnoreCase) != null)
            {
                foreach (var a in Regex.Matches(txt, @"(\[\\xbc\]|\[\\xc0\]|\\x3C|\\x3E)", RegexOptions.IgnoreCase))
                    return true;
            }

            // Excel Method
            if (Regex.Matches(txt, @"s?[=|+|@|-]\s?(hyperlink)\s?\(+s?", RegexOptions.Multiline | RegexOptions.IgnoreCase).Cast<Match>().Select(v => v.Value).ToArray() != null)
            {
                foreach (var a in Regex.Matches(txt, @"s?[=|+|@|-]\s?(hyperlink)\s?\(+s?", RegexOptions.Multiline | RegexOptions.IgnoreCase).Cast<Match>().Select(v => v.Value).ToArray())
                    return true;
            }
            return false;
        }

        public static string ToESignEncoded(string txt)
        {
            if (!string.IsNullOrEmpty(txt))
            {
                try
                {
                    var ESign = "";
                    int countEquals = 0;
                    for (int i = txt.Length - 1; i >= 0; i--)
                    {
                        if (txt[i] == '=')
                        {
                            ESign = "Y";
                            txt = txt.Remove(txt.Length - 1);
                            countEquals++;
                        }
                        else
                        {
                            break;
                        }
                    }

                    if (HasXssPayload(txt))
                        return "INVALID_INPUT";

                    if (Regex.Matches(txt, @"<[^<\.\/]", RegexOptions.IgnoreCase) != null)
                    {
                        foreach (var a in Regex.Matches(txt, @"<[^<\.\/]", RegexOptions.IgnoreCase))
                            txt = txt.Replace(a.ToString(), a.ToString().Replace("<", "< "));
                    }

                    // Document - Method
                    if (Regex.Matches(txt, @"(document\.[^\s])", RegexOptions.IgnoreCase) != null)
                    {
                        foreach (var a in Regex.Matches(txt, @"(document\.[^\s])", RegexOptions.IgnoreCase))
                            txt = txt.Replace(a.ToString(), a.ToString().Replace("document.", "document. "));
                    }

                    // Restrict Single Quotes and Double Quotes
                    if (txt.Contains("\"") || txt.Contains("'"))
                    {
                        txt = txt.Replace("\"", "");
                        txt = txt.Replace("'", "");
                    }

                    if (ESign == "Y")
                    {
                        for (int i = countEquals - 1; i >= 0; i--)
                        {
                            txt = txt + "=";
                        }
                        ESign = "";
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("SIGN_ENCODED", ex);

                }
            }
            return txt;
        }
    }
}
