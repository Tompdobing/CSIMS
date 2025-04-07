using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Krypton.Toolkit.Suite.Extended.Dialogs; // Add this using directive

namespace CSIMS.BusinessLogic.Validator
{
    public class EntryValidator
    {

        public static bool IsValidUKPostcode(string postcode)
        {
            string ukPostcodeRegex = @"^([Gg][Ii][Rr] ?0[Aa]{2})|((([A-Za-z][0-9]{1,2})|(([A-Za-z][A-Ha-hJ-Yj-y][0-9]{1,2})|(([A-Za-z][0-9][A-Za-z])|([A-Za-z][A-Ha-hJ-Yj-y][0-9]?[A-Za-z])))) ?[0-9][A-Za-z]{2})$";
            return Regex.IsMatch(postcode, ukPostcodeRegex, RegexOptions.None, TimeSpan.FromMilliseconds(100));
        }

        public static void HandleExceptionWithDialog(Exception ex, string title, bool showDetails, bool showCopyButton)
        {
            var exceptionDialog = new KryptonExceptionCaptureDialog(ex, title, showDetails, showCopyButton);
            exceptionDialog.ShowDialog();
        }
    }
}