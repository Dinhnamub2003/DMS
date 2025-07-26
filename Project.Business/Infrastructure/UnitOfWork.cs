using Project.Business.Infrastructure.Repository;
using Project.Data.Data;
using Project.Data.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
        private IBaseRepository<DocumentStatus>? _documentStatusRepository;
        public IBaseRepository<DocumentStatus> DocumentStatusRepository
        {
            get
            {
                if (_documentStatusRepository == null)
                {
                    _documentStatusRepository = new DocumentStatusRepository(_appDbContext);
                }
                return _documentStatusRepository;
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
