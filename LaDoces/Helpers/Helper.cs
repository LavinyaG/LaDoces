using System.Net.Mail;

namespace LaDoces.Helpers;

    public class Helper
    {
        
        public static bool IsValidEmail(string email)
    {
        try
        {
            MailAddress mail = new(email);
            return true;
        }
        
        catch (FormatException)
        {
            
           return false;
        }
    }
    }
