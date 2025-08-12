using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Helpers
{
    public class HtmlHelper
    {
        public static string HtmlEmailBody(string name, string otptext)
        {
            var emailBody = new StringBuilder();
            emailBody.Append("<div style='width:100%;background-color:grey'>");
            emailBody.Append( "<h1>Hi " + name + ", Thanks for registering</h1>");
            emailBody.Append( "<h2>Please enter OTP text and complete the registration</h2>");
            emailBody.Append( "<h2>OTP Text is :" + otptext + "</h2>");
            emailBody.Append( "</div>");
            return emailBody.ToString();
        }
    }
}
