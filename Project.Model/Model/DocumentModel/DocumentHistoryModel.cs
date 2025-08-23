using Project.Data.Enum;
using System;

namespace Project.Model.Model.DocumentModel
{
    /// <summary>
    /// Model lưu trữ lịch sử hoàn chỉnh của document
    /// </summary>
    public class DocumentHistoryModel
    {
        /// <summary>
        /// Hành động được thực hiện
        /// </summary>
        public int? Id { get; set; }
        public string Action { get; set; } = string.Empty;
        /// <summary>
        /// Trạng thái của hành động
        /// </summary>
        public DocumentShareStatus Status { get; set; }
        /// <summary>
        /// Thời gian thực hiện hành động
        /// </summary>
        public string? Date { get; set; }
        /// <summary>
        /// Lý do hoặc ghi chú
        /// </summary>
        public string? Request { get; set; }

        /// <summary>
        /// Tên người thực hiện hành động
        /// </summary>
        public string UserName { get; set; } = string.Empty;
        /// <summary>
        /// Tên người nhận
        /// </summary>
        public string TargetName { get; set; } = string.Empty;
  
    }
}
