using Project.Model.Model.ReferenceTemplateModel;
using Project.Shared.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Service.Service.ReferenceTemplateManager
{
    public interface IReferenceTemplateService
    {

        
        /// <summary>
        /// Sinh mẫu số ký hiệu theo Document và TrackingBook để chuẩn bị lưu công văn vào sổ
        /// </summary>
        /// <param name="documentId">ID của document để lấy thông tin category, organization</param>
        /// <param name="trackingBookId">ID của tracking book để lấy công thức mẫu số</param>
        /// <param name="sequenceNumber">Số thứ tự sẽ được thay thế vào [stt]</param>
        /// <returns>Kết quả sinh số thứ tự</returns>
        Task<Result<string>> GenerateReferenceNumberByDocumentAsync(int documentId, int trackingBookId, int sequenceNumber);
    }
}
