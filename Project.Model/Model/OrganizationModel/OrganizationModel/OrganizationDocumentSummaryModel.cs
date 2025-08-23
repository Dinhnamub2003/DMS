using Project.Data.Enum;
using System.Collections.Generic;

namespace Project.Model.Model.OrganizationModel.OrganizationModel
{
    /// <summary>
    /// Model trả về tổng quan công văn trong Organization
    /// </summary>
    public class OrganizationDocumentSummaryModel
    {
        /// <summary>
        /// ID của Organization
        /// </summary>
        public int OrganizationId { get; set; }

        /// <summary>
        /// Tên Organization
        /// </summary>
        public string OrganizationName { get; set; } = string.Empty;

        /// <summary>
        /// Tổng số công văn đến
        /// </summary>
        public int TotalIncomingDocuments { get; set; }

        /// <summary>
        /// Tổng số công văn đi
        /// </summary>
        public int TotalOutgoingDocuments { get; set; }

        /// <summary>
        /// Số công văn đang chờ xử lý (Pending)
        /// </summary>
        public int PendingDocuments { get; set; }

        /// <summary>
        /// Số công văn đang xử lý (Processing)
        /// </summary>
        public int ProcessingDocuments { get; set; }

        /// <summary>
        /// Số công văn đã hoàn thành (Finished)
        /// </summary>
        public int FinishedDocuments { get; set; }

        /// <summary>
        /// Số công văn đến đang chờ xử lý
        /// </summary>
        public int PendingIncomingDocuments { get; set; }

        /// <summary>
        /// Số công văn đi đang chờ xử lý
        /// </summary>
        public int PendingOutgoingDocuments { get; set; }

        /// <summary>
        /// Số công văn đến đang xử lý
        /// </summary>
        public int ProcessingIncomingDocuments { get; set; }

        /// <summary>
        /// Số công văn đi đang xử lý
        /// </summary>
        public int ProcessingOutgoingDocuments { get; set; }

        /// <summary>
        /// Số công văn đến đã hoàn thành
        /// </summary>
        public int FinishedIncomingDocuments { get; set; }

        /// <summary>
        /// Số công văn đi đã hoàn thành
        /// </summary>
        public int FinishedOutgoingDocuments { get; set; }

        /// <summary>
        /// Danh sách công văn cần xử lý gấp (có ProcessingEndDate gần đến)
        /// </summary>
        public List<UrgentDocumentModel> UrgentDocuments { get; set; } = new List<UrgentDocumentModel>();

        /// <summary>
        /// Danh sách người xử lý hiện tại
        /// </summary>
        public List<CurrentProcessorModel> CurrentProcessors { get; set; } = new List<CurrentProcessorModel>();
    }

    /// <summary>
    /// Model cho công văn cần xử lý gấp
    /// </summary>
    public class UrgentDocumentModel
    {
        public int DocumentId { get; set; }
        public string Summary { get; set; } = string.Empty;
        public DocumentType Type { get; set; }
        public UrgencyLevel Urgency { get; set; }
        public DateTime? ProcessingEndDate { get; set; }
        public string CurrentProcessor { get; set; } = string.Empty;
        public int DaysUntilDeadline { get; set; }
    }

    /// <summary>
    /// Model cho người xử lý hiện tại
    /// </summary>
    public class CurrentProcessorModel
    {
        public int UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public int DocumentsInProgress { get; set; }
        public int DocumentsPending { get; set; }
    }
}
