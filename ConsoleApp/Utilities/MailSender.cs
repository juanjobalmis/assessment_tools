namespace AssessmentTools.Utilities
{
    using System;
    using System.Threading;
    using MailKit.Net.Smtp;
    using MailKit.Security;
    using Microsoft.Identity.Client;
    using MimeKit;
    
    namespace EnviarCorreoElectronico
    {
        public class MailSender : IDisposable
        {
            private SmtpServerCredentials Configuration { get; set; }
            private SmtpClient client;

            static AuthenticationResult GetPublicClientOAuth2CredentialsAsync(
                string emailAddress,
                CancellationToken cancellationToken = default)
            {
                var options = new PublicClientApplicationOptions
                {
                    ClientId = "Application (client) ID",
                    TenantId = "Directory (tenant) ID",
                    RedirectUri = "https://login.microsoftonline.com/common/oauth2/nativeclient"
                };

                var publicClientApplication = PublicClientApplicationBuilder
                    .CreateWithApplicationOptions(options)
                    .Build();

                string[] scopes = [
                    "email",
                    "offline_access",
                    "https://outlook.office.com/SMTP.Send"
                ];

                try
                {
                    return publicClientApplication.AcquireTokenSilent(scopes, emailAddress).ExecuteAsync(cancellationToken).Result;
                }
                catch (MsalUiRequiredException)
                {
                    return publicClientApplication.AcquireTokenInteractive(scopes).WithLoginHint(emailAddress).ExecuteAsync(cancellationToken).Result;
                }
            }

            public MailSender(SmtpServerCredentials Configuration)
            {
                this.Configuration = Configuration;
                client = new SmtpClient();
                client.Connect(Configuration.Host, Configuration.Port);
                if (Configuration.Host.Contains("office365"))
                {
                    var oauth2 = GetPublicClientOAuth2CredentialsAsync(Configuration.Mail);
                    var saslMechanism = new SaslMechanismOAuth2(Configuration.Mail, oauth2.AccessToken);
                    client.Authenticate(saslMechanism);
                }
                else
                    client.Authenticate(Configuration.Mail, Configuration.PassWord);
            }
            public void Send(
                string name,
                string address,
                string subject,
                string message,
                bool isHtml = true)
            {
                MimeMessage mimeMessage = new MimeMessage();
                mimeMessage.From.Add(new MailboxAddress("Juanjo Guarinos IES Balmis", Configuration.Mail));
                mimeMessage.To.Add(new MailboxAddress(name, address));
                mimeMessage.Subject = subject;
                BodyBuilder bodyBuilder = new();
                if (isHtml)
                {
                    bodyBuilder.HtmlBody = message;
                }
                else
                {
                    bodyBuilder.TextBody = message;
                }
                mimeMessage.Body = bodyBuilder.ToMessageBody();
                client.Send(mimeMessage);
            }

            public void Dispose()
            {
                client.Disconnect(true);
                client.Dispose();
            }
        }
    }
}
