using System.Collections.Generic;
using System.Text;

namespace ASI.Basecode.Services.Helpers
{
    public static class EmailTemplateHelper
    {
        public static string GetStyledEmailTemplate(string title, string message, string actionUrl, string actionText)
        {
            var buttonHtml = $@"
                <a href=""{actionUrl}"" style=""display: inline-block; background: linear-gradient(135deg, #f9a826, #e8611a); color: #ffffff; text-decoration: none; padding: 14px 28px; border-radius: 8px; font-weight: 600; font-size: 16px; text-align: center;"">{actionText}</a>";

            return BuildTemplate(title, message, buttonHtml, footerNote: "If you did not request this, please ignore this email.");
        }

        public static string GetStyledEmailTemplate(string title, string message)
        {
            return BuildTemplate(title, message, additionalContent: null, footerNote: null);
        }

        public static string GetStyledEmailTemplate(string title, string message, Dictionary<string, string> detailRows, string callToAction = null)
        {
            var detailTableHtml = BuildDetailTable(detailRows);

            var callToActionHtml = string.IsNullOrEmpty(callToAction) 
                ? "" 
                : $@"
                <div style=""margin: 24px 0 0 0; padding: 16px 20px; background-color: rgba(249,168,38,0.1); border-left: 3px solid #f9a826; border-radius: 0 8px 8px 0;"">
                    <p style=""margin: 0; color: #f9a826; font-size: 14px; line-height: 1.5; font-weight: 500;"">{callToAction}</p>
                </div>";

            return BuildTemplate(title, message, detailTableHtml + callToActionHtml, footerNote: null);
        }

        public static string GetStyledEmailTemplateWithRawContent(string title, string message, string rawHtmlContent, string callToAction = null)
        {
            var callToActionHtml = string.IsNullOrEmpty(callToAction) 
                ? "" 
                : $@"
                <div style=""margin: 24px 0 0 0; padding: 16px 20px; background-color: rgba(249,168,38,0.1); border-left: 3px solid #f9a826; border-radius: 0 8px 8px 0;"">
                    <p style=""margin: 0; color: #f9a826; font-size: 14px; line-height: 1.5; font-weight: 500;"">{callToAction}</p>
                </div>";

            return BuildTemplate(title, message, rawHtmlContent + callToActionHtml, footerNote: null);
        }

        private static string BuildTemplate(string title, string message, string additionalContent, string footerNote)
        {
            var footerHtml = string.IsNullOrEmpty(footerNote)
                ? $@"<p style=""margin: 32px 0 0 0; color: #666666; font-size: 14px; line-height: 1.5;"">
                        <strong style=""color: #888888;"">Project Minerva Team</strong>
                    </p>"
                : $@"<p style=""margin: 32px 0 0 0; color: #666666; font-size: 14px; line-height: 1.5;"">
                        {footerNote}<br/>
                        <strong style=""color: #888888;"">Project Minerva Team</strong>
                    </p>";

            return $@"
            <!DOCTYPE html>
            <html>
            <head>
                <meta charset='utf-8' />
                <link rel='preconnect' href='https://fonts.googleapis.com'>
                <link rel='preconnect' href='https://fonts.gstatic.com' crossorigin>
                <link href='https://fonts.googleapis.com/css2?family=Outfit:wght@300;400;500;600;700&display=swap' rel='stylesheet'>
            </head>
            <body style=""margin: 0; padding: 0; background-color: #121212; font-family: 'Outfit', -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, Helvetica, Arial, sans-serif; color: #ffffff; text-align: center;"">
                <table width=""100%"" cellpadding=""0"" cellspacing=""0"" border=""0"" style=""background-color: #121212; width: 100%;"">
                    <tr>
                        <td align=""center"" style=""padding: 40px 20px;"">
                            <table width=""100%"" cellpadding=""0"" cellspacing=""0"" border=""0"" style=""max-width: 500px; background-color: #1e1e1e; border: 1px solid rgba(255,255,255,0.05); border-radius: 16px; box-shadow: 0 8px 32px rgba(0,0,0,0.4);"">
                                <tr>
                                    <td align=""center"" style=""padding: 40px 32px;"">
                                        <h2 style=""margin: 0 0 16px 0; color: #ffffff; font-size: 24px; font-weight: 600;"">{title}</h2>
                                        <p style=""margin: 0 0 32px 0; color: #b3b3b3; font-size: 16px; line-height: 1.5;"">{message}</p>
                                        {additionalContent ?? ""}
                                        {footerHtml}
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </body>
            </html>";
        }

        private static string BuildDetailTable(Dictionary<string, string> detailRows)
        {
            if (detailRows == null || detailRows.Count == 0)
                return "";

            var sb = new StringBuilder();
            sb.Append(@"<table width=""100%"" cellpadding=""0"" cellspacing=""0"" border=""0"" style=""margin: 0 0 8px 0; background-color: rgba(255,255,255,0.03); border-radius: 10px; overflow: hidden;"">");

            foreach (var row in detailRows)
            {
                sb.Append($@"
                    <tr>
                        <td style=""padding: 12px 16px; color: #888888; font-size: 14px; border-bottom: 1px solid rgba(255,255,255,0.05); text-align: left; width: 40%;"">{row.Key}</td>
                        <td style=""padding: 12px 16px; color: #ffffff; font-size: 14px; font-weight: 500; border-bottom: 1px solid rgba(255,255,255,0.05); text-align: right;"">{row.Value}</td>
                    </tr>");
            }

            sb.Append("</table>");
            return sb.ToString();
        }
    }
}
