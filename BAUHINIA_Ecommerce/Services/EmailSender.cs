using Microsoft.Extensions.Configuration;
using System;
using System.Net;
using System.Net.Mail;

namespace BAUHINIA_Ecommerce.Services
{
    public class EmailSender
    {
        private readonly IConfiguration _configuration;

        public EmailSender(IConfiguration configuration)
        {
            _configuration = configuration;
        }


        public async Task SendOrderStatusEmail(string recipientEmail, string orderStatus, int orderID)
        {
            // Read email settings from appsettings.json
            string smtpServer = _configuration["EmailSettings:SmtpServer"];
            int smtpPort = int.Parse(_configuration["EmailSettings:SmtpPort"]);
            string smtpUsername = _configuration["EmailSettings:SmtpUsername"];
            string smtpPassword = _configuration["EmailSettings:SmtpPassword"];
            string senderEmail = _configuration["EmailSettings:SenderEmail"];

            // Create the email message
            MailMessage mailMessage = new MailMessage(senderEmail, recipientEmail);
            mailMessage.Subject = "Order Status Update";
          
            // Customize the email message based on the order status
            switch (orderStatus.ToLower())
            {
                case "approved":
                    mailMessage.Body = GetApprovedEmailBody(orderID);
                    break;
                case "processing":
                    mailMessage.Body = GetProcessingEmailBody(orderID);
                    break;
                case "shipped":
                    mailMessage.Body = GetShippedEmailBody(orderID);
                    break;
                case "rejected":
                    mailMessage.Body = GetRejectedEmailBody(orderID);
                    break;

                default:
                    mailMessage.Body = GetGenericEmailBody(orderStatus, orderID);
                    break;
            }
            // Create the SMTP client and send the email
            SmtpClient smtpClient = new SmtpClient(smtpServer, smtpPort);
            smtpClient.Credentials = new NetworkCredential(smtpUsername, smtpPassword);
            smtpClient.EnableSsl = true;
            Console.WriteLine("------------Email Status-----------------");
            try
            {
                smtpClient.Send(mailMessage);
                Console.WriteLine("Order status email sent successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending order status email: {ex.Message}");
            }
        }

        private string GetApprovedEmailBody(int orderId)
        {
            return $"Dear Customer,\n\nWe are pleased to inform you that your order [ Ref No . {orderId}] has been approved and is now ready to be processed. Thank you for choosing Aerospace.\n\nBest Regards,\nThe Aerospace Team";
        }

        private string GetProcessingEmailBody(int orderId)
        {
            return $"Dear Customer,\n\nYour order [ Ref No . {orderId}] is currently being processed. We appreciate your patience and will update you as soon as it is ready for shipment.\n\nBest Regards,\nThe Aerospace Team";
        }

        private string GetShippedEmailBody(int orderId)
        {
            return $"Dear Customer,\n\nGood news! Your order [ Ref No . {orderId}] has been shipped. You can expect delivery soon. Thank you for choosing Aerospace.\n\nBest Regards,\nThe Aerospace Team";
        }
        private string GetRejectedEmailBody(int orderId)
        {
            return $"Dear Customer,\n\nWe are Very Sorry to Inform You! Your order [ Ref No . {orderId}] has been Rejected. You can contact Aerospace Team to find out more. Thank you for choosing Aerospace.\n\nBest Regards,\nThe Aerospace Team";
        }
        private string GetGenericEmailBody(string orderStatus, int orderId)
        {
            return $"Dear Customer,\n\nYour order [ Ref No . {orderId}] status is: {orderStatus}. Thank you for choosing Aerospace.\n\nBest Regards,\nThe Aerospace Team";
        }

    }
}
