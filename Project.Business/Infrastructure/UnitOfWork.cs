using Project.Business.Infrastructure.Repository;
using Project.Data.Data;
using Project.Data.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using Project.Business.Infrastructure.EmailRepository;
namespace Project.Business.Infrastructure
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _appDbContext;

        public UnitOfWork(ApplicationDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        // AppRole Repository
        private IBaseRepository<AppRole>? _appRoleRepository;
        public IBaseRepository<AppRole> AppRoleRepository
        {
            get
            {
                if (_appRoleRepository == null)
                {
                    _appRoleRepository = new AppRoleRepository(_appDbContext);
                }
                return _appRoleRepository;
            }
        }
        



        // AppUser Repository
        private IBaseRepository<AppUser>? _appUserRepository;
        public IBaseRepository<AppUser> AppUserRepository
        {
            get
            {
                if (_appUserRepository == null)
                {
                    _appUserRepository = new AppUserRepository(_appDbContext);
                }
                return _appUserRepository;
            }
        }

        // Category Repository
        private IBaseRepository<Category>? _categoryRepository;
        public IBaseRepository<Category> CategoryRepository
        {
            get
            {
                if (_categoryRepository == null)
                {
                    _categoryRepository = new CategoryRepository(_appDbContext);
                }
                return _categoryRepository;
            }
        }

        // Department Repository
        private IBaseRepository<Department>? _departmentRepository;
        public IBaseRepository<Department> DepartmentRepository
        {
            get
            {
                if (_departmentRepository == null)
                {
                    _departmentRepository = new DepartmentRepository(_appDbContext);
                }
                return _departmentRepository;
            }
        }

        // Document Repository
        private IBaseRepository<Document>? _documentRepository;
        public IBaseRepository<Document> DocumentRepository
        {
            get
            {
                if (_documentRepository == null)
                {
                    _documentRepository = new DocumentRepository(_appDbContext);
                }
                return _documentRepository;
            }
        }

        // DocumentStatus Repository
        private IBaseRepository<DocumentProcess>? _documentProcessRepository;
        public IBaseRepository<DocumentProcess> DocumentProcessRepository
        {
            get
            {
                if (_documentProcessRepository == null)
                {
                    _documentProcessRepository = new DocumentProcessRepository(_appDbContext);
                }
                return _documentProcessRepository;
            }
        }

        // FileUpload Repository
        private IBaseRepository<FileUpload>? _fileUploadRepository;
        public IBaseRepository<FileUpload> FileUploadRepository
        {
            get
            {
                if (_fileUploadRepository == null)
                {
                    _fileUploadRepository = new FileUploadRepository(_appDbContext);
                }
                return _fileUploadRepository;
            }
        }

        // Organization Repository
        private IBaseRepository<Organization>? _organizationRepository;
        public IBaseRepository<Organization> OrganizationRepository
        {
            get
            {
                if (_organizationRepository == null)
                {
                    _organizationRepository = new OrganizationRepository(_appDbContext);
                }
                return _organizationRepository;
            }
        }

        // Permission Repository
        private IBaseRepository<Permission>? _permissionRepository;
        public IBaseRepository<Permission> PermissionRepository
        {
            get
            {
                if (_permissionRepository == null)
                {
                    _permissionRepository = new PermissionRepository(_appDbContext);
                }
                return _permissionRepository;
            }
        }

        // RolePermission Repository
        private IBaseRepository<RolePermission>? _rolePermissionRepository;
        public IBaseRepository<RolePermission> RolePermissionRepository
        {
            get
            {
                if (_rolePermissionRepository == null)
                {
                    _rolePermissionRepository = new RolePermissionRepository(_appDbContext);
                }
                return _rolePermissionRepository;
            }
        }

        // UserPermission Repository
        private IBaseRepository<UserPermission>? _userPermissionRepository;
        public IBaseRepository<UserPermission> UserPermissionRepository
        {
            get
            {
                if (_userPermissionRepository == null)
                {
                    _userPermissionRepository = new UserPermissionRepository(_appDbContext);
                }
                return _userPermissionRepository;
            }
        }

        // DocumentFeedback Repository
        private IBaseRepository<DocumentFeedback>? _documentFeedbackRepository;
        public IBaseRepository<DocumentFeedback> DocumentFeedbackRepository
        {
            get
            {
                if (_documentFeedbackRepository == null)
                {
                    _documentFeedbackRepository = new DocumentFeedbackRepository(_appDbContext);
                }
                return _documentFeedbackRepository;
            }
        }

        // DocumentShare Repository
        private IBaseRepository<DocumentShared>? _documentShareRepository;
        public IBaseRepository<DocumentShared> DocumentShareRepository
        {
            get
            {
                if (_documentShareRepository == null)
                {
                    _documentShareRepository = new DocumentShareRepository(_appDbContext);
                }
                return _documentShareRepository;
            }
        }

        private IBaseRepository<Notification>? _notificationRepository;
        public IBaseRepository<Notification> NotificationRepository
        {
            get
            {
                if (_notificationRepository == null)
                {
                    _notificationRepository = new NotificationRepository(_appDbContext);
                }
                return _notificationRepository;
            }
        }



        private IBaseRepository<AppRefreshToken>? _refreshTokenRepository;
        public IBaseRepository<AppRefreshToken> AppRefreshTokenRepository
        {
            get
            {
                if (_refreshTokenRepository == null)
                {
                    _refreshTokenRepository = new AppRefreshTokenRepository(_appDbContext);
                }
                return _refreshTokenRepository;
            }
        }



        // DocumentHistory Repository
        private IBaseRepository<DocumentHistory>? _documentHistoryRepository;
        public IBaseRepository<DocumentHistory> DocumentHistoryRepository
        {
            get
            {
                if (_notificationRepository == null)
                    if (_documentHistoryRepository == null)
                    {
                        _notificationRepository = new NotificationRepository(_appDbContext);
                        _documentHistoryRepository = new DocumentHistoryRepository(_appDbContext);
                    }
                return _documentHistoryRepository;
            }
        }






        // EmailRequestQueue Repository
        private IEmailRequestQueueRepository? _emailRequestQueueRepository;
        public IEmailRequestQueueRepository EmailRequestQueueRepository
        {
            get
            {
                if (_emailRequestQueueRepository == null)
                {
                    // Sửa lỗi ở đây: Sử dụng đúng namespace
                    _emailRequestQueueRepository = new EmailRequestQueueRepository(_appDbContext);
                }
                return _emailRequestQueueRepository;
            }
        }

        // EmailTemplate Repository
        private IEmailTemplateRepository? _emailTemplateRepository;
        public IEmailTemplateRepository EmailTemplateRepository
        {
            get
            {
                if (_emailTemplateRepository == null)
                {
                    // Sửa lỗi ở đây: Sử dụng đúng namespace
                    _emailTemplateRepository = new EmailTemplateRepository(_appDbContext);
                }
                return _emailTemplateRepository;
            }
        }



        // NEW: OrganizationInvitation Repository
        private IBaseRepository<OrganizationInvitation>? _organizationInvitationRepository;
        public IBaseRepository<OrganizationInvitation> OrganizationInvitationRepository
        {
            get
            {
                if (_organizationInvitationRepository == null)
                {
                    _organizationInvitationRepository = new OrganizationInvitationRepository(_appDbContext);
                }
                return _organizationInvitationRepository;
            }
        }

        // NEW: OrganizationLink Repository
        private IBaseRepository<OrganizationLink>? _organizationLinkRepository;
        public IBaseRepository<OrganizationLink> OrganizationLinkRepository
        {
            get
            {
                if (_organizationLinkRepository == null)
                {
                    _organizationLinkRepository = new OrganizationLinkRepository(_appDbContext);
                }
                return _organizationLinkRepository;
            }
        }
        
        // NEW: SignDocument Repository
        private IBaseRepository<SignDocument>? _signDocumentRepository;
        public IBaseRepository<SignDocument> SignDocumentRepository
        {
            get
            {
                if (_signDocumentRepository == null)
                {
                    _signDocumentRepository = new SignDocumentRepository(_appDbContext);
                }
                return _signDocumentRepository;
            }
        }

        // NEW: SignNowAccount Repository
        private IBaseRepository<SignNowAccount>? _signNowAccountRepository;
        public IBaseRepository<SignNowAccount> SignNowAccountRepository
        {
            get
            {
                if (_signNowAccountRepository == null)
                {
                    _signNowAccountRepository = new SignNowAccountRepository(_appDbContext);
                }
                return _signNowAccountRepository;
            }
        }
        private IBaseRepository<DocumentTransfer>? _documentTransferRepository;
        public IBaseRepository<DocumentTransfer> DocumentTransferRepository
        {
            get
            {
                if (_documentTransferRepository == null)
                {
                    _documentTransferRepository = new DocumentTransferRepository(_appDbContext);
                }
                return _documentTransferRepository;
            }
        }
        private IBaseRepository<InvitationToken>? _invitationTokensRepository;
        public IBaseRepository<InvitationToken> InvitationTokenRepository
        {
            get
            {
                if (_invitationTokensRepository == null)
                {
                    _invitationTokensRepository = new InvitationTokenRepository(_appDbContext);
                }
                return _invitationTokensRepository;
            }
        }


        // Administrator Repository
        private IBaseRepository<Administrator>? _administratorRepository;
        public IBaseRepository<Administrator> AdministratorRepository
        {
            get
            {
                if (_administratorRepository == null)
                {
                    _administratorRepository = new AdministratorRepository(_appDbContext);
                }
                return _administratorRepository;
            }
        }

        // Follower Repository
        private IBaseRepository<Follower>? _followerRepository;
        public IBaseRepository<Follower> FollowerRepository
        {
            get
            {
                if (_followerRepository == null)
                {
                    _followerRepository = new FollowerRepository(_appDbContext);
                }
                return _followerRepository;
            }
        }

        // TrackingBook Repository
        private IBaseRepository<TrackingBook>? _trackingBookRepository;
        public IBaseRepository<TrackingBook> TrackingBookRepository
        {
            get
            {
                if (_trackingBookRepository == null)
                {
                    _trackingBookRepository = new TrackingBookRepository(_appDbContext);
                }
                return _trackingBookRepository;
            }
        }

        // TrackingBookCategory Repository
        private IBaseRepository<TrackingBookCategory>? _trackingBookCategoryRepository;
        public IBaseRepository<TrackingBookCategory> TrackingBookCategoryRepository
        {
            get
            {
                if (_trackingBookCategoryRepository == null)
                {
                    _trackingBookCategoryRepository = new TrackingBookCategoryRepository(_appDbContext);
                }
                return _trackingBookCategoryRepository;
            }
        }

        // ReferenceTemplate Repository
        private IBaseRepository<ReferenceTemplate>? _referenceTemplateRepository;
        public IBaseRepository<ReferenceTemplate> ReferenceTemplateRepository
        {
            get
            {
                if (_referenceTemplateRepository == null)
                {
                    _referenceTemplateRepository = new ReferenceTemplateRepository(_appDbContext);
                }
                return _referenceTemplateRepository;
            }
        }

        // ComponentReferenceTemplate Repository
        private IBaseRepository<ComponentReferenceTemplate>? _componentReferenceTemplateRepository;
        public IBaseRepository<ComponentReferenceTemplate> ComponentReferenceTemplateRepository
        {
            get
            {
                if (_componentReferenceTemplateRepository == null)
                {
                    _componentReferenceTemplateRepository = new ComponentReferenceTemplateRepository(_appDbContext);
                }
                return _componentReferenceTemplateRepository;
            }
        }

        // DocumentTrackingBook Repository
        private IBaseRepository<DocumentTrackingBook>? _documentTrackingBookRepository;
        public IBaseRepository<DocumentTrackingBook> DocumentTrackingBookRepository
        {
            get
            {
                if (_documentTrackingBookRepository == null)
                {
                    _documentTrackingBookRepository = new DocumentTrackingbookRepository(_appDbContext);
                }
                return _documentTrackingBookRepository;
            }
        }

        // Generic Repository method
        public IBaseRepository<T> GenericRepository<T>() where T : class
        {
            return new BaseRepository<T, ApplicationDbContext>(_appDbContext);
        }

        // Save Changes methods
        public int SaveChanges()
        {
            return _appDbContext.SaveChanges();
        }

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return _appDbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _appDbContext.SaveChangesAsync();
        }

        // Dispose method
        public void Dispose()
        {
            _appDbContext.Dispose();
        }
    }
}
