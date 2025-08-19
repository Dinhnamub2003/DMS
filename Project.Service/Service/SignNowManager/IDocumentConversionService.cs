using Project.Shared.Common;

namespace Project.Service.Service.SignNowManager
{
    public interface IDocumentConversionService
    {
        /// <summary>
        /// Convert file sang PDF format
        /// </summary>
        /// <param name="fileBytes">Nội dung file dưới dạng bytes</param>
        /// <param name="fileName">Tên file gốc</param>
        /// <param name="contentType">MIME type của file</param>
        /// <returns>Bytes của file PDF đã convert</returns>
        Task<Result<byte[]>> ConvertToPdfAsync(byte[] fileBytes, string fileName, string contentType);
        
        /// <summary>
        /// Kiểm tra xem file có cần convert sang PDF không
        /// </summary>
        /// <param name="fileName">Tên file</param>
        /// <returns>True nếu cần convert, False nếu đã là PDF</returns>
        bool NeedsConversion(string fileName);
        
        /// <summary>
        /// Lấy danh sách các định dạng file được hỗ trợ convert
        /// </summary>
        /// <returns>Danh sách các extension được hỗ trợ</returns>
        IEnumerable<string> GetSupportedFormats();
    }
}
