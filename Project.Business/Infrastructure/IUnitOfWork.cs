using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project.Business.Infrastructure.EmailRepository;
using Project.Business.Infrastructure.Repository;
using Project.Data.Entity;

namespace Project.Business.Infrastructure
{
    public interface IUnitOfWork : IDisposable
    {
        // Repository cho các entity từ ảnh
        IBaseRepository<AppRole> AppRoleRepository { get; }
        IBaseRepository<AppUser> AppUserRepository { get; }
        IBaseRepository<Category> CategoryRepository { get; }
        IBaseRepository<Department> DepartmentRepository { get; }
        IBaseRepository<Document> DocumentRepository { get; }
        IBaseRepository<DocumentProcess> DocumentProcessRepository { get; }
        IBaseRepository<FileUpload> FileUploadRepository { get; }
        IBaseRepository<Organization> OrganizationRepository { get; }
        IBaseRepository<Permission> PermissionRepository { get; }
        IBaseRepository<RolePermission> RolePermissionRepository { get; }
        IBaseRepository<UserPermission> UserPermissionRepository { get; }
        IBaseRepository<DocumentFeedback> DocumentFeedbackRepository { get; }
        IBaseRepository<DocumentShared> DocumentShareRepository { get; }
        IBaseRepository<DocumentHistory> DocumentHistoryRepository { get; }
        IBaseRepository<Notification> NotificationRepository { get; }

        

        IBaseRepository<AppRefreshToken> AppRefreshTokenRepository { get; }


        IBaseRepository<OrganizationInvitation> OrganizationInvitationRepository { get; }

        IBaseRepository<OrganizationLink> OrganizationLinkRepository { get; }

        IBaseRepository<InvitationToken> InvitationTokenRepository { get; }
        IBaseRepository<SignDocument> SignDocumentRepository { get; }
        IBaseRepository<DocumentTransfer> DocumentTransferRepository { get; }
        IBaseRepository<SignNowAccount> SignNowAccountRepository { get; }
        IEmailRequestQueueRepository EmailRequestQueueRepository { get; }
        IEmailTemplateRepository EmailTemplateRepository { get; }
        IBaseRepository<Administrator> AdministratorRepository { get; }
        IBaseRepository<Follower> FollowerRepository { get; }
        IBaseRepository<TrackingBook> TrackingBookRepository { get; }
        IBaseRepository<ComponentReferenceTemplate> ComponentReferenceTemplateRepository { get; }
        IBaseRepository<ReferenceTemplate> ReferenceTemplateRepository { get; }
        IBaseRepository<TrackingBookCategory> TrackingBookCategoryRepository { get; }
        IBaseRepository<DocumentTrackingBook> DocumentTrackingBookRepository { get; }

        // Generic repository method
        IBaseRepository<T> GenericRepository<T>() where T : class;

        // Save methods
        int SaveChanges();
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
        Task<int> SaveChangesAsync();
    }

}
