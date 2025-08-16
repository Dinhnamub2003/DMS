using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Project.Data.Entity;
using Project.Data.Enum;

namespace Project.Data.Data
{
    public class SeedData
    {


        public static void SeedAllData(ModelBuilder modelBuilder)
        {
            SeedRoles(modelBuilder);
            SeedPermissions(modelBuilder);
            SeedRolePermissions(modelBuilder);
            //SeedUserPermissions(modelBuilder);

            // Thêm các mẫu dữ liệu cho các bảng khác
            SeedOrganizations(modelBuilder);
            SeedDepartments(modelBuilder);
            SeedAppUsers(modelBuilder);

            SeedCategories(modelBuilder);


            SeedDocuments(modelBuilder);
            SeedTrackingBooks(modelBuilder);

            SeedEmailTemplates(modelBuilder);
            SeedComponentReferenceTemplate(modelBuilder);
            SeedDocumentShare(modelBuilder);
            //SeedDocumentProcess(modelBuilder);
        }


        public static void SeedRoles(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AppRole>().HasData(
                new AppRole { Id = 1, Name = "ORG_LEADER", DisplayName = "Trưởng đơn vị", Description = "Trưởng đơn vị", OrganizationId = 1 },
                //new AppRole { Id = 2, Name = "SUB_ORG_LEADER", DisplayName = "Phó trưởng đơn vị", Description = "Phó trưởng đơn vị" },
                new AppRole { Id = 3, Name = "DEPT_LEADER", DisplayName = "Trưởng phòng ban", Description = "Trưởng phòng ban", OrganizationId = 1 },
                //new AppRole { Id = 4, Name = "SUB_DEPT_LEADER", DisplayName = "Phó phòng ban", Description = "Phó phòng ban" },
                //new AppRole { Id = 5, Name = "TEAM_LEADER", DisplayName = "Tổ trưởng", Description = "Tổ trưởng" },
                new AppRole { Id = 6, Name = "DOC_HANDLER", DisplayName = "Chuyên viên", Description = "Chuyên viên", OrganizationId = 1 },
                new AppRole { Id = 7, Name = "DOC_OFFICER", DisplayName = "Văn thư", Description = "Văn thư", OrganizationId = 1 },
                new AppRole { Id = 8, Name = "ADMIN_ORG", DisplayName = "Admin đơn vị", Description = "Admin đơn vị", OrganizationId = 1 }
            );
        }

        public static void SeedDocumentShare(ModelBuilder builder)
        {
            builder.Entity<DocumentShared>().HasData(

                new DocumentShared
                {
                    Id = 1,
                    DocumentId = 1,
                    UserId = 1,
                    Status = DocumentShareStatus.Pending,
                    Purpose = SharePurpose.Submit,
                    IsViewable = true,
                    IsEditable = true,
                    IsDeletable = true,
                    CreatedBy = 7,
                    CreatedDate = DateTime.Now,
                    ModifiedDate = DateTime.Now,
                    ModifiedBy = 1,
                    DeleteAt = null,
                    IsDeleted = false
                },
            new DocumentShared
            {
                Id = 2,
                DocumentId = 1,
                UserId = 3,
                Status = DocumentShareStatus.Pending,
                Purpose = SharePurpose.Submit,
                IsViewable = true,
                IsEditable = true,
                IsDeletable = true,
                CreatedBy = 7,
                CreatedDate = DateTime.Now,
                ModifiedDate = DateTime.Now,
                ModifiedBy = 1,
                DeleteAt = null,
                IsDeleted = false
            });
        }

        //public static void SeedDocumentProcess(ModelBuilder builder)
        //{
        //    builder.Entity<DocumentProcess>().HasData(

        //        new DocumentProcess
        //        {
        //            Id = 1,
        //            DocumentName ="Document A",
        //            DocumentShareId = 1,
        //            Request = "Xem lại trích yếu",
        //            Status = ProcessStatus.Rejected,
        //            TargetName ="Nguyễn Văn Trường",
        //            UserName ="Nguyễn Văn Minh",
        //            CreatedBy = 1,
        //            CreatedDate = DateTime.Now,
        //            ModifiedDate = DateTime.Now,
        //            ModifiedBy = 1,
        //            DeleteAt = null,
        //            IsDeleted = false
        //        });
        //}
        public static void SeedPermissions(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Permission>().HasData(
                new Permission { Id = 1, Code = "CREATE_DOCUMENT", DisplayName = "Tạo mới văn bản", Description = "Quyền tạo mới văn bản" },
                new Permission { Id = 2, Code = "VIEW_DOCUMENT", DisplayName = "Xem văn bản", Description = "Quyền xem văn bản" },
                new Permission { Id = 3, Code = "EDIT_DOCUMENT", DisplayName = "Chỉnh sửa văn bản", Description = "Quyền chỉnh sửa văn bản" },
                new Permission { Id = 4, Code = "DELETE_DOCUMENT", DisplayName = "Xóa văn bản", Description = "Quyền xóa văn bản" },
                new Permission { Id = 5, Code = "SUBMIT_DOCUMENT", DisplayName = "Trình văn bản lên cấp cao hơn", Description = "Quyền trình văn bản lên cấp cao hơn" },
                new Permission { Id = 6, Code = "PROCESS_DOCUMENT", DisplayName = "Phê duyệt văn bản", Description = "Quyền phê duyệt văn bản" },
                new Permission { Id = 7, Code = "SIGN_FINAL_DOCUMENT", DisplayName = "Ký chính văn bản", Description = "Quyền ký chính văn bản" },
                new Permission { Id = 8, Code = "SIGN_DOCUMENT", DisplayName = "Ký phụ văn bản", Description = "Quyền ký phụ văn bản" },
                new Permission { Id = 9, Code = "PUBLISH_DOCUMENT", DisplayName = "Ban hành, gửi văn bản", Description = "Quyền ban hành, gửi văn bản" },
                new Permission { Id = 10, Code = "CREATE_DOC_BOOK", DisplayName = "Tạo sổ công văn", Description = "Quyền tạo sổ công văn" },
                new Permission { Id = 11, Code = "VIEW_DOC_BOOK", DisplayName = "Xem sổ công văn", Description = "Quyền xem sổ công văn" },
                new Permission { Id = 12, Code = "EDIT_DOC_BOOK", DisplayName = "Chỉnh sửa sổ công", Description = "Quyền chỉnh sửa sổ công văn" },
                new Permission { Id = 13, Code = "FOLLOW_DOC_BOOK", DisplayName = "Theo dõi sổ công văn", Description = "Quyền theo dõi sổ công văn" },
                new Permission { Id = 14, Code = "WRITE_DOC_BOOK", DisplayName = "Ghi văn bản vào sổ công văn", Description = "Quyền ghi văn bản vào sổ công văn" },
                new Permission { Id = 15, Code = "CREATE_WORKFLOW", DisplayName = "Tạo mới luồng xử lý", Description = "Quyền tạo mới luồng xử lý" },
                new Permission { Id = 16, Code = "EDIT_WORKFLOW", DisplayName = "Chỉnh sửa luồng xử lý", Description = "Quyền chỉnh sửa luồng xử lý" },
                new Permission { Id = 17, Code = "VIEW_WORKFLOW", DisplayName = "Xem luồng xử lý", Description = "Quyền xem luồng xử lý" },
                new Permission { Id = 18, Code = "DELETE_WORKFLOW", DisplayName = "Xóa luồng xử lý", Description = "Quyền xóa luồng xử lý" },
                new Permission { Id = 19, Code = "APPLY_WORKFLOW", DisplayName = "Thực thi luồng xử lý", Description = "Quyền thực thi luồng xử lý" },
                new Permission { Id = 20, Code = "DELEGATE_PROCESS", DisplayName = "Ủy quyền cho người dưới mình một cấp", Description = "Quyền ủy quyền cho người dưới mình một cấp" },
                new Permission { Id = 21, Code = "INVITE_ORGANIZATION", DisplayName = "Cho phép mời đơn vị khác liên kết", Description = "Quyền cho phép mời đơn vị khác liên kết" },
                new Permission { Id = 22, Code = "ACCEPT_INVITE", DisplayName = "Chấp nhận yêu cầu liên kết đơn vị", Description = "Quyền chấp nhận yêu cầu liên kết đơn vị" }
            );
        }



        public static void SeedRolePermissions(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<RolePermission>().HasData(
                // Org_leader
                new RolePermission { Id = 1, RoleId = 1, RoleName = "ORG_LEADER", PermissionId = 1, PermissionName = "CREATE_DOCUMENT" },
                new RolePermission { Id = 2, RoleId = 1, RoleName = "ORG_LEADER", PermissionId = 2, PermissionName = "VIEW_DOCUMENT" },
                new RolePermission { Id = 3, RoleId = 1, RoleName = "ORG_LEADER", PermissionId = 3, PermissionName = "EDIT_DOCUMENT" },
                new RolePermission { Id = 4, RoleId = 1, RoleName = "ORG_LEADER", PermissionId = 4, PermissionName = "DELETE_DOCUMENT" },
                new RolePermission { Id = 5, RoleId = 1, RoleName = "ORG_LEADER", PermissionId = 5, PermissionName = "SUBMIT_DOCUMENT" },
                new RolePermission { Id = 6, RoleId = 1, RoleName = "ORG_LEADER", PermissionId = 6, PermissionName = "PROCESS_DOCUMENT" },
                new RolePermission { Id = 7, RoleId = 1, RoleName = "ORG_LEADER", PermissionId = 7, PermissionName = "SIGN_FINAL_DOCUMENT" },
                new RolePermission { Id = 8, RoleId = 1, RoleName = "ORG_LEADER", PermissionId = 20, PermissionName = "DELEGATE_PROCESS" },
                new RolePermission { Id = 9, RoleId = 1, RoleName = "ORG_LEADER", PermissionId = 21, PermissionName = "INVITE_ORGANIZATION" },
                new RolePermission { Id = 10, RoleId = 1, RoleName = "ORG_LEADER", PermissionId = 22, PermissionName = "ACCEPT_INVITE" },

                // Dept_leader
                new RolePermission { Id = 17, RoleId = 3, RoleName = "DEPT_LEADER", PermissionId = 1, PermissionName = "CREATE_DOCUMENT" },
                new RolePermission { Id = 18, RoleId = 3, RoleName = "DEPT_LEADER", PermissionId = 2, PermissionName = "VIEW_DOCUMENT" },
                new RolePermission { Id = 19, RoleId = 3, RoleName = "DEPT_LEADER", PermissionId = 3, PermissionName = "EDIT_DOCUMENT" },
                new RolePermission { Id = 20, RoleId = 3, RoleName = "DEPT_LEADER", PermissionId = 4, PermissionName = "DELETE_DOCUMENT" },
                new RolePermission { Id = 21, RoleId = 3, RoleName = "DEPT_LEADER", PermissionId = 5, PermissionName = "SUBMIT_DOCUMENT" },
                new RolePermission { Id = 22, RoleId = 3, RoleName = "DEPT_LEADER", PermissionId = 6, PermissionName = "PROCESS_DOCUMENT" },
                new RolePermission { Id = 23, RoleId = 3, RoleName = "DEPT_LEADER", PermissionId = 8, PermissionName = "SIGN_DOCUMENT" },

                // Doc_handler
                new RolePermission { Id = 34, RoleId = 6, RoleName = "DOC_HANDLER", PermissionId = 1, PermissionName = "CREATE_DOCUMENT" },
                new RolePermission { Id = 35, RoleId = 6, RoleName = "DOC_HANDLER", PermissionId = 2, PermissionName = "VIEW_DOCUMENT" },
                new RolePermission { Id = 36, RoleId = 6, RoleName = "DOC_HANDLER", PermissionId = 3, PermissionName = "EDIT_DOCUMENT" },
                new RolePermission { Id = 37, RoleId = 6, RoleName = "DOC_HANDLER", PermissionId = 4, PermissionName = "DELETE_DOCUMENT" },
                new RolePermission { Id = 38, RoleId = 6, RoleName = "DOC_HANDLER", PermissionId = 5, PermissionName = "SUBMIT_DOCUMENT" },

                // Doc_officer
                new RolePermission { Id = 39, RoleId = 7, RoleName = "DOC_OFFICER", PermissionId = 9, PermissionName = "PUBLISH_DOCUMENT" },
                new RolePermission { Id = 40, RoleId = 7, RoleName = "DOC_OFFICER", PermissionId = 10, PermissionName = "CREATE_DOC_BOOK" },
                new RolePermission { Id = 41, RoleId = 7, RoleName = "DOC_OFFICER", PermissionId = 11, PermissionName = "VIEW_DOC_BOOK" },
                new RolePermission { Id = 42, RoleId = 7, RoleName = "DOC_OFFICER", PermissionId = 12, PermissionName = "EDIT_DOC_BOOK" },
                new RolePermission { Id = 43, RoleId = 7, RoleName = "DOC_OFFICER", PermissionId = 14, PermissionName = "WRITE_DOC_BOOK" }
            );
        }





        private static void SeedOrganizations(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Organization>().HasData(
                new Organization { Id = 1, Name = "Organization A", Description = "Tổ chức A", Status = 1 },
                new Organization { Id = 2, Name = "Organization B", Description = "Tổ chức B", Status = 1 }
            );
        }

        private static void SeedDepartments(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Department>().HasData(
                new Department { Id = 1, Name = "Department A", Description = "Phòng ban A", Status = 1, OrganizationId = 1 },
                new Department { Id = 2, Name = "Department B", Description = "Phòng ban B", Status = 1, OrganizationId = 1 },
                new Department { Id = 3, Name = "Department C", Description = "Phòng ban C", Status = 1, OrganizationId = 2 }
            );
        }

        private static void SeedCategories(ModelBuilder modelBuilder)
        {
            // Sử dụng một thời điểm cố định cho các trường audit
            var now = DateTimeOffset.UtcNow;
            var systemUserId = 1; // ID của người dùng hệ thống hoặc admin

            modelBuilder.Entity<Category>().HasData(
                new Category
                {
                    Id = 1,
                    Name = "Category A",
                    Description = "Danh mục A",
                    Acronym = "CA", // <<-- THÊM GIÁ TRỊ CHO ACRONYM
                    Status = 1,
                    DeptId = 1,
                    CreatedDate = now, // <<-- THÊM GIÁ TRỊ CHO CÁC TRƯỜNG AUDIT
                    ModifiedDate = now,
                    CreatedBy = systemUserId,
                    ModifiedBy = systemUserId,
                    IsDeleted = false
                },
                new Category
                {
                    Id = 2,
                    Name = "Category B",
                    Description = "Danh mục B",
                    Acronym = "CB", // <<-- THÊM GIÁ TRỊ CHO ACRONYM
                    Status = 1,
                    DeptId = 1,
                    CreatedDate = now, // <<-- THÊM GIÁ TRỊ CHO CÁC TRƯỜNG AUDIT
                    ModifiedDate = now,
                    CreatedBy = systemUserId,
                    ModifiedBy = systemUserId,
                    IsDeleted = false
                },
                new Category
                {
                    Id = 3,
                    Name = "Category C",
                    Description = "Danh mục C",
                    Acronym = "CC", // <<-- THÊM GIÁ TRỊ CHO ACRONYM
                    Status = 1,
                    DeptId = 2,
                    CreatedDate = now, // <<-- THÊM GIÁ TRỊ CHO CÁC TRƯỜNG AUDIT
                    ModifiedDate = now,
                    CreatedBy = systemUserId,
                    ModifiedBy = systemUserId,
                    IsDeleted = false
                }
            );
        }





        private static void SeedAppUsers(ModelBuilder modelBuilder)
        {
            var createdDate = DateTimeOffset.UtcNow;

            // Sử dụng ASP.NET Core Identity PasswordHasher
            var passwordHasher = new PasswordHasher<AppUser>();
            var dummyUser = new AppUser(); // Tạo user tạm để hash password
            var hashedPassword = passwordHasher.HashPassword(dummyUser, "Password123!");

            modelBuilder.Entity<AppUser>().HasData(
                // Org_leader (Role ID: 1) - Organization 1
                new AppUser
                {
                    Id = 1,
                    UserName = "truong.donvi",
                    NormalizedUserName = "TRUONG.DONVI",
                    Email = "truongkunnn1@gmail.com",
                    NormalizedEmail = "TRUONGKUNNN1@GMAIL.COM",
                    EmailConfirmed = true,
                    PasswordHash = hashedPassword,
                    FirstName = "Nguyễn Văn",
                    LastName = "Minh",
                    Avatar = "https://via.placeholder.com/150/1.jpg",
                    Dob = new DateTime(1975, 3, 15),
                    Gender = true,
                    Status = 1,
                    OrganizationId = 1,
                    DeptId = 1, // Gán vào Department A của Organization 1 (hợp lệ)
                    RoleId = 1,
                    PhoneNumber = "0901234567",
                    PhoneNumberConfirmed = true,
                    CreatedDate = createdDate,
                    ModifiedDate = createdDate,
                    CreatedBy = 1,
                    ModifiedBy = 1,
                    IsDeleted = false,
                    DeleteAt = null,
                    SecurityStamp = Guid.NewGuid().ToString(),
                    ConcurrencyStamp = Guid.NewGuid().ToString()
                },
                // Org_leader (Role ID: 1) - Organization 2
                new AppUser
                {
                    Id = 2,
                    UserName = "truong.donvi2",
                    NormalizedUserName = "TRUONG.DONVI2",
                    Email = "kibyhunter99@gmail.com",
                    NormalizedEmail = "KIBYHUNTER99@GMAIL.COM",
                    EmailConfirmed = true,
                    PasswordHash = hashedPassword,
                    FirstName = "Nguyễn Văn",
                    LastName = "Trường",
                    Avatar = "https://via.placeholder.com/150/17.jpg",
                    Dob = new DateTime(1977, 3, 15),
                    Gender = true,
                    Status = 1,
                    OrganizationId = 2,
                    DeptId = 3, // Đã sửa: Gán vào Department C của Organization 2 (DeptId 2 không thuộc Org 2)
                    RoleId = 1,
                    PhoneNumber = "0901234554",
                    PhoneNumberConfirmed = true,
                    CreatedDate = createdDate,
                    ModifiedDate = createdDate,
                    CreatedBy = 1,
                    ModifiedBy = 1,
                    IsDeleted = false,
                    DeleteAt = null,
                    SecurityStamp = Guid.NewGuid().ToString(),
                    ConcurrencyStamp = Guid.NewGuid().ToString()
                },

                // Dept_leader (Role ID: 3) - Department A (Org 1)
                new AppUser
                {
                    Id = 3,
                    UserName = "truong.phongban.a",
                    NormalizedUserName = "TRUONG.PHONGBAN.A",
                    Email = "truong.phongban.a@company.vn",
                    NormalizedEmail = "TRUONG.PHONGBAN.A@COMPANY.VN",
                    EmailConfirmed = true,
                    PasswordHash = hashedPassword,
                    FirstName = "Lê Văn",
                    LastName = "Đức",
                    Avatar = "https://via.placeholder.com/150/3.jpg",
                    Dob = new DateTime(1978, 11, 8),
                    Gender = true,
                    Status = 1,
                    OrganizationId = 1,
                    DeptId = 1,
                    RoleId = 3,
                    PhoneNumber = "0901234569",
                    PhoneNumberConfirmed = true,
                    CreatedDate = createdDate,
                    ModifiedDate = createdDate,
                    CreatedBy = 1,
                    ModifiedBy = 1,
                    IsDeleted = false,
                    DeleteAt = null,
                    SecurityStamp = Guid.NewGuid().ToString(),
                    ConcurrencyStamp = Guid.NewGuid().ToString()
                },
                // Dept_leader (Role ID: 3) - Department B (Org 1)
                new AppUser
                {
                    Id = 4,
                    UserName = "truong.phongban.b",
                    NormalizedUserName = "TRUONG.PHONGBAN.B",
                    Email = "truong.phongban.b@company.vn",
                    NormalizedEmail = "TRUONG.PHONGBAN.B@COMPANY.VN",
                    EmailConfirmed = true,
                    PasswordHash = hashedPassword,
                    FirstName = "Phạm Thị",
                    LastName = "Lan",
                    Avatar = "https://via.placeholder.com/150/4.jpg",
                    Dob = new DateTime(1982, 4, 12),
                    Gender = false,
                    Status = 1,
                    OrganizationId = 1,
                    DeptId = 2,
                    RoleId = 3,
                    PhoneNumber = "0901234570",
                    PhoneNumberConfirmed = true,
                    CreatedDate = createdDate,
                    ModifiedDate = createdDate,
                    CreatedBy = 1,
                    ModifiedBy = 1,
                    IsDeleted = false,
                    DeleteAt = null,
                    SecurityStamp = Guid.NewGuid().ToString(),
                    ConcurrencyStamp = Guid.NewGuid().ToString()
                },
                // Dept_leader (Role ID: 3) - Department C (Org 2)
                new AppUser
                {
                    Id = 5,
                    UserName = "truong.phongban.c",
                    NormalizedUserName = "TRUONG.PHONGBAN.C",
                    Email = "truong.phongban.c@company.vn",
                    NormalizedEmail = "TRUONG.PHONGBAN.C@COMPANY.VN",
                    EmailConfirmed = true,
                    PasswordHash = hashedPassword,
                    FirstName = "Hoàng Văn",
                    LastName = "Tùng",
                    Avatar = "https://via.placeholder.com/150/5.jpg",
                    Dob = new DateTime(1985, 9, 18),
                    Gender = true,
                    Status = 1,
                    OrganizationId = 2,
                    DeptId = 3,
                    RoleId = 3,
                    PhoneNumber = "0901234571",
                    PhoneNumberConfirmed = true,
                    CreatedDate = createdDate,
                    ModifiedDate = createdDate,
                    CreatedBy = 1,
                    ModifiedBy = 1,
                    IsDeleted = false,
                    DeleteAt = null,
                    SecurityStamp = Guid.NewGuid().ToString(),
                    ConcurrencyStamp = Guid.NewGuid().ToString()
                },

                // Doc_handler (Role ID: 6) - Department A (Org 1)
                new AppUser
                {
                    Id = 6,
                    UserName = "chuyenvien.a1",
                    NormalizedUserName = "CHUYENVIEN.A1",
                    Email = "chuyenvien.a1@company.vn",
                    NormalizedEmail = "CHUYENVIEN.A1@COMPANY.VN",
                    EmailConfirmed = true,
                    PasswordHash = hashedPassword,
                    FirstName = "Ngô Văn",
                    LastName = "Thành",
                    Avatar = "https://via.placeholder.com/150/6.jpg",
                    Dob = new DateTime(1992, 8, 7),
                    Gender = true,
                    Status = 1,
                    OrganizationId = 1,
                    DeptId = 1,
                    RoleId = 6,
                    PhoneNumber = "0901234572",
                    PhoneNumberConfirmed = true,
                    CreatedDate = createdDate,
                    ModifiedDate = createdDate,
                    CreatedBy = 1,
                    ModifiedBy = 1,
                    IsDeleted = false,
                    DeleteAt = null,
                    SecurityStamp = Guid.NewGuid().ToString(),
                    ConcurrencyStamp = Guid.NewGuid().ToString()
                },
                new AppUser
                {
                    Id = 7,
                    UserName = "chuyenvien.a2",
                    NormalizedUserName = "CHUYENVIEN.A2",
                    Email = "chuyenvien.a2@company.vn",
                    NormalizedEmail = "CHUYENVIEN.A2@COMPANY.VN",
                    EmailConfirmed = true,
                    PasswordHash = hashedPassword,
                    FirstName = "Đinh Thị",
                    LastName = "Linh",
                    Avatar = "https://via.placeholder.com/150/7.jpg",
                    Dob = new DateTime(1993, 10, 30),
                    Gender = false,
                    Status = 1,
                    OrganizationId = 1,
                    DeptId = 1,
                    RoleId = 6,
                    PhoneNumber = "0901234573",
                    PhoneNumberConfirmed = true,
                    CreatedDate = createdDate,
                    ModifiedDate = createdDate,
                    CreatedBy = 1,
                    ModifiedBy = 1,
                    IsDeleted = false,
                    DeleteAt = null,
                    SecurityStamp = Guid.NewGuid().ToString(),
                    ConcurrencyStamp = Guid.NewGuid().ToString()
                },
                new AppUser
                {
                    Id = 8,
                    UserName = "chuyenvien.a3",
                    NormalizedUserName = "CHUYENVIEN.A3",
                    Email = "chuyenvien.a3@company.vn",
                    NormalizedEmail = "CHUYENVIEN.A3@COMPANY.VN",
                    EmailConfirmed = true,
                    PasswordHash = hashedPassword,
                    FirstName = "Lê Văn",
                    LastName = "Quang",
                    Avatar = "https://via.placeholder.com/150/8.jpg",
                    Dob = new DateTime(1991, 5, 16),
                    Gender = true,
                    Status = 1,
                    OrganizationId = 1,
                    DeptId = 1,
                    RoleId = 6,
                    PhoneNumber = "0901234574",
                    PhoneNumberConfirmed = true,
                    CreatedDate = createdDate,
                    ModifiedDate = createdDate,
                    CreatedBy = 1,
                    ModifiedBy = 1,
                    IsDeleted = false,
                    DeleteAt = null,
                    SecurityStamp = Guid.NewGuid().ToString(),
                    ConcurrencyStamp = Guid.NewGuid().ToString()
                },
                // Doc_handler (Role ID: 6) - Department B (Org 1)
                new AppUser
                {
                    Id = 9,
                    UserName = "chuyenvien.b1",
                    NormalizedUserName = "CHUYENVIEN.B1",
                    Email = "chuyenvien.b1@company.vn",
                    NormalizedEmail = "CHUYENVIEN.B1@COMPANY.VN",
                    EmailConfirmed = true,
                    PasswordHash = hashedPassword,
                    FirstName = "Cao Thị",
                    LastName = "Hương",
                    Avatar = "https://via.placeholder.com/150/9.jpg",
                    Dob = new DateTime(1994, 1, 9),
                    Gender = false,
                    Status = 1,
                    OrganizationId = 1,
                    DeptId = 2,
                    RoleId = 6,
                    PhoneNumber = "0901234575",
                    PhoneNumberConfirmed = true,
                    CreatedDate = createdDate,
                    ModifiedDate = createdDate,
                    CreatedBy = 1,
                    ModifiedBy = 1,
                    IsDeleted = false,
                    DeleteAt = null,
                    SecurityStamp = Guid.NewGuid().ToString(),
                    ConcurrencyStamp = Guid.NewGuid().ToString()
                },
                new AppUser
                {
                    Id = 10,
                    UserName = "chuyenvien.b2",
                    NormalizedUserName = "CHUYENVIEN.B2",
                    Email = "chuyenvien.b2@company.vn",
                    NormalizedEmail = "CHUYENVIEN.B2@COMPANY.VN",
                    EmailConfirmed = true,
                    PasswordHash = hashedPassword,
                    FirstName = "Tô Văn",
                    LastName = "Bình",
                    Avatar = "https://via.placeholder.com/150/10.jpg",
                    Dob = new DateTime(1989, 7, 28),
                    Gender = true,
                    Status = 1,
                    OrganizationId = 1,
                    DeptId = 2,
                    RoleId = 6,
                    PhoneNumber = "0901234576",
                    PhoneNumberConfirmed = true,
                    CreatedDate = createdDate,
                    ModifiedDate = createdDate,
                    CreatedBy = 1,
                    ModifiedBy = 1,
                    IsDeleted = false,
                    DeleteAt = null,
                    SecurityStamp = Guid.NewGuid().ToString(),
                    ConcurrencyStamp = Guid.NewGuid().ToString()
                },
                new AppUser
                {
                    Id = 11,
                    UserName = "chuyenvien.b3",
                    NormalizedUserName = "CHUYENVIEN.B3",
                    Email = "chuyenvien.b3@company.vn",
                    NormalizedEmail = "CHUYENVIEN.B3@COMPANY.VN",
                    EmailConfirmed = true,
                    PasswordHash = hashedPassword,
                    FirstName = "Dương Thị",
                    LastName = "Thu",
                    Avatar = "https://via.placeholder.com/150/11.jpg",
                    Dob = new DateTime(1986, 3, 11),
                    Gender = false,
                    Status = 1,
                    OrganizationId = 1,
                    DeptId = 2,
                    RoleId = 6,
                    PhoneNumber = "0901234577",
                    PhoneNumberConfirmed = true,
                    CreatedDate = createdDate,
                    ModifiedDate = createdDate,
                    CreatedBy = 1,
                    ModifiedBy = 1,
                    IsDeleted = false,
                    DeleteAt = null,
                    SecurityStamp = Guid.NewGuid().ToString(),
                    ConcurrencyStamp = Guid.NewGuid().ToString()
                },
                // Doc_handler (Role ID: 6) - Department C (Org 2)
                new AppUser
                {
                    Id = 12,
                    UserName = "chuyenvien.c1",
                    NormalizedUserName = "CHUYENVIEN.C1",
                    Email = "chuyenvien.c1@company.vn",
                    NormalizedEmail = "CHUYENVIEN.C1@COMPANY.VN",
                    EmailConfirmed = true,
                    PasswordHash = hashedPassword,
                    FirstName = "Nguyễn Văn",
                    LastName = "An",
                    Avatar = "https://via.placeholder.com/150/12.jpg",
                    Dob = new DateTime(1990, 4, 20),
                    Gender = true,
                    Status = 1,
                    OrganizationId = 2,
                    DeptId = 3,
                    RoleId = 6,
                    PhoneNumber = "0901234578",
                    PhoneNumberConfirmed = true,
                    CreatedDate = createdDate,
                    ModifiedDate = createdDate,
                    CreatedBy = 1,
                    ModifiedBy = 1,
                    IsDeleted = false,
                    DeleteAt = null,
                    SecurityStamp = Guid.NewGuid().ToString(),
                    ConcurrencyStamp = Guid.NewGuid().ToString()
                },
                new AppUser
                {
                    Id = 13,
                    UserName = "chuyenvien.c2",
                    NormalizedUserName = "CHUYENVIEN.C2",
                    Email = "chuyenvien.c2@company.vn",
                    NormalizedEmail = "CHUYENVIEN.C2@COMPANY.VN",
                    EmailConfirmed = true,
                    PasswordHash = hashedPassword,
                    FirstName = "Trần Thị",
                    LastName = "Bình",
                    Avatar = "https://via.placeholder.com/150/13.jpg",
                    Dob = new DateTime(1995, 11, 5),
                    Gender = false,
                    Status = 1,
                    OrganizationId = 2,
                    DeptId = 3,
                    RoleId = 6,
                    PhoneNumber = "0901234579",
                    PhoneNumberConfirmed = true,
                    CreatedDate = createdDate,
                    ModifiedDate = createdDate,
                    CreatedBy = 1,
                    ModifiedBy = 1,
                    IsDeleted = false,
                    DeleteAt = null,
                    SecurityStamp = Guid.NewGuid().ToString(),
                    ConcurrencyStamp = Guid.NewGuid().ToString()
                },

                // Doc_officer (Role ID: 7) - Organization 1
                new AppUser
                {
                    Id = 14,
                    UserName = "vanthu.org1",
                    NormalizedUserName = "VANTHU.ORG1",
                    Email = "vanthu.org1@company.vn",
                    NormalizedEmail = "VANTHU.ORG1@COMPANY.VN",
                    EmailConfirmed = true,
                    PasswordHash = hashedPassword,
                    FirstName = "Lý Văn",
                    LastName = "Hùng",
                    Avatar = "https://via.placeholder.com/150/14.jpg",
                    Dob = new DateTime(1988, 2, 22),
                    Gender = true,
                    Status = 1,
                    OrganizationId = 1,
                    DeptId = 1, // Đã sửa: Gán vào Department A của Organization 1 (DeptId 3 không thuộc Org 1)
                    RoleId = 7,
                    PhoneNumber = "0901234580",
                    PhoneNumberConfirmed = true,
                    CreatedDate = createdDate,
                    ModifiedDate = createdDate,
                    CreatedBy = 1,
                    ModifiedBy = 1,
                    IsDeleted = false,
                    DeleteAt = null,
                    SecurityStamp = Guid.NewGuid().ToString(),
                    ConcurrencyStamp = Guid.NewGuid().ToString()
                },
                new AppUser
                {
                    Id = 15,
                    UserName = "vanthu.org1.2",
                    NormalizedUserName = "VANTHU.ORG1.2",
                    Email = "vanthu.org1.2@company.vn",
                    NormalizedEmail = "VANTHU.ORG1.2@COMPANY.VN",
                    EmailConfirmed = true,
                    PasswordHash = hashedPassword,
                    FirstName = "Nguyễn Thị",
                    LastName = "Ngọc",
                    Avatar = "https://via.placeholder.com/150/15.jpg",
                    Dob = new DateTime(1991, 7, 10),
                    Gender = false,
                    Status = 1,
                    OrganizationId = 1,
                    DeptId = 2,
                    RoleId = 7,
                    PhoneNumber = "0901234581",
                    PhoneNumberConfirmed = true,
                    CreatedDate = createdDate,
                    ModifiedDate = createdDate,
                    CreatedBy = 1,
                    ModifiedBy = 1,
                    IsDeleted = false,
                    DeleteAt = null,
                    SecurityStamp = Guid.NewGuid().ToString(),
                    ConcurrencyStamp = Guid.NewGuid().ToString()
                },
                // Doc_officer (Role ID: 7) - Organization 2
                new AppUser
                {
                    Id = 16,
                    UserName = "vanthu.org2",
                    NormalizedUserName = "VANTHU.ORG2",
                    Email = "vanthu.org2@company.vn",
                    NormalizedEmail = "VANTHU.ORG2@COMPANY.VN",
                    EmailConfirmed = true,
                    PasswordHash = hashedPassword,
                    FirstName = "Phạm Văn",
                    LastName = "Đạt",
                    Avatar = "https://via.placeholder.com/150/16.jpg",
                    Dob = new DateTime(1987, 9, 1),
                    Gender = true,
                    Status = 1,
                    OrganizationId = 2,
                    DeptId = 3, // Đã sửa: Gán vào Department C của Organization 2 (DeptId 1 không thuộc Org 2)
                    RoleId = 7,
                    PhoneNumber = "0901234582",
                    PhoneNumberConfirmed = true,
                    CreatedDate = createdDate,
                    ModifiedDate = createdDate,
                    CreatedBy = 1,
                    ModifiedBy = 1,
                    IsDeleted = false,
                    DeleteAt = null,
                    SecurityStamp = Guid.NewGuid().ToString(),
                    ConcurrencyStamp = Guid.NewGuid().ToString()
                },
                new AppUser
                {
                    Id = 17,
                    UserName = "vanthu.org2.2",
                    NormalizedUserName = "VANTHU.ORG2.2",
                    Email = "vanthu.org2.2@company.vn",
                    NormalizedEmail = "VANTHU.ORG2.2@COMPANY.VN",
                    EmailConfirmed = true,
                    PasswordHash = hashedPassword,
                    FirstName = "Vũ Thị",
                    LastName = "Thanh",
                    Avatar = "https://via.placeholder.com/150/18.jpg",
                    Dob = new DateTime(1993, 3, 19),
                    Gender = false,
                    Status = 1,
                    OrganizationId = 2,
                    DeptId = 3, // Đã sửa: Gán vào Department C của Organization 2 (DeptId 4 không tồn tại)
                    RoleId = 7,
                    PhoneNumber = "0901234583",
                    PhoneNumberConfirmed = true,
                    CreatedDate = createdDate,
                    ModifiedDate = createdDate,
                    CreatedBy = 1,
                    ModifiedBy = 1,
                    IsDeleted = false,
                    DeleteAt = null,
                    SecurityStamp = Guid.NewGuid().ToString(),
                    ConcurrencyStamp = Guid.NewGuid().ToString()
                }
            );
        }

        private static void SeedDocuments(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Document>().HasData(
                new Document
                {
                    Id = 1,
                    Summary = "Document A",
                    Urgency = UrgencyLevel.Normal,
                    Security = SecurityLevel.Normal,
                    Type = DocumentType.IncommingDocument,
                    ProcessingEndDate = DateTime.Now.AddDays(7),
                    ProcessingContent = "ProcessingContent Demo 1",
                    SymbolNumber = "DOC-001",
                    CategoryId = 1,
                    DeptId = 1,
                    OrganizationId = 1,
                    CreatedBy = 7
                },
                new Document
                {
                    Id = 2,
                    Summary = "Document B",
                    Urgency = UrgencyLevel.Fast,
                    Security = SecurityLevel.Confidential,
                    Type = DocumentType.OutgoingDocument,
                    ProcessingContent = "ProcessingContent Demo 2",
                    ProcessingEndDate = DateTime.Now.AddDays(3),
                    SymbolNumber = "DOC-002",
                    CategoryId = 2,
                    DeptId = 1,
                    OrganizationId = 1,
                    CreatedBy = 7
                }
            );
        }




        private static void SeedComponentReferenceTemplate(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ComponentReferenceTemplate>().HasData(
                new ComponentReferenceTemplate { Id = 1, Element = "Số thứ tự", Acronym = "[stt]" },
                new ComponentReferenceTemplate { Id = 2, Element = "Hình thức văn bản", Acronym = "[hinhthucvanban]" },
                new ComponentReferenceTemplate { Id = 3, Element = "Đơn vị", Acronym = "[donvi]" },
                new ComponentReferenceTemplate { Id = 4, Element = "Năm", Acronym = "[nam]" }
            );
        }




        public static void SeedEmailTemplates(ModelBuilder modelBuilder)
        {
            var now = DateTimeOffset.UtcNow;
            var systemUserId = 1; // Giả định ID của người dùng hệ thống hoặc admin

            // JSON cho template lời mời liên kết tổ chức
            var orgInvitationEmailJson = @"
            {
              ""keyword"": ""ORG_INVITATION_EMAIL"",
              ""name"": ""Email Lời mời Liên kết Tổ chức"",
              ""description"": ""Template email gửi khi một tổ chức gửi lời mời liên kết đến tổ chức khác, với branding của DMS."",
              ""subject"": ""Lời mời liên kết từ tổ chức {{SenderOrganizationName}} - DMS"",
              ""toList"": ""{{RecipientEmail}}"",
              ""ccList"": """",
              ""bccList"": """",
              ""msgBody"": ""<div style=\""font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; line-height: 1.6; color: #333333; background-color: #f4f4f4; padding: 20px;\"">\n  <div style=\""max-width: 600px; margin: 20px auto; background-color: #ffffff; border-radius: 8px; box-shadow: 0 0 15px rgba(0,0,0,0.05); overflow: hidden;\"">\n    <!-- Header -->\n    <div style=\""background-color: #007bff; color: #ffffff; padding: 25px 20px; text-align: center; border-top-left-radius: 8px; border-top-right-radius: 8px;\"">\n      <h1 style=\""margin: 0; font-size: 32px; font-weight: bold;\"">DMS</h1>\n      <p style=\""margin: 5px 0 0; font-size: 15px; opacity: 0.9;\"">Giải pháp quản lý doanh nghiệp toàn diện</p>\n    </div>\n\n    <!-- Body Content -->\n    <div style=\""padding: 30px;\"">\n      <h2 style=\""color: #007bff; margin-top: 0; font-size: 24px;\"">Lời mời liên kết tổ chức</h2>\n      <p style=\""font-size: 16px;\"">Kính gửi Quý đối tác,</p>\n      <p style=\""font-size: 16px;\"">Tổ chức <strong>{{SenderOrganizationName}}</strong> đã gửi lời mời liên kết đến tổ chức <strong>{{ReceiverOrganizationName}}</strong> thông qua hệ thống của DMS.</p>\n      \n      <div style=\""background-color: #f9f9f9; border-left: 4px solid #007bff; padding: 15px; margin: 25px 0; border-radius: 4px;\"">\n        <p style=\""margin: 0 0 10px; font-size: 15px;\""><strong>Thông tin chi tiết lời mời:</strong></p>\n        <ul style=\""list-style: none; padding: 0; margin: 0; font-size: 15px;\"">\n          <li style=\""margin-bottom: 8px;\""><strong>Người gửi:</strong> {{SenderUserName}} ({{SenderUserEmail}})</li>\n          <li style=\""margin-bottom: 8px;\""><strong>Thời gian gửi:</strong> {{InvitationDate}}</li>\n          <li><strong>Hết hạn:</strong> {{ExpiryDate}}</li>\n        </ul>\n      </div>\n\n      {{MessageSection}}\n\n      <p style=\""margin-top: 25px; font-size: 16px;\"">Để xem chi tiết và phản hồi lời mời, vui lòng click vào nút dưới đây:</p>\n      <p style=\""text-align: center; margin-top: 35px; margin-bottom: 35px;\"">\n        <a href='{{\'\'}}InvitationUrl{{\'\'}}' style=\""background-color: #007bff; color: white; padding: 18px 35px; text-decoration: none; border-radius: 6px; font-size: 19px; font-weight: bold; display: inline-block; box-shadow: 0 4px 8px rgba(0,123,255,0.2); transition: background-color 0.3s ease;\"">Xem lời mời</a>\n      </p>\n\n      <p style=\""font-size: 13px; color: #666666; text-align: center;\"">\n        <em>Lưu ý: Liên kết này chỉ có hiệu lực trong <strong>{{ExpiryDurationValue}}</strong> và chỉ có thể được sử dụng một lần.</em>\n      </p>\n    </div>\n\n    <!-- Footer -->\n    <div style=\""background-color: #f0f0f0; padding: 20px; text-align: center; font-size: 12px; color: #777777; border-bottom-left-radius: 8px; border-bottom-right-radius: 8px; border-top: 1px solid #e0e0e0;\"">\n      <p style=\""margin: 0;\"">&copy; 2025 DMS. All rights reserved.</p>\n      <p style=\""margin: 5px 0 0;\"">Giải pháp Quản lý Doanh nghiệp Toàn diện</p>\n      <p style=\""margin: 0;\"">Liên hệ hỗ trợ: <a href=\""mailto:[email_ho_tro_DMS]\"" style=\""color: #007bff; text-decoration: none;\"">[email_ho_tro_DMS]</a></p>\n    </div>\n  </div>\n</div>"",
              ""isHtml"": true,
              ""retry"": true,
              ""availablePlaceholders"": [
                {
                  ""key"": ""SenderOrganizationName"",
                  ""description"": ""Tên tổ chức gửi lời mời"",
                  ""sampleValue"": ""Tổ chức A"",
                  ""isRequired"": true
                },
                {
                  ""key"": ""ReceiverOrganizationName"",
                  ""description"": ""Tên tổ chức nhận lời mời"",
                  ""sampleValue"": ""Tổ chức B"",
                  ""isRequired"": true
                },
                {
                  ""key"": ""SenderUserName"",
                  ""description"": ""Tên người dùng gửi lời mời"",
                  ""sampleValue"": ""Nguyễn Văn A"",
                  ""isRequired"": true
                },
                {
                  ""key"": ""SenderUserEmail"",
                  ""description"": ""Email người dùng gửi lời mời"",
                  ""sampleValue"": ""nguyenvana@example.com"",
                  ""isRequired"": true
                },
                {
                  ""key"": ""InvitationDate"",
                  ""description"": ""Ngày gửi lời mời (định dạng dd/MM/yyyy HH:mm)"",
                  ""sampleValue"": ""01/01/2025 10:00"",
                  ""isRequired"": true
                },
                {
                  ""key"": ""ExpiryDate"",
                  ""description"": ""Ngày hết hạn của lời mời (định dạng dd/MM/yyyy HH:mm)"",
                  ""sampleValue"": ""02/01/2025 10:00"",
                  ""isRequired"": true
                },
                {
                  ""key"": ""MessageSection"",
                  ""description"": ""Phần HTML chứa lời nhắn (có thể rỗng nếu không có lời nhắn)"",
                  ""sampleValue"": ""<p style=\""font-size: 16px;\""><strong>Lời nhắn từ người gửi:</strong> Đây là lời nhắn cá nhân từ tổ chức gửi lời mời.</p>"",
                  ""isRequired"": false
                },
                {
                  ""key"": ""InvitationUrl"",
                  ""description"": ""Đường dẫn URL để xem và phản hồi lời mời"",
                  ""sampleValue"": ""https://your-app.com/invitations/123?token=xyz"",
                  ""isRequired"": true
                },
                {
                  ""key"": ""RecipientEmail"",
                  ""description"": ""Email của người nhận (dùng trong ToList của template, sẽ bị ghi đè bởi OverrideToList)"",
                  ""sampleValue"": ""recipient@example.com"",
                  ""isRequired"": true
                },
                {
                  ""key"": ""ExpiryDurationValue"",
                  ""description"": ""Thời gian hiệu lực của liên kết (ví dụ: '1 ngày', '24 giờ', '72 giờ')"",
                  ""sampleValue"": ""1 ngày"",
                  ""isRequired"": true
                }
              ]
            }";

            // JSON cho template phản hồi lời mời liên kết
            var orgInvitationResponseEmailJson = @"
            {
              ""keyword"": ""ORG_INVITATION_RESPONSE_EMAIL"",
              ""name"": ""Email Phản hồi Lời mời Liên kết"",
              ""description"": ""Template email gửi khi một tổ chức phản hồi (chấp nhận/từ chối) lời mời liên kết, với branding của DMS."",
              ""subject"": ""Phản hồi lời mời liên kết từ {{ReceiverOrganizationName}} - DMS"",
              ""toList"": ""{{SenderEmail}}"",
              ""ccList"": """",
              ""bccList"": """",
              ""msgBody"": ""<div style=\""font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; line-height: 1.6; color: #333333; background-color: #f4f4f4; padding: 20px;\"">\n  <div style=\""max-width: 600px; margin: 20px auto; background-color: #ffffff; border-radius: 8px; box-shadow: 0 0 15px rgba(0,0,0,0.05); overflow: hidden;\"">\n    <!-- Header -->\n    <div style=\""background-color: #007bff; color: #ffffff; padding: 25px 20px; text-align: center; border-top-left-radius: 8px; border-top-right-radius: 8px;\"">\n      <h1 style=\""margin: 0; font-size: 32px; font-weight: bold;\"">DMS</h1>\n      <p style=\""margin: 5px 0 0; font-size: 15px; opacity: 0.9;\"">Giải pháp quản lý doanh nghiệp toàn diện</p>\n    </div>\n\n    <!-- Body Content -->\n    <div style=\""padding: 30px;\"">\n      <h2 style=\""color: #007bff; margin-top: 0; font-size: 24px;\"">Thông báo phản hồi lời mời liên kết</h2>\n      <p style=\""font-size: 16px;\"">Kính gửi Quý đối tác,</p>\n      <p style=\""font-size: 16px;\"">Chúng tôi xin thông báo rằng tổ chức <strong>{{ReceiverOrganizationName}}</strong> đã <strong>{{ActionText}}</strong> lời mời liên kết của bạn trên hệ thống DMS.</p>\n      \n      <div style=\""background-color: #f9f9f9; border-left: 4px solid #007bff; padding: 15px; margin: 25px 0; border-radius: 4px;\"">\n        <p style=\""margin: 0 0 10px; font-size: 15px;\""><strong>Chi tiết phản hồi:</strong></p>\n        <ul style=\""list-style: none; padding: 0; margin: 0; font-size: 15px;\"">\n          <li style=\""margin-bottom: 8px;\""><strong>Người phản hồi:</strong> {{ResponderUserName}} ({{ResponderUserEmail}})</li>\n          <li><strong>Thời gian phản hồi:</strong> {{ResponseDate}}</li>\n        </ul>\n      </div>\n\n      <div style=\""margin-top: 25px; padding: 15px; border-radius: 6px; background-color: #e6f7ff; border: 1px solid #91d5ff;\"">\n        {{StatusMessage}}\n      </div>\n\n      <p style=\""margin-top: 25px; font-size: 16px;\"">Để xem lại trạng thái liên kết hoặc quản lý các lời mời, vui lòng truy cập hệ thống DMS của bạn.</p>\n      <p style=\""text-align: center; margin-top: 35px; margin-bottom: 35px;\"">\n        <a href='[LINK_TO_DMS_DASHBOARD]' style=\""background-color: #007bff; color: white; padding: 18px 35px; text-decoration: none; border-radius: 6px; font-size: 19px; font-weight: bold; display: inline-block; box-shadow: 0 4px 8px rgba(0,123,255,0.2); transition: background-color 0.3s ease;\"">Truy cập DMS</a>\n      </p>\n    </div>\n\n    <!-- Footer -->\n    <div style=\""background-color: #f0f0f0; padding: 20px; text-align: center; font-size: 12px; color: #777777; border-bottom-left-radius: 8px; border-bottom-right-radius: 8px; border-top: 1px solid #e0e0e0;\"">\n      <p style=\""margin: 0;\"">&copy; 2025 DMS. All rights reserved.</p>\n      <p style=\""margin: 5px 0 0;\"">Giải pháp Quản lý Doanh nghiệp Toàn diện</p>\n      <p style=\""margin: 0;\"">Liên hệ hỗ trợ: <a href=\""mailto:[email_ho_tro_DMS]\"" style=\""color: #007bff; text-decoration: none;\"">[email_ho_tro_DMS]</a></p>\n    </div>\n  </div>\n</div>"",
              ""isHtml"": true,
              ""retry"": true,
              ""availablePlaceholders"": [
                {
                  ""key"": ""ReceiverOrganizationName"",
                  ""description"": ""Tên tổ chức đã phản hồi lời mời"",
                  ""sampleValue"": ""Tổ chức B"",
                  ""isRequired"": true
                },
                {
                  ""key"": ""ActionText"",
                  ""description"": ""Hành động phản hồi (chấp nhận/từ chối)"",
                  ""sampleValue"": ""chấp nhận"",
                  ""isRequired"": true
                },
                {
                  ""key"": ""ResponderUserName"",
                  ""description"": ""Tên người dùng đã phản hồi lời mời"",
                  ""sampleValue"": ""Trần Thị C"",
                  ""isRequired"": true
                },
                {
                  ""key"": ""ResponderUserEmail"",
                  ""description"": ""Email người dùng đã phản hồi lời mời"",
                  ""sampleValue"": ""tranthic@example.com"",
                  ""isRequired"": true
                },
                {
                  ""key"": ""ResponseDate"",
                  ""description"": ""Thời gian phản hồi (định dạng dd/MM/yyyy HH:mm)"",
                  ""sampleValue"": ""02/01/2025 11:30"",
                  ""isRequired"": true
                },
                {
                  ""key"": ""StatusMessage"",
                  ""description"": ""Phần HTML thông báo trạng thái (chấp nhận/từ chối), ví dụ: '<p style=\""color: green;\"">🎉 Chúc mừng! Hai tổ chức đã được liên kết thành công.</p>' hoặc '<p style=\""color: red;\"">💔 Tiếc rằng lời mời của bạn đã bị từ chối.</p>'"",
                  ""sampleValue"": ""<p style='color: green; font-weight: bold; font-size: 17px;'>🎉 Chúc mừng! Hai tổ chức đã được liên kết thành công.</p>"",
                  ""isRequired"": true
                },
                {
                  ""key"": ""SenderEmail"",
                  ""description"": ""Email của người gửi lời mời ban đầu (dùng trong ToList của template, sẽ bị ghi đè bởi OverrideToList)"",
                  ""sampleValue"": ""sender@example.com"",
                  ""isRequired"": true
                }
              ]
            }";
        }


        private static void SeedTrackingBooks(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TrackingBook>().HasData(
                new TrackingBook
                {
                    Id = 1,
                    Name = "Sổ công văn đến năm 2025",
                    Status = TrackingBookStatus.Active,        // Enum → sẽ được convert sang int
                    Type = TrackingBookType.IncomingTrackingBook,          // Enum → sẽ được convert sang int
                    StartNumber = 1,
                    DisplayOrderNumber = 1,
                    ResetBook = false,
                    StartDate = new DateTime(2025, 1, 1),
                    EndDate = new DateTime(2025, 12, 31),
                    OrganizationId = 1,                        // 🟡 Đảm bảo Org ID = 1 tồn tại trong seed
                    CreatedDate = DateTime.UtcNow,
                    ModifiedDate = DateTime.UtcNow,
                    CreatedBy = 1,
                    ModifiedBy = 1,
                    IsDeleted = false
                }
            );
        }

    }
}
