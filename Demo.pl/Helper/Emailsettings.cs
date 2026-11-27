
using Demo.DAL.Models;
using System.Net;
using System.Net.Mail;

namespace Demo.pl.Helper
{
	public class Emailsettings
	{
		public static void SendEmail(Email email)
		{
			//Email Server Gmail

			var Client = new SmtpClient(host: "smtp.gmail.com", 587);
			Client.EnableSsl = true;
			Client.Credentials = new NetworkCredential(userName: "am46191771@gmail.com", password: "ezbt itqy epvd ztlr");
			Client.Send("am46191771@gmail.com", email.Recipients, email.Subject, email.body);
		}
	}
}
