using Elsa.Attributes;
using Elsa.Expressions;
using Elsa.Workflows;
using Elsa.Workflows.Models;
using System;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace ElsaServer.Activities
{
    [Activity(
        Category = "Custom",
        DisplayName = "Send Simple Email",
        Description = "Sends a simple email with a custom message to a target address."
    )]
    public class SendSimpleEmailActivity : CodeActivity<int>
    {
        public Input<string> To { get; set; } = default!;
        public Input<string> Message { get; set; } = default!;
        public Input<string> Subject { get; set; } = default!;

        protected override async ValueTask ExecuteAsync(ActivityExecutionContext context)
        {
            var smtpHost = "smtp.gmail.com";
            var smtpPort = 587;
            var smtpUser = "mohammajarwan23@gmail.com"; 
            var smtpPass = "gwhtlxiumqbbnlam";

            try
            {
                using var client = new SmtpClient(smtpHost, smtpPort)
                {
                    Credentials = new NetworkCredential(smtpUser, smtpPass),
                    EnableSsl = true
                };

                var mail = new MailMessage
                {
                    From = new MailAddress(smtpUser),
                    Subject = context.Get(Subject),
                    Body = context.Get(Message),
                    IsBodyHtml = false
                };

                mail.To.Add(context.Get(To)!);

                await client.SendMailAsync(mail);
                Console.WriteLine($"Email sent successfully to {context.Get(To)}");
            }
            catch (SmtpException ex)
            {
                Console.WriteLine($"SMTP Error: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected Error: {ex.Message}");
                throw;
            }
        }
    }
}
