using AutoMapper;
using Project.Model.Model.DocumentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project.Data.Entity;
using Project.Common.Helper;
using Project.Model.Model.FileUploadModel;
using Project.Model.Model.SignDocumentModel;
namespace Project.Common.AutoMapper
{
    public class DocumentMapping : Profile
    {
        public DocumentMapping()
        {


            CreateMap<FileUpload, FileUploadViewModel>()
            .ForMember(dest => dest.CreatedDate,
             opt => opt.MapFrom(src => src.CreatedDate.ToString("dd-MM-yyyy HH:mm:ss")))
            .ForMember(dest => dest.ModifiedDate,
             opt => opt.MapFrom(src => src.ModifiedDate == DateTimeOffset.MinValue ? null : src.ModifiedDate.ToString("dd-MM-yyyy HH:mm:ss")));

            CreateMap<DocumentGoAddModel, Document>()
             .ForMember(dest => dest.FileUploads, opt => opt.Ignore())
             .ForMember(dest => dest.DocumentProcesses, opt => opt.Ignore())
             .ForMember(dest => dest.Category, opt => opt.Ignore())
             .ForMember(dest => dest.Department, opt => opt.Ignore())
             .ForMember(dest => dest.Organization, opt => opt.Ignore())
             .ForMember(dest => dest.DocumentFeedbacks, opt => opt.Ignore());






            CreateMap<Document, DocumentGoViewModel>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))

            .ForMember(dest => dest.CategoryId, opt => opt.MapFrom(src => src.Category.Id))
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))

            .ForMember(dest => dest.DepartmentId, opt => opt.MapFrom(src => src.Department.Id))
            .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.Department.Name))
            .ForMember(dest => dest.OrganizationId, opt => opt.MapFrom(src => src.Organization.Id))
            .ForMember(dest => dest.OrganizationName, opt => opt.MapFrom(src => src.Organization.Name))
            .ForMember(dest => dest.FileUploads, opt => opt.MapFrom(src => src.FileUploads))

            .ForMember(dest => dest.CreatedDate,
               opt => opt.MapFrom(src => src.CreatedDate.ToString("dd-MM-yyyy HH:mm:ss")))
             .ForMember(dest => dest.ModifiedDate,
               opt => opt.MapFrom(src => src.ModifiedDate == DateTimeOffset.MinValue ? null : src.ModifiedDate.ToString("dd-MM-yyyy HH:mm:ss")))
            .ForMember(dest => dest.ProcessingEndDate,
               opt => opt.MapFrom(src => src.ProcessingEndDate));
     


            CreateMap<DocumentShared, DocumentShareViewModel>()
           .ForMember(dest => dest.Purpose, opt => opt.MapFrom(src => EnumHelper.GetDisplayName(src.Purpose)))
           .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => src.CreatedDate.ToString("dd-MM-yyyy HH:mm:ss")))
           .ForMember(dest => dest.DocumentDetail, opt => opt.MapFrom(src => src.Document))
           .ForMember(dest => dest.FileUploads, opt => opt.MapFrom(src => src.Document.FileUploads))
           .ForMember(dest => dest.ModifiedDate,
               opt => opt.MapFrom(src => src.ModifiedDate == DateTimeOffset.MinValue ? null : src.ModifiedDate.ToString("dd-MM-yyyy HH:mm:ss")));

            CreateMap<DocumentFeedback, DocumentFeedbackViewModel>()
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User.UserName));

            CreateMap<DocumentFeedbackUpdateModel, DocumentFeedback>();

            CreateMap<Document, DocumentArriveViewModel>()
             .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
            .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.Department.Name))
            .ForMember(dest => dest.OrganizationName, opt => opt.MapFrom(src => src.Organization.Name))
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User.UserName))
            .ForMember(dest => dest.Security, opt => opt.MapFrom(src => EnumHelper.GetDisplayName(src.Security)))
            .ForMember(dest => dest.Urgency, opt => opt.MapFrom(src => EnumHelper.GetDisplayName(src.Urgency)))
            .ForMember(dest => dest.Type, opt => opt.MapFrom(src => EnumHelper.GetDisplayName(src.Type)))
            .ForMember(dest => dest.Location, opt => opt.MapFrom(src => EnumHelper.GetDisplayName(src.Location)))
            .ForMember(dest => dest.FileUploads, opt => opt.MapFrom(src => src.FileUploads))
            .ForMember(dest => dest.CreatedDate,
               opt => opt.MapFrom(src => src.CreatedDate.ToString("dd-MM-yyyy HH:mm:ss")))
             .ForMember(dest => dest.ModifiedDate,
               opt => opt.MapFrom(src => src.ModifiedDate == DateTimeOffset.MinValue ? null : src.ModifiedDate.ToString("dd-MM-yyyy HH:mm:ss")))
            .ForMember(dest => dest.ProcessingEndDate,
               opt => opt.MapFrom(src => src.ModifiedDate.ToString("dd-MM-yyyy HH:mm:ss")));

            CreateMap<DocumentGoUpdateModel, Document>();





        }

    }
}
