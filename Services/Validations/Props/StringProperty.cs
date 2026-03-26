using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace HotelBooking.API.Services.Validations.Props
{
    public class StringProperty : Property
    {

        protected string Value;
        protected string VarName;

        public StringProperty(string val, string name, bool required) : base(name, required)
        {
            Value = val;
            VarName = name;
            IsNull = string.IsNullOrWhiteSpace(Value);
            Prepare(name);
        }

        public StringProperty IsEmail()
        {
            if (!Validate) return this;
            if (!IsValidEmail(Value))
                Errors.Add($"{VarName} must be a valid email");
            return this;
        }

        public StringProperty MatchRegex(string str, string msg = "Must match with pattern")
        {
            if (!Validate) return this;
            Regex rgx = new Regex(str);
            if (Value == null || !rgx.IsMatch(Value))
                Errors.Add(msg);
            return this;
        }

        public StringProperty IsAlphaNumeric(string msg = "Must contain letter and number")
        {
            return this.MatchRegex(@"^(?=.*[A-Za-z])(?=.*\d)[A-Za-z\d]{0,}$", msg);
        }

        public StringProperty IsAlphaNumericSymbol(string msg = "Must contain upper case, lower case, number and special character")
        {
            return this.MatchRegex(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^A-Za-z\d]).{8,}$", msg);
        }

        public StringProperty Length(int min, int max)
        {
            return this.Min(min).Max(max);
        }

        public StringProperty Min(int min)
        {
            if (!Validate) return this;
            if (Value == null || Value.Length < min)
                Errors.Add($"{VarName} must be at least {min} characters");
            return this;
        }

        public StringProperty Max(int max)
        {
            if (!Validate) return this;
            if (Value != null && Value.Length > max)
                Errors.Add($"{VarName} must not exceed {max} characters");
            return this;
        }

        public StringProperty In(string[] arr)
        {
            if (!Validate) return this;
            if (Array.IndexOf(arr, Value) == -1)
                Errors.Add($"Invalid {VarName} value");
            return this;
        }

        public StringProperty Match(string str, string msg = "Must be matching")
        {
            if (!Validate) return this;
            if (Value != null && Value != str)
                Errors.Add(msg);
            return this;
        }

        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;
            try
            {
                // Normalize the domain
                email = Regex.Replace(email, @"(@)(.+)$", DomainMapper,
                  RegexOptions.None, TimeSpan.FromMilliseconds(200));
                // Examines the domain part of the email and normalizes it.
                string DomainMapper(Match match)
                {
                    // Use IdnMapping class to convert Unicode domain names.
                    var idn = new IdnMapping();
                    // Pull out and process domain name (throws ArgumentException on invalid)
                    var domainName = idn.GetAscii(match.Groups[2].Value);
                    return match.Groups[1].Value + domainName;
                }
            }
            catch (RegexMatchTimeoutException)
            {
                return false;
            }
            catch (ArgumentException)
            {
                return false;
            }
            try
            {
                return Regex.IsMatch(email,
                    @"^(?("")("".+?(?<!\\)""@)|(([0-9a-z]((\.(?!\.))|[-!#\$%&'\*\+/=\?\^`\{\}\|~\w])*)(?<=[0-9a-z])@))" +
                    @"(?(\[)(\[(\d{1,3}\.){3}\d{1,3}\])|(([0-9a-z][-0-9a-z]*[0-9a-z]*\.)+[a-z0-9][\-a-z0-9]{0,22}[a-z0-9]))$",
                    RegexOptions.IgnoreCase, TimeSpan.FromMilliseconds(250));
            }
            catch (RegexMatchTimeoutException)
            {
                return false;
            }
        }
    }
}
