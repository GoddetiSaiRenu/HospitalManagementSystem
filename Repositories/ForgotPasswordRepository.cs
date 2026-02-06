using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Threading.Tasks;
using HospitalManagement.Data;
using HospitalManagement.Interfaces;

namespace HospitalManagement.Repositories
{
    public class ForgotPasswordRepository: IForgot
    {

        private readonly ApplicationDbContext _context;


    public ForgotPasswordRepository(ApplicationDbContext context)
    {
        _context = context;
    }
         public async Task SendEmailAsync(string to, string subject, string body)
        {
            using (var client = new SmtpClient())
                {
                    var credentials = new System.Net.NetworkCredential
                    {
                        UserName = "sairenugoddeti@gmail.com", // Your email address
                        Password = "uhwk ribp niwt lwtc" // Your email password
                    };
   
                    client.Credentials = credentials;
                    client.Host = "smtp.gmail.com"; // Your SMTP server
                    client.Port = 587; // Port for SMTP (587 is a common choice)
                    client.EnableSsl = true; // Enable SSL if required
   
                    var message = new MailMessage
                    {
                        From = new MailAddress("sairenugoddeti@gmail.com") // Your email address
                    };
   
                    message.To.Add(to);
                    message.Subject = subject;
                    message.Body = body;
                    message.IsBodyHtml = true;
   
                    await client.SendMailAsync(message);
                }
        }
        
    }

}