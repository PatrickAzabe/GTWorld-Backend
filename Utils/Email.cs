using System.Net;
using System.Net.Mail;
using System.Net.Mime;

namespace GTWorldAPI.Utils; 

public class Email {
    public Email() {
    }
    public string SendEmail(string sender, string recipient, string EmSuj, string EmMsg) {
        var sent = "Succeed";
        var sendmail = new SmtpClient();
        try {
            sendmail.Host = "";
            sendmail.Send(sender, recipient, EmSuj, EmMsg);
            return sent;
        }
        catch (SmtpFailedRecipientException ex) {
            return ex.Message;
        }
        catch (Exception ex) {
            return ex.Message;
        }
    }

    public string SendEmailWithAttachment(string recepient, string ccopyy, string EmSuj, string EmMsg, string filePath) {
        var sent = "Succeed";
        string[] emailarray;
        char[] charsep = { ';' };
        var sendmail = new SmtpClient();
        MailMessage email1;
        AlternateView altv;
        string mFrom;
        string mTo;
        string mCC;
        try {
            mFrom = "";
            mTo = recepient;
            mCC = ccopyy;

            email1 = new MailMessage();
            var from = new MailAddress(mFrom);
            MailAddress to;
            emailarray = mTo.Split(charsep, StringSplitOptions.RemoveEmptyEntries);
            email1.To.Add(emailarray[0]);
            var email = mTo.ToString().Replace(";", ",").Split(',');

            if (email.Length > 1) {
                
            }
            else {
                //email1.To = mTo.ToString().Replace(",", ";").Replace(";", "");
            }
            //Added by Hammed Balogun

            MailAddress ccopy;
            if (mCC != "") {
                
            }
            
            email1.Subject = EmSuj;
            altv = AlternateView.CreateAlternateViewFromString(EmMsg, null, MediaTypeNames.Text.Html);
            //email1.AlternateViews.Clear();
            //email1.AlternateViews.Add(altv);

            var seen_file = 0;
            Attachment attachFile = null;
            try {
                //email1.AttachFile = filePath;
                seen_file = 1;
            }
            catch (Exception exatt) {
                attachFile = null;
            }

            var userName = "";//ConfigurationManager.AppSettings["EmailUserName"];
            var password = "";//ConfigurationManager.AppSettings["EmailPassword"];

            var credentials = new NetworkCredential(userName, password);
            sendmail.Credentials = credentials;
            //emailServer = ConfigurationManager.AppSettings["EmailServer"].ToString();// drSMTP["ipaddress"].ToString();
            //mPort = ConfigurationManager.AppSettings["EmailPort"].ToString();
            //sendmail.Host = emailServer;
            //sendmail.Port = Convert.ToInt16(mPort);

            var SentStr = "";
            if (seen_file > 0) {
               //SentStr =  email1.SendMail2().ToString();
               // sendmail.Send(email1);
            }
            sent = SentStr.Trim().Equals("0") ? "Succeed" : "Failed";
            return sent;
        }
        catch (SmtpFailedRecipientException ex) {
            return ex.Message;
        }
        catch (Exception ex) {
            return ex.Message;
        }
    }
}