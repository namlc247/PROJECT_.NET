using System;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Text.Json;
using System.Threading.Tasks;

namespace BussinessLogicLayer_BLL.Services
{
    public class EmailService
    {
        // Tên file cấu hình SMTP (đặt ở thư mục root project, cạnh Program.cs)
        private const string SettingsFileName = "emailsettings.json";

        private static readonly Lazy<EmailSettings> _settingsLazy =
            new Lazy<EmailSettings>(LoadSettings, isThreadSafe: true);

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            if (string.IsNullOrWhiteSpace(toEmail))
                throw new ArgumentException("toEmail is required.", nameof(toEmail));

            var s = _settingsLazy.Value;

            // App Password của Google hay có dấu cách khi copy -> loại bỏ cho chắc
            var password = (s.SmtpPassword ?? string.Empty).Replace(" ", "").Trim();

            using var smtpClient = new SmtpClient(s.SmtpServer, s.Port)
            {
                EnableSsl = s.EnableSsl,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(s.SenderEmail, password),
                DeliveryMethod = SmtpDeliveryMethod.Network
            };

            using var mailMessage = new MailMessage
            {
                From = new MailAddress(s.SenderEmail),
                Subject = subject ?? "",
                Body = body ?? "",
                IsBodyHtml = true,
            };

            mailMessage.To.Add(toEmail);

            await smtpClient.SendMailAsync(mailMessage);
        }

        private static EmailSettings LoadSettings()
        {
            // Ưu tiên đọc ở thư mục chạy (thường là root khi chạy dotnet run)
            var path1 = Path.Combine(Directory.GetCurrentDirectory(), SettingsFileName);

            // Fallback: thư mục output bin/...
            var path2 = Path.Combine(AppContext.BaseDirectory, SettingsFileName);

            string settingsPath = File.Exists(path1) ? path1 :
                                  File.Exists(path2) ? path2 :
                                  throw new FileNotFoundException(
                                      $"Không tìm thấy file '{SettingsFileName}'. " +
                                      $"Hãy tạo file ở root project hoặc cấu hình Copy to Output Directory.",
                                      SettingsFileName);

            var json = File.ReadAllText(settingsPath);
            var settings = JsonSerializer.Deserialize<EmailSettings>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (settings == null)
                throw new InvalidOperationException($"File '{SettingsFileName}' không đọc được hoặc JSON sai định dạng.");

            // Validate tối thiểu
            if (string.IsNullOrWhiteSpace(settings.SmtpServer))
                throw new InvalidOperationException("EmailSettings.SmtpServer bị trống.");
            if (settings.Port <= 0)
                throw new InvalidOperationException("EmailSettings.Port không hợp lệ.");
            if (string.IsNullOrWhiteSpace(settings.SenderEmail))
                throw new InvalidOperationException("EmailSettings.SenderEmail bị trống.");
            if (string.IsNullOrWhiteSpace(settings.SmtpPassword))
                throw new InvalidOperationException("EmailSettings.SmtpPassword bị trống.");

            return settings;
        }

        private sealed class EmailSettings
        {
            public string SmtpServer { get; set; } = "smtp.gmail.com";
            public int Port { get; set; } = 587; // Gmail STARTTLS
            public string SenderEmail { get; set; } = "";
            public string SmtpPassword { get; set; } = ""; // App Password (16 ký tự, KHÔNG có dấu cách)
            public bool EnableSsl { get; set; } = true;
        }
    }
}
