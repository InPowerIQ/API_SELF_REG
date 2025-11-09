/*--------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                 When                            What
----------------------------------------------------------------------------------------------------------------------------------------------------------
Padmanaban R                        24-MAR-2023                     Initial.
--------------------------------------------------------------------------------------------------------------------------------------------------------*/

using DAL_SELF_REG.AES_Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;

namespace DAL_SELF_REG.Extension
{
    public static class StringExtensions
    {
        public static string ToTextEncoded(this string txt)
        {
            if (!string.IsNullOrEmpty(txt))
            {
                try
                {
                    string result = cleanHTML(ref txt);
                    if (result != "SUCCESS")
                        throw new Exception("ToTextEncoded" + result);

                    // ToTextEncoded-Close Tag Method
                    if (Regex.Matches(txt, @"<\/", RegexOptions.IgnoreCase) != null)
                    {
                        foreach (var a in Regex.Matches(txt, @"<\/", RegexOptions.IgnoreCase))
                            throw new Exception("ToTextEncoded-Close Tag");
                    }

                    if (Regex.Matches(txt, @"<[^<\.\/]", RegexOptions.IgnoreCase) != null)
                    {
                        foreach (var a in Regex.Matches(txt, @"<[^<\.\/]", RegexOptions.IgnoreCase))
                            txt = txt.Replace(a.ToString(), a.ToString().Replace("<", "< "));
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Invalid Input", ex);
                }
            }
            return txt;
        }

        private static string cleanHTML(ref string txt)
        {
            try
            {
                while (txt.Contains("%25") | txt.Contains("%3"))
                    txt = HttpUtility.UrlDecode(txt);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
            }

            // Match-Script - Method
            if (Regex.Matches(txt, @"<script\b[^>]*>[\s\S]*?<\/script\b[^>]*>", RegexOptions.Multiline | RegexOptions.IgnoreCase).Count > 0)
                return "-Match-Script";

            // Match-Atrribute - Method
            if (Regex.Matches(txt, @"(<[\s\S]*?) on.*?\=[\s\S]*(['""]*)[\s\S]*?\2([\s\S]*?>)", RegexOptions.Multiline | RegexOptions.IgnoreCase).Count > 0)
                return "-Match-Atrribute";

            // Prompt - Method
            if (Regex.Matches(txt, @"(prompt|eval|alert)\(", RegexOptions.IgnoreCase) != null)
            {
                foreach (var a in Regex.Matches(txt, @"(prompt|eval|alert)\(", RegexOptions.IgnoreCase))
                    return "-Prompt";
            }

            // SRC - Method
            if (Regex.Matches(txt, @"(SRC.*\=|\=.*prompt)", RegexOptions.IgnoreCase) != null)
            {
                foreach (var a in Regex.Matches(txt, @"(SRC.*\=|\=.*prompt)", RegexOptions.IgnoreCase))
                    return "-SRC";
            }

            // XBC - Method
            if (Regex.Matches(txt, @"(\[\\xbc\]|\[\\xc0\]|\\x3C|\\x3E)", RegexOptions.IgnoreCase) != null)
            {
                foreach (var a in Regex.Matches(txt, @"(\[\\xbc\]|\[\\xc0\]|\\x3C|\\x3E)", RegexOptions.IgnoreCase))
                    return "-XBC";
            }

            // Document - Method
            if (Regex.Matches(txt, @"(document\.[^\s])", RegexOptions.IgnoreCase) != null)
            {
                foreach (var a in Regex.Matches(txt, @"(document\.[^\s])", RegexOptions.IgnoreCase))
                    txt = txt.Replace(a.ToString(), a.ToString().Replace("document.", "document. "));
            }

            // Excel Method
            if (Regex.Matches(txt, @"s?[=|+|@|-]\s?(hyperlink)\s?\(+s?", RegexOptions.Multiline | RegexOptions.IgnoreCase).Cast<Match>().Select(v => v.Value).ToArray() != null)
            {
                foreach (var a in Regex.Matches(txt, @"s?[=|+|@|-]\s?(hyperlink)\s?\(+s?", RegexOptions.Multiline | RegexOptions.IgnoreCase).Cast<Match>().Select(v => v.Value).ToArray())
                    return "-Excel";
            }
            return "SUCCESS";
        }

        public static string ToHTMLEncoded(this string txt)
        {
            if (!string.IsNullOrEmpty(txt))
            {
                try
                {
                    string result = cleanHTML(ref txt);
                    if (result != "SUCCESS")
                        throw new Exception("ToHTMLEncoded" + result);

                    foreach (Match match in Regex.Matches(txt, @"</?(?(?=h1|h2|h3|h4|h5|h6|title|ul|ol|li|em|strong|span|font|br|p|div|span|section|style|a)notag|[a-zA-Z0-9]+)(?:\s[a-zA-Z0-9\-]+=?(?:(["",']?).*?\1?)?)*\s*/?>", RegexOptions.Multiline | RegexOptions.IgnoreCase))
                    {
                        txt = txt.Replace(match.Value, match.Value.Replace("<", "< "));
                    }

                    txt = Regex.Replace(txt, @"(<[\s\S]*?) on.*?\=(['""])[\s\S]*?\2([\s\S]*?>)", match => string.Concat(match.Groups[1].Value, match.Groups[3].Value), RegexOptions.Compiled | RegexOptions.IgnoreCase);
                    var allowed = "accept|action|align|alt|autocapitalize|autocomplete|autopictureinpicture|autoplay|background|bgcolor|border|capture|cellpadding|cellspacing|";
                    allowed += "checked|cite|Class|clear|color|cols|colspan|controls|controlslist|coords|crossorigin|datetime|decoding|Default|dir|disabled|disablepictureinpicture|";
                    allowed += "disableremoteplayback|download|draggable|enctype|enterkeyhint|face|For|headers|height|hidden|high|href|hreflang|id|inputmode|integrity|ismap|";
                    allowed += "kind|label|lang|list|loading|Loop|low|max|maxlength|media|method|min|minlength|multiple|muted|name|nonce|noshade|novalidate|nowrap|open|optimum|";
                    allowed += "pattern|placeholder|playsinline|poster|preload|pubdate|radiogroup|ReadOnly|rel|required|rev|reversed|role|rows|rowspan|spellcheck|scope|selected|";
                    allowed += "shape|size|sizes|span|srclang|start|src|srcset|Step|style|summary|tabindex|title|translate|type|usemap|valign|value|width|xmlns|slot|target|";

                    var allList = Regex.Matches(txt, @"\s[a-zA-Z0-9]+\s*=\s*""|\s[a-zA-Z0-9]+\s*=\s*'", RegexOptions.Multiline | RegexOptions.IgnoreCase).Cast<Match>().Select(v => v.Value).ToArray();
                    var allowedList = Regex.Matches(txt, @"\s+(" + allowed + @")\s*=+\s*""|\s+(" + allowed + @")\s*=+\s*'", RegexOptions.Multiline | RegexOptions.IgnoreCase).Cast<Match>().Select(v => v.Value).ToArray();
                    char[] array1 = new[] { '=' };

                    allList = allList.Distinct().Where(x => !allowedList.Distinct().Contains(x)).ToArray();

                    // ToHTMLEncoded-NotAllowed Method
                    foreach (var a in allList)
                        throw new Exception("ToHTMLEncoded-NotAllowed");
                }
                catch (Exception ex)
                {
                    throw new Exception("Invalid Input", ex);
                }
            }
            return txt;
        }        
    }
}
