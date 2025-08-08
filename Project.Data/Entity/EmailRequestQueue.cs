using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Project.Data.Enum;

namespace Project.Data.Entity
{
 
    public class EmailRequestQueue
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [StringLength(255)] 
        public string Subject { get; set; }

        [Required]
        public string MsgBody { get; set; } 

        [Required]
        public string ToList { get; set; } 

        [StringLength(255)]
        public string CcList { get; set; }

        [StringLength(255)]
        public string BccList { get; set; }

        public DateTime RequestTime { get; set; }

        public DateTime? SentTime { get; set; } 

        public bool IsHtml { get; set; }

        public bool Retry { get; set; }

        public int NumberOfTimeRetried { get; set; }

        public EmailRequestStatus Status { get; set; }

        public DateTime? ExpectedSendTime { get; set; }


        public string? AttachmentsJson { get; set; }


        public EmailRequestQueue()
        {
            Retry = false;
            NumberOfTimeRetried = 0;
            Status = EmailRequestStatus.PENDING; // Default status
        }

        public EmailRequestQueue(string subject, string msgBody, string toList, string ccList, string bccList, DateTime requestTime, bool isHtml, bool retry, EmailRequestStatus status)
        {
            Subject = subject;
            MsgBody = msgBody;
            ToList = toList;
            CcList = ccList;
            BccList = bccList;
            RequestTime = requestTime;
            IsHtml = isHtml;
            Retry = retry;
            Status = status;
            NumberOfTimeRetried = 0; // Initialize
        }
    }
}