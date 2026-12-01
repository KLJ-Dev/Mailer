using System;
using System.Web.Http;
using System.Xml;
using System.Configuration;

namespace Mailer.WebApi.Controllers
{
    [RoutePrefix("api/mail")]
    public class MailerController : ApiController
    {
        [HttpGet]
        [Route("test")]
        public IHttpActionResult Test()
        {
            return Ok("API 정상 작동");
        }

        [HttpPost]
        [Route("send")]
        public IHttpActionResult Send(
     string to_email, string subject, string content)
        {
            try
            {
                // 필수 파라미터 확인
                if (string.IsNullOrWhiteSpace(to_email) ||
                    string.IsNullOrWhiteSpace(subject) ||
                    string.IsNullOrWhiteSpace(content))
                {
                    return BadRequest("필수 파라미터가 누락되었습니다.");
                }

                // Azure 환경 변수 조회
                string email = ConfigurationManager.AppSettings["MAILER_SMTP_EMAIL"];
                string password = ConfigurationManager.AppSettings["MAILER_SMTP_PASSWORD"];
                string host = ConfigurationManager.AppSettings["MAILER_SMTP_HOST"];
                string port = ConfigurationManager.AppSettings["MAILER_SMTP_PORT"];

                int smtpPort;

                // 환경 변수 유효성 확인
                if (string.IsNullOrWhiteSpace(email) ||
                    string.IsNullOrWhiteSpace(password) ||
                    string.IsNullOrWhiteSpace(host) ||
                    string.IsNullOrWhiteSpace(to_email) ||
                    !int.TryParse(port, out smtpPort))
                {
                    return InternalServerError();
                }

                // Mailer.Core 호출
                var service = new MailService(
                    host, smtpPort, false, true);

                XmlDocument result = service.SendMail(
                    email,
                    password,
                    email,
                    to_email,
                    subject,
                    content,
                    null);

                // 메일 발송 결과 확인
                XmlNode node = result == null
                    ? null
                    : result.SelectSingleNode("/root/mail/smtp/send");

                if (node == null)
                {
                    return InternalServerError();
                }

                return Ok(new
                {
                    Result = node.InnerText
                });
            }
            catch (Exception e)
            {
                System.Diagnostics.Trace.TraceError(
                    e.GetType().FullName);

                return InternalServerError();
            }
        }
    }
}