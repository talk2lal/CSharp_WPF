using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Net.Mail;

namespace ConsoleEmailApp
{
    class Program
    {
        static void Main(string[] args)
        {

            try
            {
                // Outlook SMTP Configuration
                SmtpClient smtpClient = new SmtpClient("smtp.gmail.com", 587)
                {
                    Credentials = new NetworkCredential("sample789450@gmail.com", "ueytmeqyudju"), // Use an App Password
                    EnableSsl = true
                };

                // Email Message
                MailMessage mailMessage = new MailMessage
                {
                    From = new MailAddress("sample789450@gmail.com"),
                    Subject = "Test Email via Outlook SMTP",
                    Body = "Hello, this is a test email sent using Outlook SMTP from a C# Console App!",
                    IsBodyHtml = false
                };

                mailMessage.To.Add("receiver123@gmail.com"); // Replace with the recipient's email

                // Send Email
                smtpClient.Send(mailMessage);
                Console.WriteLine("Email sent successfully via Outlook!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error sending email: " + ex.Message);
            }
        }
    }
}
