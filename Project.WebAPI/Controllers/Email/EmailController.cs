// File: Project.Api.Controllers/EmailController.cs
using Microsoft.AspNetCore.Mvc;
using Project.Service.Service.Email; // Để sử dụng IEmailSender
using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Project.Model.Model.EmailModel; // Tùy chọn: để ghi log lỗi

namespace Project.Api.Controllers
{
    [Route("api/[controller]")] // Định nghĩa route cơ bản cho controller này là /api/Email
    [ApiController]
    public class EmailController : ControllerBase
    {


  
        public class SendEmailWithFilesRequestDto
        {
            public string RecipientEmail { get; set; }
            public string Subject { get; set; }
            public string Body { get; set; }
            public List<IFormFile> Files { get; set; } // Danh sách các file được tải lên
        }
    


    private readonly IEmailSender _emailSender;
        private readonly ILogger<EmailController> _logger; // Tùy chọn

        // Inject IEmailSender và ILogger (tùy chọn) vào constructor
        public EmailController(IEmailSender emailSender, ILogger<EmailController> logger = null)
        {
            _emailSender = emailSender;
            _logger = logger;
        }

        // Phương thức mới để xử lý tải file bằng IFormFile
        [HttpPost("send-with-files")] // Endpoint mới cho việc gửi kèm file
        public async Task<IActionResult> SendEmailWithFiles([FromForm] SendEmailWithFilesRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            List<AttachmentInfo> attachments = new List<AttachmentInfo>();

            if (request.Files != null && request.Files.Count > 0)
            {
                foreach (var file in request.Files)
                {
                    if (file.Length > 0)
                    {
                        using (var memoryStream = new MemoryStream())
                        {
                            await file.CopyToAsync(memoryStream);
                            byte[] fileBytes = memoryStream.ToArray();
                            string base64Content = Convert.ToBase64String(fileBytes);

                            attachments.Add(new AttachmentInfo
                            {
                                FileName = file.FileName,
                                ContentType = file.ContentType,
                                Content = base64Content
                            });
                        }
                    }
                }
            }

            try
            {
                await _emailSender.SendEmailAsync(
                    request.RecipientEmail,
                    request.Subject,
                    request.Body,
                    attachments
                );

                return Ok(new { Message = "Email đã được gửi thành công với tệp đính kèm!" });
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Lỗi khi gửi email tới {RecipientEmail}", request.RecipientEmail);
                return StatusCode(500, new { Message = "Đã xảy ra lỗi khi gửi email.", Error = ex.Message });
            }
        }
    }


}
