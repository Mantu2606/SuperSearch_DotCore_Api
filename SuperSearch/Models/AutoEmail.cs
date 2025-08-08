using System.Net.Mail;
using SendGrid;
using SendGrid.Helpers.Mail;

namespace SuperSearch.Models
{
    public class AutoEmail
    {
        public async Task SendEmail(string sub, string email, string Message)
        {
            var apikey = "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";
            var client = new SendGridClient(apikey);

            var msg = new SendGridMessage();
            msg.SetFrom(new EmailAddress("bhoirchirag07@gmail.com"));
            msg.AddTo(new EmailAddress(email));
            msg.SetSubject(sub);
            // msg.AddContent(MimeType.Text, Message);
            msg.ReplyTo = new EmailAddress(email);
            msg.HtmlContent = Message;

            var response = await client.SendEmailAsync(msg);
            Console.WriteLine(response);
            Console.WriteLine(response.StatusCode);
        }
        public async Task SendEmailForReject(string sub, string email, string Message)
        {
            var apikey = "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";
            var client = new SendGridClient(apikey);

            var msg = new SendGridMessage();
            msg.SetFrom(new EmailAddress("bhoirchirag07@gmail.com"));
            msg.AddTo(new EmailAddress(email));
            msg.SetSubject(sub);
            msg.AddContent(MimeType.Text, Message);
            msg.ReplyTo = new EmailAddress(email);

            var response = await client.SendEmailAsync(msg);
            Console.WriteLine(response);
            Console.WriteLine(response.StatusCode);
        }
    }
}
