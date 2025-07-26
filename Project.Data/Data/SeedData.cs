using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
            SeedDocumentStatuses(modelBuilder);
            SeedFileUploads(modelBuilder);


            
        }


        public static void SeedRoles(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AppRole>().HasData(
                new AppRole { Id = 1, Name = "Org_leader", DisplayName = "Trưởng đơn vị", Description = "Trưởng đơn vị" },
                new AppRole { Id = 2, Name = "Sub_org_leader", DisplayName = "Phó trưởng đơn vị", Description = "Phó trưởng đơn vị" },
                new AppRole { Id = 3, Name = "Dept_leader", DisplayName = "Trưởng phòng ban", Description = "Trưởng phòng ban" },
                new AppRole { Id = 4, Name = "Sub_dept_leader", DisplayName = "Phó phòng ban", Description = "Phó phòng ban" },
                new AppRole { Id = 5, Name = "Team_leader", DisplayName = "Tổ trưởng", Description = "Tổ trưởng" },
                new AppRole { Id = 6, Name = "Doc_handler", DisplayName = "Chuyên viên", Description = "Chuyên viên" },
                new AppRole { Id = 7, Name = "Doc_officer", DisplayName = "Văn thư", Description = "Văn thư" },
                new AppRole { Id = 8, Name = "Admin_org", DisplayName = "Admin đơn vị", Description = "Admin đơn vị" }
            );
        }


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
                new RolePermission { Id = 1, RoleId = 1, RoleName = "Org_leader", PermissionId = 1, PermissionName = "CREATE_DOCUMENT" },
                new RolePermission { Id = 2, RoleId = 1, RoleName = "Org_leader", PermissionId = 2, PermissionName = "VIEW_DOCUMENT" },
                new RolePermission { Id = 3, RoleId = 1, RoleName = "Org_leader", PermissionId = 3, PermissionName = "EDIT_DOCUMENT" },
                new RolePermission { Id = 4, RoleId = 1, RoleName = "Org_leader", PermissionId = 4, PermissionName = "DELETE_DOCUMENT" },
                new RolePermission { Id = 5, RoleId = 1, RoleName = "Org_leader", PermissionId = 5, PermissionName = "SUBMIT_DOCUMENT" },
                new RolePermission { Id = 6, RoleId = 1, RoleName = "Org_leader", PermissionId = 6, PermissionName = "PROCESS_DOCUMENT" },
                new RolePermission { Id = 7, RoleId = 1, RoleName = "Org_leader", PermissionId = 7, PermissionName = "SIGN_FINAL_DOCUMENT" },
                new RolePermission { Id = 8, RoleId = 1, RoleName = "Org_leader", PermissionId = 20, PermissionName = "DELEGATE_PROCESS" },
                new RolePermission { Id = 9, RoleId = 1, RoleName = "Org_leader", PermissionId = 21, PermissionName = "INVITE_ORGANIZATION" },
                new RolePermission { Id = 10, RoleId = 1, RoleName = "Org_leader", PermissionId = 22, PermissionName = "ACCEPT_INVITE" },

                // Sub_org_leader
                new RolePermission { Id = 11, RoleId = 2, RoleName = "Sub_org_leader", PermissionId = 1, PermissionName = "CREATE_DOCUMENT" },
                new RolePermission { Id = 12, RoleId = 2, RoleName = "Sub_org_leader", PermissionId = 2, PermissionName = "VIEW_DOCUMENT" },
                new RolePermission { Id = 13, RoleId = 2, RoleName = "Sub_org_leader", PermissionId = 3, PermissionName = "EDIT_DOCUMENT" },
                new RolePermission { Id = 14, RoleId = 2, RoleName = "Sub_org_leader", PermissionId = 4, PermissionName = "DELETE_DOCUMENT" },
                new RolePermission { Id = 15, RoleId = 2, RoleName = "Sub_org_leader", PermissionId = 5, PermissionName = "SUBMIT_DOCUMENT" },
                new RolePermission { Id = 16, RoleId = 2, RoleName = "Sub_org_leader", PermissionId = 6, PermissionName = "PROCESS_DOCUMENT" },

                // Dept_leader
                new RolePermission { Id = 17, RoleId = 3, RoleName = "Dept_leader", PermissionId = 1, PermissionName = "CREATE_DOCUMENT" },
                new RolePermission { Id = 18, RoleId = 3, RoleName = "Dept_leader", PermissionId = 2, PermissionName = "VIEW_DOCUMENT" },
                new RolePermission { Id = 19, RoleId = 3, RoleName = "Dept_leader", PermissionId = 3, PermissionName = "EDIT_DOCUMENT" },
                new RolePermission { Id = 20, RoleId = 3, RoleName = "Dept_leader", PermissionId = 4, PermissionName = "DELETE_DOCUMENT" },
                new RolePermission { Id = 21, RoleId = 3, RoleName = "Dept_leader", PermissionId = 5, PermissionName = "SUBMIT_DOCUMENT" },
                new RolePermission { Id = 22, RoleId = 3, RoleName = "Dept_leader", PermissionId = 6, PermissionName = "PROCESS_DOCUMENT" },
                new RolePermission { Id = 23, RoleId = 3, RoleName = "Dept_leader", PermissionId = 8, PermissionName = "SIGN_DOCUMENT" },

                // Sub_dept_leader
                new RolePermission { Id = 24, RoleId = 4, RoleName = "Sub_dept_leader", PermissionId = 1, PermissionName = "CREATE_DOCUMENT" },
                new RolePermission { Id = 25, RoleId = 4, RoleName = "Sub_dept_leader", PermissionId = 2, PermissionName = "VIEW_DOCUMENT" },
                new RolePermission { Id = 26, RoleId = 4, RoleName = "Sub_dept_leader", PermissionId = 3, PermissionName = "EDIT_DOCUMENT" },
                new RolePermission { Id = 27, RoleId = 4, RoleName = "Sub_dept_leader", PermissionId = 4, PermissionName = "DELETE_DOCUMENT" },
                new RolePermission { Id = 28, RoleId = 4, RoleName = "Sub_dept_leader", PermissionId = 5, PermissionName = "SUBMIT_DOCUMENT" },

                // Team_leader
                new RolePermission { Id = 29, RoleId = 5, RoleName = "Team_leader", PermissionId = 1, PermissionName = "CREATE_DOCUMENT" },
                new RolePermission { Id = 30, RoleId = 5, RoleName = "Team_leader", PermissionId = 2, PermissionName = "VIEW_DOCUMENT" },
                new RolePermission { Id = 31, RoleId = 5, RoleName = "Team_leader", PermissionId = 3, PermissionName = "EDIT_DOCUMENT" },
                new RolePermission { Id = 32, RoleId = 5, RoleName = "Team_leader", PermissionId = 4, PermissionName = "DELETE_DOCUMENT" },
                new RolePermission { Id = 33, RoleId = 5, RoleName = "Team_leader", PermissionId = 5, PermissionName = "SUBMIT_DOCUMENT" },

                // Doc_handler
                new RolePermission { Id = 34, RoleId = 6, RoleName = "Doc_handler", PermissionId = 1, PermissionName = "CREATE_DOCUMENT" },
                new RolePermission { Id = 35, RoleId = 6, RoleName = "Doc_handler", PermissionId = 2, PermissionName = "VIEW_DOCUMENT" },
                new RolePermission { Id = 36, RoleId = 6, RoleName = "Doc_handler", PermissionId = 3, PermissionName = "EDIT_DOCUMENT" },
                new RolePermission { Id = 37, RoleId = 6, RoleName = "Doc_handler", PermissionId = 4, PermissionName = "DELETE_DOCUMENT" },
                new RolePermission { Id = 38, RoleId = 6, RoleName = "Doc_handler", PermissionId = 5, PermissionName = "SUBMIT_DOCUMENT" },

                // Doc_officer
                new RolePermission { Id = 39, RoleId = 7, RoleName = "Doc_officer", PermissionId = 9, PermissionName = "PUBLISH_DOCUMENT" },
                new RolePermission { Id = 40, RoleId = 7, RoleName = "Doc_officer", PermissionId = 10, PermissionName = "CREATE_DOC_BOOK" },
                new RolePermission { Id = 41, RoleId = 7, RoleName = "Doc_officer", PermissionId = 11, PermissionName = "VIEW_DOC_BOOK" },
                new RolePermission { Id = 42, RoleId = 7, RoleName = "Doc_officer", PermissionId = 12, PermissionName = "EDIT_DOC_BOOK" },
                new RolePermission { Id = 43, RoleId = 7, RoleName = "Doc_officer", PermissionId = 14, PermissionName = "WRITE_DOC_BOOK" }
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
                    ParentCategoryId = 1,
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
            modelBuilder.Entity<AppUser>().HasData(
                new AppUser
                {
                    Id = 1,
                    UserName = "org_leader",
                    Email = "org_leader@example.com",
                    FirstName = "Org",
                    LastName = "Leader",
                    Avatar = "avatar_1.jpg",
                    Dob = new DateTime(1980, 1, 1),
                    Gender = true,
                    Status = 1,
                    OrganizationId = 1,
                    DeptId = 1,
                    RoleId = 1
                },
                new AppUser
                {
                    Id = 2,
                    UserName = "sub_org_leader",
                    Email = "sub_org_leader@example.com",
                    FirstName = "Sub Org",
                    LastName = "Leader",
                    Avatar = "avatar_2.jpg",
                    Dob = new DateTime(1985, 5, 15),
                    Gender = true,
                    Status = 1,
                    OrganizationId = 1,
                    DeptId = 1,
                    RoleId = 2
                },
                new AppUser
                {
                    Id = 3,
                    UserName = "dept_leader",
                    Email = "dept_leader@example.com",
                    FirstName = "Dept",
                    LastName = "Leader",
                    Avatar = "avatar_3.jpg",
                    Dob = new DateTime(1982, 9, 30),
                    Gender = true,
                    Status = 1,
                    OrganizationId = 1,
                    DeptId = 2,
                    RoleId = 3
                },
                new AppUser
                {
                    Id = 4,
                    UserName = "sub_dept_leader",
                    Email = "sub_dept_leader@example.com",
                    FirstName = "Sub Dept",
                    LastName = "Leader",
                    Avatar = "avatar_4.jpg",
                    Dob = new DateTime(1988, 3, 20),
                    Gender = true,
                    Status = 1,
                    OrganizationId = 1,
                    DeptId = 2,
                    RoleId = 4
                },
                new AppUser
                {
                    Id = 5,
                    UserName = "team_leader",
                    Email = "team_leader@example.com",
                    FirstName = "Team",
                    LastName = "Leader",
                    Avatar = "avatar_5.jpg",
                    Dob = new DateTime(1990, 7, 10),
                    Gender = true,
                    Status = 1,
                    OrganizationId = 1,
                    DeptId = 1,
                    RoleId = 5
                },
                new AppUser
                {
                    Id = 6,
                    UserName = "doc_handler",
                    Email = "doc_handler@example.com",
                    FirstName = "Doc",
                    LastName = "Handler",
                    Avatar = "avatar_6.jpg",
                    Dob = new DateTime(1992, 11, 25),
                    Gender = true,
                    Status = 1,
                    OrganizationId = 1,
                    DeptId = 2,
                    RoleId = 6
                },
                new AppUser
                {
                    Id = 7,
                    UserName = "doc_officer",
                    Email = "doc_officer@example.com",
                    FirstName = "Doc",
                    LastName = "Officer",
                    Avatar = "avatar_7.jpg",
                    Dob = new DateTime(1995, 4, 5),
                    Gender = true,
                    Status = 1,
                    OrganizationId = 2,
                    DeptId = 3,
                    RoleId = 7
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
                    Type = DocumentType.NewDocument,
                    ProcessingEndDate = DateTime.Now.AddDays(7),
                    ProcessingContent = "ProcessingContent Demo 1",

                    Location = LocationType.Go,
                    SymbolNumber = "DOC-001",
                    CategoryId = 1,
                    DeptId = 1,
                    OrganizationId = 1
                },
                new Document
                {
                    Id = 2,
                    Summary = "Document B",
                    Urgency = UrgencyLevel.Fast,
                    Security = SecurityLevel.Confidential,
                    Type = DocumentType.RecallDocument,
                    ProcessingContent = "ProcessingContent Demo 2",

                    ProcessingEndDate = DateTime.Now.AddDays(3),
                    Location = LocationType.Arrive,
                    SymbolNumber = "DOC-002",
                    CategoryId = 2,
                    DeptId = 1,
                    OrganizationId = 1
                }
            );
        }

        private static void SeedDocumentStatuses(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DocumentStatus>().HasData(
                new DocumentStatus { Id = 1, DocumentId = 1, UserId = 1, Status = "Pending" },
                new DocumentStatus { Id = 2, DocumentId = 1, UserId = 2, Status = "Approved" },
                new DocumentStatus { Id = 3, DocumentId = 2, UserId = 3, Status = "Pending" }
            );
        }

        private static void SeedFileUploads(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<FileUpload>().HasData(
                new FileUpload
                {
                    Id = 1,
                    DocumentId = 1,
                    Version = "1.0",
                    Path = "~/uploads/document_a.docx",
                    FileSize = 1024,
                    IsRelatedDoc = false,
                    IsEncryptedFile = false,
                    EncryptedKey = "Truongcun2k3"
                },
                new FileUpload
                {
                    Id = 2,
                    DocumentId = 2,
                    Version = "1.0",
                    Path = "~/uploads/document_b.pdf",
                    FileSize = 2048,
                    IsRelatedDoc = false,
                    IsEncryptedFile = true,
                    EncryptedKey = "ABC123"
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







    }
}
