using AutoMapper;
using DocumentFormat.OpenXml.Bibliography;
using Microsoft.EntityFrameworkCore;
using Project.Business.Infrastructure;
using Project.Data.Entity;
using Project.Model.Model.AdministratorModel;
using Project.Model.Model.DocumentModel;
using Project.Model.Model.DocumentTrackingBookModel;
using Project.Service.Service.Paginiated;
using Project.Shared.Common;


namespace Project.Service.Service.DocumentTrackingBookManager
{
    public class DocumentTrackingBookService(IUnitOfWork unitOfWork) : IDocumentTrackingBookService
    {
        //private readonly IUnitOfWork _unitOfWork = unitOfWork;

        //public async Task<Result<DocumentTrackingBookViewModel>> CreateDocumentTrackingBook(DocumentTrackingBookAddModel documentTrackingBook)
        //{
        //    try
        //    {
        //        string[] org = Array.Empty<string>();
        //        string[] dep = Array.Empty<string>();
        //        string[] rec = Array.Empty<string>();
        //        if (documentTrackingBook.organizations != null)
        //        {
        //            org = documentTrackingBook.organizations
        //                .Select(o => o.Trim())
        //                .Where(o => !string.IsNullOrEmpty(o))
        //                .ToArray();
        //        }
        //        if (documentTrackingBook.departments != null)
        //        {
        //            dep = documentTrackingBook.departments
        //                .Select(d => d.Trim())
        //                .Where(d => !string.IsNullOrEmpty(d))
        //                .ToArray();
        //        }
        //        if (documentTrackingBook.receivers != null)
        //        {
        //            rec = documentTrackingBook.receivers
        //                .Select(r => r.Trim())
        //                .Where(r => !string.IsNullOrEmpty(r))
        //                .ToArray();
        //        }
        //        var dtb = new DocumentTrackingBook
        //        {
        //            DocumentId = documentTrackingBook.documentId,
        //            TrackingBookId = documentTrackingBook.trackingBookId,
        //            PublishDate = documentTrackingBook.publishDate,
        //            NumberVersion = documentTrackingBook.numberVersion,
        //            NumberPage = documentTrackingBook.numberPage,
        //            Signer = documentTrackingBook.signer,
        //            Organizations = org,
        //            Departments = dep,
        //            Receivers = rec,
        //            CreatedDate = DateTime.Now,
        //            IsDeleted = false
        //        };
        //        _unitOfWork.DocumentTrackingBookRepository.Add(dtb);
        //        var rowsAffected = await _unitOfWork.SaveChangesAsync();

        //        if (rowsAffected == 0 || dtb.Id == 0)
        //        {
        //            return Result<DocumentTrackingBookViewModel>.Failure("create faild.");
        //        }
        //        var new_dtb = new DocumentTrackingBookViewModel
        //        {
        //            documentId = dtb.DocumentId,
        //            trackingBookId = dtb.TrackingBookId,
        //            publishDate = (DateTime)dtb.PublishDate,
        //            numberVersion = dtb.NumberVersion,
        //            numberPage = dtb.NumberPage,
        //            signer = dtb.Signer,
        //            organizations = dtb.Organizations,
        //            departments = dtb.Departments,
        //            receivers = dtb.Receivers,
        //            Id = dtb.Id
        //        };
        //        return Result<DocumentTrackingBookViewModel>.Success(new_dtb);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Result<DocumentTrackingBookViewModel>.Failure($"Error when create document trackingbook: {ex.Message}");
        //    }
        //}


        //public async Task<Result<DocumentTrackingBookViewModel>> GetDocumentTrackingBookById(int Id)
        //{
        //    try
        //    {
        //        var doctb = await _unitOfWork.DocumentTrackingBookRepository
        //            .GetQuery()
        //            .Where(d => d.Id == Id)
        //            .FirstOrDefaultAsync();
        //        if (doctb == null)
        //        {
        //            return Result<DocumentTrackingBookViewModel>.Failure("Not found.");
        //        }
        //        var documentTrackingBookViewModel = new DocumentTrackingBookViewModel
        //        {
        //            Id = doctb.Id,
        //            documentId = doctb.DocumentId,
        //            trackingBookId = doctb.TrackingBookId,
        //            publishDate = (DateTime)doctb.PublishDate,
        //            numberVersion = doctb.NumberVersion,
        //            numberPage = doctb.NumberPage,
        //            signer = doctb.Signer,
        //            organizations = doctb.Organizations,
        //            departments = doctb.Departments,
        //            receivers = doctb.Receivers
        //        };
        //        return Result<DocumentTrackingBookViewModel>.Success(documentTrackingBookViewModel);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Result<DocumentTrackingBookViewModel>.Failure(ex.Message);
        //    }
        //}

        public async Task<Result<int>> CountByTrackingBookIdAsync(int trackingBookId)
        {
            try
            {
                var count = await unitOfWork.DocumentTrackingBookRepository
                    .GetQuery()
                    .Where(dtb => dtb.TrackingBookId == trackingBookId && !dtb.IsDeleted)
                    .CountAsync();

                return Result<int>.Success(count);
            }
            catch (Exception ex)
            {
                return Result<int>.Failure($"Lỗi khi đếm DocumentTrackingBooks: {ex.Message}");
            }
        }

    }
}
