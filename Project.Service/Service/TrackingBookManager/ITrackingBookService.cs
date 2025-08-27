using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Http;
using Project.Data.Enum;
using Project.Data.Exceptions;
using Project.Model.Model.TrackingBookModel;
using Project.Shared.Common;

namespace Project.Service.Service.TrackingBookManager
{
    public interface ITrackingBookService
    {
        //Task<Result<bool>> StoreDocumentToTrackingBook(int trackingBookId, int documentID);
        Task<Result<TrackingBookViewModel>> GetTrackingBookByIdAsync(int trackingBookId);
        Task<Result<TrackingBookViewModel>> AddIncomingTrackingBookAsync(IncomingTrackingBookAddModel trackingBookAdd);
        Task<Result<TrackingBookViewModel>> AddOutcomingTrackingBookAsync(OutcomingTrackingBookAddModel trackingBookAdd);
        Task<Result<List<TrackingBookListViewModel>>> GetAllTrackingBookByOrganizationIdAsync(int organizationId, TrackingBookType? trackingBookType, int[]? categories);
        Task<Result<bool>> UpdateTrackingBookAsync(int trackingBookId, TrackingBookUpdateModel trackingBookUpdate);
        Task<Result<bool>> DeleteTrackingBookAsync(int trackingBookId);
        Task<Result<bool>> AutoCompleteTrackingBookAsync(int trackingBookId);
        Task<Result<bool>> ChangeTrackingBookStatusAsync(int trackingBookId, TrackingBookStatus status);
        Task<Result<byte[]>> ExportDocumentsToExcelAsync(int trackingBookId, int organizationId, DateTime fromDate, DateTime toDate);
        Task<Result<byte[]>> ExportOutcomingDocumentsToExcelAsync(int trackingBookId, int organizationId, DateTime fromDate, DateTime toDate);
        Task<Result<byte[]>> ExportIncomingDocumentsToExcelAsync(int trackingBookId, int organizationId, DateTime fromDate, DateTime toDate);
    }
}
