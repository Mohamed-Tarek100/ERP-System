using ERP.Application.Common.Interfaces;
using ERP.Application.Common.Models;
using ERP.Infrastructure.Options;
using Hangfire;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Options;
using MimeKit;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Infrastructure.Services
{
    public class EmailSenderService(IOptions<EmailOptions> emailSettings) : IEmailNotification ,IEmailSender
    {
        
        private readonly EmailOptions _emailSettings = emailSettings.Value;

        [Queue("emails")]
        public   Task EmailNotificationAsync(string email, string subject, string htmlMessage)
        {
            var result =  SendEmailAsync(email, subject, htmlMessage);

            return result;
        }

        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
            =>await  SendCore(email, subject, htmlMessage, attachments: null!, CancellationToken.None);
        

        public Task SendEmailWithAttachmentsAsync(string email, string subject, string htmlMessage, IReadOnlyList<EmailAttachment> attachments, CancellationToken cancellationToken = default)
        =>SendCore(email,subject, htmlMessage, attachments, cancellationToken);

        private async Task SendCore(string email, string subject, string htmlMessage, IReadOnlyList<EmailAttachment> attachments, CancellationToken cancellationToken = default)
        {
            var message = new MimeMessage
            {
                Sender = MailboxAddress.Parse(_emailSettings.Mail),
                Subject = subject
            };

            message.To.Add(MailboxAddress.Parse(email));

            var builder = new BodyBuilder
            {
                HtmlBody = htmlMessage
            };

            if(attachments is { Count:>0})
            {
                foreach(var attachment in attachments)
                {
                    builder.Attachments.Add(attachment.FileName, attachment.Content, ContentType.Parse(attachment.ContentType));
                }
            }

            message.Body = builder.ToMessageBody();

            using var smtp = new SmtpClient();

            await smtp.ConnectAsync(_emailSettings.Host, _emailSettings.Port, SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync(_emailSettings.Mail, _emailSettings.Password);
            await smtp.SendAsync(message);
            await smtp.DisconnectAsync(true);
        }

    }
}
