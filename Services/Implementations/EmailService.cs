using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using Services.Interfaces;
using Services.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Implementations
{
    public  class EmailService : IEmailService
    {
        private readonly EmailSettings settings;
        public EmailService(IOptions<EmailSettings> options)
        {
            settings = options.Value;
        }
        public async Task SendEmailAsync(MailRequest mailRequest)
        {
            var email = new MimeMessage();
            // this is the sender email that gonna send the email
            email.Sender = MailboxAddress.Parse(settings.Email);

            //this is the email that gonna recieve the email
            email.To.Add(MailboxAddress.Parse(mailRequest.Email));

            // subject
            email.Subject =  mailRequest.Subject;

            var messagebuilder = new BodyBuilder();
            messagebuilder.HtmlBody = mailRequest.Body;
            
            email.Body = messagebuilder.ToMessageBody();

            using (var smtpService = new SmtpClient())
            {
                smtpService.Connect(settings.Host, settings.Port, SecureSocketOptions.StartTls);
                smtpService.Authenticate(settings.Email, settings.Password);
                await smtpService.SendAsync(email);
                await smtpService.DisconnectAsync(true);
            }
        }
    }
}
