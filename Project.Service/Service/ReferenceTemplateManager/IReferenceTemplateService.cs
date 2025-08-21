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
        /// Sinh mẫu số ký hiệu theo Document trong DocumentTrackingBook thay vì theo TrackingBook
        /// </summary>
        /// <param name="documentId">ID của document</param>
        /// <param name="sequenceNumber">Số thứ tự sẽ được thay thế vào [stt]</param>
        /// <param name="templateId">ID của mẫu template muốn sử dụng</param>
        /// <returns>Kết quả sinh số thứ tự</returns>
        Task<Result<string>> GenerateReferenceNumberByDocumentAsync(int documentId, int sequenceNumber, int templateId);
    }
}
