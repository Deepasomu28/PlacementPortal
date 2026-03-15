using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Core.Models
{
    public static class Conversion
    {
        public static string ToString(object Value)
        {
            if (Value == null || Value == DBNull.Value)
                return "";
            else
                return Value.ToString();
        }
        public static int ToInteger(object Value)
        {
            if (Value == null || Value == DBNull.Value)
                return 0;
            else if (Value.ToString() == "")
                return 0;
            else
                return Convert.ToInt32(Value);
        }
        public static decimal ToDecimal(object Value)
        {
            if (Value == null || Value == DBNull.Value)
                return 0;
            else if (Value.ToString() == "")
                return 0;
            else
                return Convert.ToDecimal(Value);
        }
        public static bool ToBool(object Value)
        {
            if (Value == null || Value == DBNull.Value)
                return false;
            else
            {
                try
                {
                    return Convert.ToBoolean(Value);
                }
                catch
                {
                    return false;
                }
            }
        }

        public static Int64 ToBigInt(object Value)
        {
            if (Value == null || Value == DBNull.Value)
                return 0;
            else if (Value.ToString() == "")
                return 0;
            else
                return Convert.ToInt64(Value);
        }

        public static byte[] ReadData(Stream stream)
        {
            byte[] buffer = new byte[16 * 1024];

            using (MemoryStream ms = new MemoryStream())
            {
                int read;
                while ((read = stream.Read(buffer, 0, buffer.Length)) > 0)
                {
                    ms.Write(buffer, 0, read);
                }

                return ms.ToArray();
            }
        }

        public static bool IsDefaultDate(DateTime dtCurrent)
        {
            if (dtCurrent == null)
                return true;
            else if (dtCurrent == new DateTime(1900, 1, 1))
                return true;
            else if (dtCurrent == new DateTime(2000, 1, 1))
                return true;
            else if (dtCurrent == new DateTime(2001, 1, 1))
                return true;
            else if (dtCurrent == new DateTime(1, 1, 1))
                return true;
            else
                return false;
        }

        public static DateTime ToDateTime(object Value)
        {
            if (Value == null || Value == DBNull.Value)
                return DateTime.Now;
            else
            {
                try
                {
                    return Convert.ToDateTime(Value);
                }
                catch
                {
                    return new DateTime();
                }
            }
        }

        public static string GetInitial(string firstName, string lastName)
        {
            string displayName = "";

            if (firstName.Length > 0)
            {
                displayName = firstName.Substring(0, 1).ToUpper();
            }

            if (lastName.Length > 0)
            {
                displayName = displayName + lastName.Substring(0, 1).ToUpper();
            }

            if (displayName == null)
            {
                displayName = "";
            }

            return displayName;
        }

        public static bool IsHTMLEditorContentBlank(string htmlContent)
        {
            if (string.IsNullOrWhiteSpace(htmlContent))
                return true;

            string textContent = Regex.Replace(htmlContent, @"<[^>]*>", "").Trim();
            textContent = System.Net.WebUtility.HtmlDecode(textContent);
            return string.IsNullOrWhiteSpace(textContent);
        }
    }
}
