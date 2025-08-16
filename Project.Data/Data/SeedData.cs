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
            SeedOrganizationLinks(modelBuilder);
        }


        public static void SeedRoles(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AppRole>().HasData(

                
                // FPT University Roles
                new AppRole { Id = 1, Name = "ORG_LEADER", DisplayName = "Trưởng đơn vị", Description = "Trưởng đơn vị", OrganizationId = 1 ,IsCustom = true},
                new AppRole { Id = 2, Name = "DEPT_LEADER", DisplayName = "Trưởng phòng ban", Description = "Trưởng phòng ban", OrganizationId = 1, IsCustom = true },
                new AppRole { Id = 3, Name = "DOC_HANDLER", DisplayName = "Chuyên viên", Description = "Chuyên viên", OrganizationId = 1, IsCustom = true },
                new AppRole { Id = 4, Name = "DOC_OFFICER", DisplayName = "Văn thư", Description = "Văn thư", OrganizationId = 1, IsCustom = true },
                new AppRole { Id = 5, Name = "ADMIN_ORG", DisplayName = "Admin đơn vị", Description = "Admin đơn vị", OrganizationId = 1, IsCustom = true },

                // Greenwich University Roles
                new AppRole { Id = 6, Name = "ORG_LEADER", DisplayName = "Trưởng đơn vị", Description = "Trưởng đơn vị", OrganizationId = 2, IsCustom = true },
                new AppRole { Id = 7, Name = "DEPT_LEADER", DisplayName = "Trưởng phòng ban", Description = "Trưởng phòng ban", OrganizationId = 2, IsCustom = true },
                new AppRole { Id = 8, Name = "DOC_HANDLER", DisplayName = "Chuyên viên", Description = "Chuyên viên", OrganizationId = 2, IsCustom = true },
                new AppRole { Id = 9, Name = "DOC_OFFICER", DisplayName = "Văn thư", Description = "Văn thư", OrganizationId = 2, IsCustom = true },
                new AppRole { Id = 10, Name = "ADMIN_ORG", DisplayName = "Admin đơn vị", Description = "Admin đơn vị", OrganizationId = 2, IsCustom = true },

                // Fpt Polytechnic Roles
                new AppRole { Id = 11, Name = "ORG_LEADER", DisplayName = "Trưởng đơn vị", Description = "Trưởng đơn vị", OrganizationId = 3, IsCustom = true },
                new AppRole { Id = 12, Name = "DEPT_LEADER", DisplayName = "Trưởng phòng ban", Description = "Trưởng phòng ban", OrganizationId = 3, IsCustom = true },
                new AppRole { Id = 13, Name = "DOC_HANDLER", DisplayName = "Chuyên viên", Description = "Chuyên viên", OrganizationId = 3, IsCustom = true },
                new AppRole { Id = 14, Name = "DOC_OFFICER", DisplayName = "Văn thư", Description = "Văn thư", OrganizationId = 3, IsCustom = true },
                new AppRole { Id = 15, Name = "ADMIN_ORG", DisplayName = "Admin đơn vị", Description = "Admin đơn vị", OrganizationId = 3, IsCustom = true },


                  //Default system role

                  new AppRole { Id = 16, Name = "ORG_LEADER", DisplayName = "Trưởng đơn vị", Description = "Trưởng đơn vị" },
                new AppRole { Id = 17, Name = "DEPT_LEADER", DisplayName = "Trưởng phòng ban", Description = "Trưởng phòng ban" },
                new AppRole { Id = 18, Name = "DOC_HANDLER", DisplayName = "Chuyên viên", Description = "Chuyên viên" },
                new AppRole { Id = 19, Name = "DOC_OFFICER", DisplayName = "Văn thư", Description = "Văn thư" },
                new AppRole { Id = 20, Name = "ADMIN_ORG", DisplayName = "Admin đơn vị", Description = "Admin đơn vị" }



            );
        }




        public static void SeedDocumentShare(ModelBuilder builder)
        {
            builder.Entity<DocumentShared>().HasData(
                new DocumentShared
                {
                    Id = 1,
                    DocumentId = 1,
                    UserId = 2,
                    Status = DocumentShareStatus.Pending,
                    Purpose = SharePurpose.Publish,
                    IsViewable = true,
                    IsEditable = true,
                    IsDeletable = true,
                    CreatedBy = 1,
                    CreatedDate = DateTime.Now,
                    ModifiedDate = DateTime.Now,
                    ModifiedBy = 1,
                    DeleteAt = null,
                    IsDeleted = false
                },
                new DocumentShared
                {
                    Id = 2,
                    DocumentId = 2,
                    UserId = 3,
                    Status = DocumentShareStatus.Finished,
                    Purpose = SharePurpose.RequestFeedback,
                    IsViewable = true,
                    IsEditable = false,
                    IsDeletable = false,
                    CreatedBy = 2,
                    CreatedDate = DateTime.Now,
                    ModifiedDate = DateTime.Now,
                    ModifiedBy = 2,
                    DeleteAt = null,
                    IsDeleted = false
                },
                new DocumentShared
                {
                    Id = 3,
                    DocumentId = 3,
                    UserId = 19,
                    Status = DocumentShareStatus.Pending,
                    Purpose = SharePurpose.SubmitForSign,
                    IsViewable = true,
                    IsEditable = true,
                    IsDeletable = false,
                    CreatedBy = 18,
                    CreatedDate = DateTime.Now,
                    ModifiedDate = DateTime.Now,
                    ModifiedBy = 18,
                    DeleteAt = null,
                    IsDeleted = false
                },
                new DocumentShared
                {
                    Id = 4,
                    DocumentId = 4,
                    UserId = 36,
                    Status = DocumentShareStatus.Processing,
                    Purpose = SharePurpose.RequestFeedback,
                    IsViewable = false,
                    IsEditable = false,
                    IsDeletable = false,
                    CreatedBy = 35,
                    CreatedDate = DateTime.Now,
                    ModifiedDate = DateTime.Now,
                    ModifiedBy = 35,
                    DeleteAt = null,
                    IsDeleted = false
                }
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
            var rolePermissions = new List<RolePermission>();
            int id = 1;

            // FPT University (Organization 1)

            // ORG_LEADER (Role ID: 1)
            rolePermissions.AddRange(new[]
            {
                new RolePermission { Id = id++, RoleId = 1, RoleName = "ORG_LEADER", PermissionId = 1, PermissionName = "CREATE_DOCUMENT" },
                new RolePermission { Id = id++, RoleId = 1, RoleName = "ORG_LEADER", PermissionId = 2, PermissionName = "VIEW_DOCUMENT" },
                new RolePermission { Id = id++, RoleId = 1, RoleName = "ORG_LEADER", PermissionId = 3, PermissionName = "EDIT_DOCUMENT" },
                new RolePermission { Id = id++, RoleId = 1, RoleName = "ORG_LEADER", PermissionId = 4, PermissionName = "DELETE_DOCUMENT" },
                new RolePermission { Id = id++, RoleId = 1, RoleName = "ORG_LEADER", PermissionId = 5, PermissionName = "SUBMIT_DOCUMENT" },
                new RolePermission { Id = id++, RoleId = 1, RoleName = "ORG_LEADER", PermissionId = 6, PermissionName = "PROCESS_DOCUMENT" },
                new RolePermission { Id = id++, RoleId = 1, RoleName = "ORG_LEADER", PermissionId = 7, PermissionName = "SIGN_FINAL_DOCUMENT" },
                new RolePermission { Id = id++, RoleId = 1, RoleName = "ORG_LEADER", PermissionId = 20, PermissionName = "DELEGATE_PROCESS" },
                new RolePermission { Id = id++, RoleId = 1, RoleName = "ORG_LEADER", PermissionId = 21, PermissionName = "INVITE_ORGANIZATION" },
                new RolePermission { Id = id++, RoleId = 1, RoleName = "ORG_LEADER", PermissionId = 22, PermissionName = "ACCEPT_INVITE" }
            });

            // DEPT_LEADER (Role ID: 2)
            rolePermissions.AddRange(new[]
            {
                new RolePermission { Id = id++, RoleId = 2, RoleName = "DEPT_LEADER", PermissionId = 1, PermissionName = "CREATE_DOCUMENT" },
                new RolePermission { Id = id++, RoleId = 2, RoleName = "DEPT_LEADER", PermissionId = 2, PermissionName = "VIEW_DOCUMENT" },
                new RolePermission { Id = id++, RoleId = 2, RoleName = "DEPT_LEADER", PermissionId = 3, PermissionName = "EDIT_DOCUMENT" },
                new RolePermission { Id = id++, RoleId = 2, RoleName = "DEPT_LEADER", PermissionId = 4, PermissionName = "DELETE_DOCUMENT" },
                new RolePermission { Id = id++, RoleId = 2, RoleName = "DEPT_LEADER", PermissionId = 5, PermissionName = "SUBMIT_DOCUMENT" },
                new RolePermission { Id = id++, RoleId = 2, RoleName = "DEPT_LEADER", PermissionId = 6, PermissionName = "PROCESS_DOCUMENT" },
                new RolePermission { Id = id++, RoleId = 2, RoleName = "DEPT_LEADER", PermissionId = 8, PermissionName = "SIGN_DOCUMENT" }
            });

            // DOC_HANDLER (Role ID: 3)
            rolePermissions.AddRange(new[]
            {
                new RolePermission { Id = id++, RoleId = 3, RoleName = "DOC_HANDLER", PermissionId = 1, PermissionName = "CREATE_DOCUMENT" },
                new RolePermission { Id = id++, RoleId = 3, RoleName = "DOC_HANDLER", PermissionId = 2, PermissionName = "VIEW_DOCUMENT" },
                new RolePermission { Id = id++, RoleId = 3, RoleName = "DOC_HANDLER", PermissionId = 3, PermissionName = "EDIT_DOCUMENT" },
                new RolePermission { Id = id++, RoleId = 3, RoleName = "DOC_HANDLER", PermissionId = 4, PermissionName = "DELETE_DOCUMENT" },
                new RolePermission { Id = id++, RoleId = 3, RoleName = "DOC_HANDLER", PermissionId = 5, PermissionName = "SUBMIT_DOCUMENT" }
            });

            // DOC_OFFICER (Role ID: 4)
            rolePermissions.AddRange(new[]
            {
                new RolePermission { Id = id++, RoleId = 4, RoleName = "DOC_OFFICER", PermissionId = 9, PermissionName = "PUBLISH_DOCUMENT" },
                new RolePermission { Id = id++, RoleId = 4, RoleName = "DOC_OFFICER", PermissionId = 10, PermissionName = "CREATE_DOC_BOOK" },
                new RolePermission { Id = id++, RoleId = 4, RoleName = "DOC_OFFICER", PermissionId = 11, PermissionName = "VIEW_DOC_BOOK" },
                new RolePermission { Id = id++, RoleId = 4, RoleName = "DOC_OFFICER", PermissionId = 12, PermissionName = "EDIT_DOC_BOOK" },
                new RolePermission { Id = id++, RoleId = 4, RoleName = "DOC_OFFICER", PermissionId = 14, PermissionName = "WRITE_DOC_BOOK" }
            });




            ///======================================================================================
            


            // Greenwich University (Organization 2)
            // ORG_LEADER (Role ID: 6)
            rolePermissions.AddRange(new[]
            {
                new RolePermission { Id = id++, RoleId = 6, RoleName = "ORG_LEADER", PermissionId = 1, PermissionName = "CREATE_DOCUMENT" },
                new RolePermission { Id = id++, RoleId = 6, RoleName = "ORG_LEADER", PermissionId = 2, PermissionName = "VIEW_DOCUMENT" },
                new RolePermission { Id = id++, RoleId = 6, RoleName = "ORG_LEADER", PermissionId = 3, PermissionName = "EDIT_DOCUMENT" },
                new RolePermission { Id = id++, RoleId = 6, RoleName = "ORG_LEADER", PermissionId = 4, PermissionName = "DELETE_DOCUMENT" },
                new RolePermission { Id = id++, RoleId = 6, RoleName = "ORG_LEADER", PermissionId = 5, PermissionName = "SUBMIT_DOCUMENT" },
                new RolePermission { Id = id++, RoleId = 6, RoleName = "ORG_LEADER", PermissionId = 6, PermissionName = "PROCESS_DOCUMENT" },
                new RolePermission { Id = id++, RoleId = 6, RoleName = "ORG_LEADER", PermissionId = 7, PermissionName = "SIGN_FINAL_DOCUMENT" },
                new RolePermission { Id = id++, RoleId = 6, RoleName = "ORG_LEADER", PermissionId = 20, PermissionName = "DELEGATE_PROCESS" },
                new RolePermission { Id = id++, RoleId = 6, RoleName = "ORG_LEADER", PermissionId = 21, PermissionName = "INVITE_ORGANIZATION" },
                new RolePermission { Id = id++, RoleId = 6, RoleName = "ORG_LEADER", PermissionId = 22, PermissionName = "ACCEPT_INVITE" }
            });

            // DEPT_LEADER (Role ID: 7)
            rolePermissions.AddRange(new[]
            {
                new RolePermission { Id = id++, RoleId = 7, RoleName = "DEPT_LEADER", PermissionId = 1, PermissionName = "CREATE_DOCUMENT" },
                new RolePermission { Id = id++, RoleId = 7, RoleName = "DEPT_LEADER", PermissionId = 2, PermissionName = "VIEW_DOCUMENT" },
                new RolePermission { Id = id++, RoleId = 7, RoleName = "DEPT_LEADER", PermissionId = 3, PermissionName = "EDIT_DOCUMENT" },
                new RolePermission { Id = id++, RoleId = 7, RoleName = "DEPT_LEADER", PermissionId = 4, PermissionName = "DELETE_DOCUMENT" },
                new RolePermission { Id = id++, RoleId = 7, RoleName = "DEPT_LEADER", PermissionId = 5, PermissionName = "SUBMIT_DOCUMENT" },
                new RolePermission { Id = id++, RoleId = 7, RoleName = "DEPT_LEADER", PermissionId = 6, PermissionName = "PROCESS_DOCUMENT" },
                new RolePermission { Id = id++, RoleId = 7, RoleName = "DEPT_LEADER", PermissionId = 8, PermissionName = "SIGN_DOCUMENT" }
            });

            // DOC_HANDLER (Role ID: 8)
            rolePermissions.AddRange(new[]
            {
                new RolePermission { Id = id++, RoleId = 8, RoleName = "DOC_HANDLER", PermissionId = 1, PermissionName = "CREATE_DOCUMENT" },
                new RolePermission { Id = id++, RoleId = 8, RoleName = "DOC_HANDLER", PermissionId = 2, PermissionName = "VIEW_DOCUMENT" },
                new RolePermission { Id = id++, RoleId = 8, RoleName = "DOC_HANDLER", PermissionId = 3, PermissionName = "EDIT_DOCUMENT" },
                new RolePermission { Id = id++, RoleId = 8, RoleName = "DOC_HANDLER", PermissionId = 4, PermissionName = "DELETE_DOCUMENT" },
                new RolePermission { Id = id++, RoleId = 8, RoleName = "DOC_HANDLER", PermissionId = 5, PermissionName = "SUBMIT_DOCUMENT" }
            });

            // DOC_OFFICER (Role ID: 9)
            rolePermissions.AddRange(new[]
            {
                new RolePermission { Id = id++, RoleId = 9, RoleName = "DOC_OFFICER", PermissionId = 9, PermissionName = "PUBLISH_DOCUMENT" },
                new RolePermission { Id = id++, RoleId = 9, RoleName = "DOC_OFFICER", PermissionId = 10, PermissionName = "CREATE_DOC_BOOK" },
                new RolePermission { Id = id++, RoleId = 9, RoleName = "DOC_OFFICER", PermissionId = 11, PermissionName = "VIEW_DOC_BOOK" },
                new RolePermission { Id = id++, RoleId = 9, RoleName = "DOC_OFFICER", PermissionId = 12, PermissionName = "EDIT_DOC_BOOK" },
                new RolePermission { Id = id++, RoleId = 9, RoleName = "DOC_OFFICER", PermissionId = 14, PermissionName = "WRITE_DOC_BOOK" }
            });







            ///======================================================================================




            // Fpt Polytechnic (Organization 3)
            // ORG_LEADER (Role ID: 11)
            rolePermissions.AddRange(new[]
            {
                new RolePermission { Id = id++, RoleId = 11, RoleName = "ORG_LEADER", PermissionId = 1, PermissionName = "CREATE_DOCUMENT" },
                new RolePermission { Id = id++, RoleId = 11, RoleName = "ORG_LEADER", PermissionId = 2, PermissionName = "VIEW_DOCUMENT" },
                new RolePermission { Id = id++, RoleId = 11, RoleName = "ORG_LEADER", PermissionId = 3, PermissionName = "EDIT_DOCUMENT" },
                new RolePermission { Id = id++, RoleId = 11, RoleName = "ORG_LEADER", PermissionId = 4, PermissionName = "DELETE_DOCUMENT" },
                new RolePermission { Id = id++, RoleId = 11, RoleName = "ORG_LEADER", PermissionId = 5, PermissionName = "SUBMIT_DOCUMENT" },
                new RolePermission { Id = id++, RoleId = 11, RoleName = "ORG_LEADER", PermissionId = 6, PermissionName = "PROCESS_DOCUMENT" },
                new RolePermission { Id = id++, RoleId = 11, RoleName = "ORG_LEADER", PermissionId = 7, PermissionName = "SIGN_FINAL_DOCUMENT" },
                new RolePermission { Id = id++, RoleId = 11, RoleName = "ORG_LEADER", PermissionId = 20, PermissionName = "DELEGATE_PROCESS" },
                new RolePermission { Id = id++, RoleId = 11, RoleName = "ORG_LEADER", PermissionId = 21, PermissionName = "INVITE_ORGANIZATION" },
                new RolePermission { Id = id++, RoleId = 11, RoleName = "ORG_LEADER", PermissionId = 22, PermissionName = "ACCEPT_INVITE" }
            });

            // DEPT_LEADER (Role ID: 12)
            rolePermissions.AddRange(new[]
            {
                new RolePermission { Id = id++, RoleId = 12, RoleName = "DEPT_LEADER", PermissionId = 1, PermissionName = "CREATE_DOCUMENT" },
                new RolePermission { Id = id++, RoleId = 12, RoleName = "DEPT_LEADER", PermissionId = 2, PermissionName = "VIEW_DOCUMENT" },
                new RolePermission { Id = id++, RoleId = 12, RoleName = "DEPT_LEADER", PermissionId = 3, PermissionName = "EDIT_DOCUMENT" },
                new RolePermission { Id = id++, RoleId = 12, RoleName = "DEPT_LEADER", PermissionId = 4, PermissionName = "DELETE_DOCUMENT" },
                new RolePermission { Id = id++, RoleId = 12, RoleName = "DEPT_LEADER", PermissionId = 5, PermissionName = "SUBMIT_DOCUMENT" },
                new RolePermission { Id = id++, RoleId = 12, RoleName = "DEPT_LEADER", PermissionId = 6, PermissionName = "PROCESS_DOCUMENT" },
                new RolePermission { Id = id++, RoleId = 12, RoleName = "DEPT_LEADER", PermissionId = 8, PermissionName = "SIGN_DOCUMENT" }
            });

            // DOC_HANDLER (Role ID: 13)
            rolePermissions.AddRange(new[]
            {
                new RolePermission { Id = id++, RoleId = 13, RoleName = "DOC_HANDLER", PermissionId = 1, PermissionName = "CREATE_DOCUMENT" },
                new RolePermission { Id = id++, RoleId = 13, RoleName = "DOC_HANDLER", PermissionId = 2, PermissionName = "VIEW_DOCUMENT" },
                new RolePermission { Id = id++, RoleId = 13, RoleName = "DOC_HANDLER", PermissionId = 3, PermissionName = "EDIT_DOCUMENT" },
                new RolePermission { Id = id++, RoleId = 13, RoleName = "DOC_HANDLER", PermissionId = 4, PermissionName = "DELETE_DOCUMENT" },
                new RolePermission { Id = id++, RoleId = 13, RoleName = "DOC_HANDLER", PermissionId = 5, PermissionName = "SUBMIT_DOCUMENT" }
            });

            // DOC_OFFICER (Role ID: 14)
            rolePermissions.AddRange(new[]
            {
                new RolePermission { Id = id++, RoleId = 14, RoleName = "DOC_OFFICER", PermissionId = 9, PermissionName = "PUBLISH_DOCUMENT" },
                new RolePermission { Id = id++, RoleId = 14, RoleName = "DOC_OFFICER", PermissionId = 10, PermissionName = "CREATE_DOC_BOOK" },
                new RolePermission { Id = id++, RoleId = 14, RoleName = "DOC_OFFICER", PermissionId = 11, PermissionName = "VIEW_DOC_BOOK" },
                new RolePermission { Id = id++, RoleId = 14, RoleName = "DOC_OFFICER", PermissionId = 12, PermissionName = "EDIT_DOC_BOOK" },
                new RolePermission { Id = id++, RoleId = 14, RoleName = "DOC_OFFICER", PermissionId = 14, PermissionName = "WRITE_DOC_BOOK" }
            });



            modelBuilder.Entity<RolePermission>().HasData(rolePermissions);
        }





        private static void SeedOrganizations(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Organization>().HasData(
                new Organization { Id = 1, Name = "FPT University", Description = "Đại học FPT", Status = 1 },
                new Organization { Id = 2, Name = "Greenwich University", Description = "Đại học Greenwich", Status = 1 },
                new Organization { Id = 3, Name = "Fpt Polytechnic", Description = "Cao đẳng FPT", Status = 1 }
            );
        }

        private static void SeedDepartments(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Department>().HasData(
                // FPT University Departments
                new Department { Id = 1, Name = "ALPHA", Description = "Phòng ban ALPHA - FPT", Status = 1, OrganizationId = 1 },
                new Department { Id = 2, Name = "BETA", Description = "Phòng ban BETA - FPT", Status = 1, OrganizationId = 1 },
                new Department { Id = 3, Name = "DELTA", Description = "Phòng ban DELTA - FPT", Status = 1, OrganizationId = 1 },
                new Department { Id = 4, Name = "EPSILON", Description = "Phòng ban EPSILON - FPT", Status = 1, OrganizationId = 1 },
                new Department { Id = 5, Name = "GAMMA", Description = "Phòng ban GAMMA", Status = 1, OrganizationId = 1 },

                // Greenwich University Departments
                new Department { Id = 6, Name = "ALPHA", Description = "Phòng ban ALPHA - Greenwich", Status = 1, OrganizationId = 2 },
                new Department { Id = 7, Name = "BETA", Description = "Phòng ban BETA - Greenwich", Status = 1, OrganizationId = 2 },
                new Department { Id = 8, Name = "DELTA", Description = "Phòng ban DELTA- Greenwich", Status = 1, OrganizationId = 2 },
                new Department { Id = 9, Name = "EPSILON", Description = "Phòng ban EPSILON - Greenwich", Status = 1, OrganizationId = 2 },
                new Department { Id = 10, Name = "GAMMA", Description = "Phòng ban GAMMA - Greenwich", Status = 1, OrganizationId = 2 },

                // Fpt Polytechnic Departments
                new Department { Id = 11, Name = "ALPHA", Description = "Phòng ban ALPHA - Fpt Polytechnic", Status = 1, OrganizationId = 3 },
                new Department { Id = 12, Name = "BETA", Description = "Phòng ban BETA - Fpt Polytechnic", Status = 1, OrganizationId = 3 },
                new Department { Id = 13, Name = "DELTA", Description = "Phòng ban DELTA - Fpt Polytechnic", Status = 1, OrganizationId = 3 },
                new Department { Id = 14, Name = "EPSILON", Description = "Phòng ban EPSILON - Fpt Polytechnic", Status = 1, OrganizationId = 3 },
                new Department { Id = 15, Name = "GAMMA", Description = "Phòng ban GAMMA - Fpt Polytechnic", Status = 1, OrganizationId = 3 }
            );
        }

        private static void SeedCategories(ModelBuilder modelBuilder)
        {
            var now = DateTimeOffset.UtcNow;
            var systemUserId = 1;

            modelBuilder.Entity<Category>().HasData(
                // FPT University Categories
                new Category
                {
                    Id = 1,
                    Name = "Category A",
                    Description = "Danh mục A - FPT University",
                    Acronym = "CA",
                    Status = 1,
                    DeptId = 1, // ALPHA - FPT University
                    CreatedDate = now,
                    ModifiedDate = now,
                    CreatedBy = systemUserId,
                    ModifiedBy = systemUserId,
                    IsDeleted = false
                },
                new Category
                {
                    Id = 2,
                    Name = "Category B",
                    Description = "Danh mục B - FPT University",
                    Acronym = "CB",
                    Status = 1,
                    DeptId = 2, // BETA - FPT University
                    CreatedDate = now,
                    ModifiedDate = now,
                    CreatedBy = systemUserId,
                    ModifiedBy = systemUserId,
                    IsDeleted = false
                },
                new Category
                {
                    Id = 3,
                    Name = "Category C",
                    Description = "Danh mục C - FPT University",
                    Acronym = "CC",
                    Status = 1,
                    DeptId = 3, // DELTA - FPT University
                    CreatedDate = now,
                    ModifiedDate = now,
                    CreatedBy = systemUserId,
                    ModifiedBy = systemUserId,
                    IsDeleted = false
                },




                ///=================================================================


                // Greenwich University Categories
                new Category
                {
                    Id = 4,
                    Name = "Category D",
                    Description = "Danh mục D - Greenwich University",
                    Acronym = "CD",
                    Status = 1,
                    DeptId = 6, // ALPHA - Greenwich University
                    CreatedDate = now,
                    ModifiedDate = now,
                    CreatedBy = systemUserId,
                    ModifiedBy = systemUserId,
                    IsDeleted = false
                },
                new Category
                {
                    Id = 5,
                    Name = "Category E",
                    Description = "Danh mục E - Greenwich University",
                    Acronym = "CE",
                    Status = 1,
                    DeptId = 7, // BETA - Greenwich University
                    CreatedDate = now,
                    ModifiedDate = now,
                    CreatedBy = systemUserId,
                    ModifiedBy = systemUserId,
                    IsDeleted = false
                },



                ///=================================================================
                

                // Fpt Polytechnic Categories
                new Category
                {
                    Id = 6,
                    Name = "Category F",
                    Description = "Danh mục F - Fpt Polytechnic",
                    Acronym = "CF",
                    Status = 1,
                    DeptId = 11, // ALPHA - Fpt Polytechnic
                    CreatedDate = now,
                    ModifiedDate = now,
                    CreatedBy = systemUserId,
                    ModifiedBy = systemUserId,
                    IsDeleted = false
                },
                new Category
                {
                    Id = 7,
                    Name = "Category G",
                    Description = "Danh mục G - Fpt Polytechnic",
                    Acronym = "CG",
                    Status = 1,
                    DeptId = 12, // BETA - Fpt Polytechnic
                    CreatedDate = now,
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
            var passwordHasher = new PasswordHasher<AppUser>();
            var dummyUser = new AppUser();
            var hashedPassword = passwordHasher.HashPassword(dummyUser, "Password123!");

            var users = new List<AppUser>();
            int userId = 1;

            // FPT University Users
            // ORG_LEADER
            users.Add(new AppUser
            {
                Id = userId++,
                UserName = "org.leader.fpt",
                NormalizedUserName = "ORG.LEADER.FPT",
                Email = "truongkunnn1@gmail.com",
                NormalizedEmail = "TRUONGKUNNN1@GMAIL.COM",
                EmailConfirmed = true,
                PasswordHash = hashedPassword,
                FirstName = "Nguyễn Văn",
                LastName = "Minh",
                Avatar = "https://n.sinaimg.cn/sinacn10116/276/w840h1036/20190812/ca86-icapxph6319657.jpg",
                Dob = new DateTime(1975, 3, 15),
                Gender = true,
                Status = 1,
                OrganizationId = 1,
                DeptId = 1,
                RoleId = 1,
                PhoneNumber = "0901234567",
                PhoneNumberConfirmed = true,
                CreatedDate = createdDate,
                ModifiedDate = createdDate,
                CreatedBy = 1,
                ModifiedBy = 1,
                IsDeleted = false,
                SecurityStamp = Guid.NewGuid().ToString(),
                ConcurrencyStamp = Guid.NewGuid().ToString()
            });

            // DEPT_LEADERS for FPT University
            string[] deptNames = { "ALPHA", "BETA", "DELTA", "EPSILON", "GAMMA" };
            for (int i = 0; i < 5; i++)
            {
                users.Add(new AppUser
                {
                    Id = userId++,
                    UserName = $"dept.leader.{deptNames[i].ToLower()}.fpt",
                    NormalizedUserName = $"DEPT.LEADER.{deptNames[i]}.FPT",
                    Email = $"dept.leader.{deptNames[i].ToLower()}@fpt.edu.vn",
                    NormalizedEmail = $"DEPT.LEADER.{deptNames[i]}@FPT.EDU.VN",
                    EmailConfirmed = true,
                    PasswordHash = hashedPassword,
                    FirstName = "Trần Văn",
                    LastName = $"{deptNames[i]}",
                    Avatar = $"https://n.sinaimg.cn/sinacn10116/276/w840h1036/20190812/ca86-icapxph6319657.jpg",
                    Dob = new DateTime(1978 + i, 3, 15),
                    Gender = i % 2 == 0,
                    Status = 1,
                    OrganizationId = 1,
                    DeptId = i + 1,
                    RoleId = 2,
                    PhoneNumber = $"090123456{8 + i}",
                    PhoneNumberConfirmed = true,
                    CreatedDate = createdDate,
                    ModifiedDate = createdDate,
                    CreatedBy = 1,
                    ModifiedBy = 1,
                    IsDeleted = false,
                    SecurityStamp = Guid.NewGuid().ToString(),
                    ConcurrencyStamp = Guid.NewGuid().ToString()
                });
            }

            // DOC_HANDLERS for FPT University (2 per department)
            for (int dept = 0; dept < 5; dept++)
            {
                for (int handler = 0; handler < 2; handler++)
                {
                    users.Add(new AppUser
                    {
                        Id = userId++,
                        UserName = $"handler.{deptNames[dept].ToLower()}.{handler + 1}.fpt",
                        NormalizedUserName = $"HANDLER.{deptNames[dept]}.{handler + 1}.FPT",
                        Email = $"handler.{deptNames[dept].ToLower()}.{handler + 1}@fpt.edu.vn",
                        NormalizedEmail = $"HANDLER.{deptNames[dept]}.{handler + 1}@FPT.EDU.VN",
                        EmailConfirmed = true,
                        PasswordHash = hashedPassword,
                        FirstName = "Lê Thị",
                        LastName = $"{deptNames[dept]}{handler + 1}",
                        Avatar = $"https://n.sinaimg.cn/sinacn10116/276/w840h1036/20190812/ca86-icapxph6319657.jpg",
                        Dob = new DateTime(1985 + handler, dept + 1, 15),
                        Gender = handler % 2 == 1,
                        Status = 1,
                        OrganizationId = 1,
                        DeptId = dept + 1,
                        RoleId = 3,
                        PhoneNumber = $"09012345{70 + dept * 2 + handler}",
                        PhoneNumberConfirmed = true,
                        CreatedDate = createdDate,
                        ModifiedDate = createdDate,
                        CreatedBy = 1,
                        ModifiedBy = 1,
                        IsDeleted = false,
                        SecurityStamp = Guid.NewGuid().ToString(),
                        ConcurrencyStamp = Guid.NewGuid().ToString()
                    });
                }
            }

            // DOC_OFFICERS for FPT University (1 per organization)
            users.Add(new AppUser
            {
                Id = userId++,
                UserName = "doc.officer.fpt",
                NormalizedUserName = "DOC.OFFICER.FPT",
                Email = "doc.officer@fpt.edu.vn",
                NormalizedEmail = "DOC.OFFICER@FPT.EDU.VN",
                EmailConfirmed = true,
                PasswordHash = hashedPassword,
                FirstName = "Phạm Văn",
                LastName = "Tài",
                Avatar = $"https://n.sinaimg.cn/sinacn10116/276/w840h1036/20190812/ca86-icapxph6319657.jpg",
                Dob = new DateTime(1980, 5, 20),
                Gender = true,
                Status = 1,
                OrganizationId = 1,
                DeptId = 1,
                RoleId = 4,
                PhoneNumber = "0901234580",
                PhoneNumberConfirmed = true,
                CreatedDate = createdDate,
                ModifiedDate = createdDate,
                CreatedBy = 1,
                ModifiedBy = 1,
                IsDeleted = false,
                SecurityStamp = Guid.NewGuid().ToString(),
                ConcurrencyStamp = Guid.NewGuid().ToString()
            });




            ///=================================================================


            // Greenwich University Users
            // ORG_LEADER
            users.Add(new AppUser
            {
                Id = userId++,
                UserName = "org.leader.greenwich",
                NormalizedUserName = "ORG.LEADER.GREENWICH",
                Email = "kibyhunter99@gmail.com",
                NormalizedEmail = "KIBYHUNTER99@GMAIL.COM",
                EmailConfirmed = true,
                PasswordHash = hashedPassword,
                FirstName = "Hoàng Văn",
                LastName = "Đức",
                Avatar = $"https://n.sinaimg.cn/sinacn10116/276/w840h1036/20190812/ca86-icapxph6319657.jpg",
                Dob = new DateTime(1973, 8, 10),
                Gender = true,
                Status = 1,
                OrganizationId = 2,
                DeptId = 6,
                RoleId = 6,
                PhoneNumber = "0901234590",
                PhoneNumberConfirmed = true,
                CreatedDate = createdDate,
                ModifiedDate = createdDate,
                CreatedBy = 1,
                ModifiedBy = 1,
                IsDeleted = false,
                SecurityStamp = Guid.NewGuid().ToString(),
                ConcurrencyStamp = Guid.NewGuid().ToString()
            });

            // DEPT_LEADERS for Greenwich University
            for (int i = 0; i < 5; i++)
            {
                users.Add(new AppUser
                {
                    Id = userId++,
                    UserName = $"dept.leader.{deptNames[i].ToLower()}.greenwich",
                    NormalizedUserName = $"DEPT.LEADER.{deptNames[i]}.GREENWICH",
                    Email = $"dept.leader.{deptNames[i].ToLower()}@greenwich.edu.vn",
                    NormalizedEmail = $"DEPT.LEADER.{deptNames[i]}@GREENWICH.EDU.VN",
                    EmailConfirmed = true,
                    PasswordHash = hashedPassword,
                    FirstName = "Vũ Thị",
                    LastName = $"{deptNames[i]}",
                    Avatar = $"https://n.sinaimg.cn/sinacn10116/276/w840h1036/20190812/ca86-icapxph6319657.jpg",
                    Dob = new DateTime(1979 + i, 4, 20),
                    Gender = i % 2 == 1,
                    Status = 1,
                    OrganizationId = 2,
                    DeptId = i + 6,
                    RoleId = 7,
                    PhoneNumber = $"090123459{1 + i}",
                    PhoneNumberConfirmed = true,
                    CreatedDate = createdDate,
                    ModifiedDate = createdDate,
                    CreatedBy = 1,
                    ModifiedBy = 1,
                    IsDeleted = false,
                    SecurityStamp = Guid.NewGuid().ToString(),
                    ConcurrencyStamp = Guid.NewGuid().ToString()
                });
            }

            // DOC_HANDLERS for Greenwich University (2 per department)
            for (int dept = 0; dept < 5; dept++)
            {
                for (int handler = 0; handler < 2; handler++)
                {
                    users.Add(new AppUser
                    {
                        Id = userId++,
                        UserName = $"handler.{deptNames[dept].ToLower()}.{handler + 1}.greenwich",
                        NormalizedUserName = $"HANDLER.{deptNames[dept]}.{handler + 1}.GREENWICH",
                        Email = $"handler.{deptNames[dept].ToLower()}.{handler + 1}@greenwich.edu.vn",
                        NormalizedEmail = $"HANDLER.{deptNames[dept]}.{handler + 1}@GREENWICH.EDU.VN",
                        EmailConfirmed = true,
                        PasswordHash = hashedPassword,
                        FirstName = "Đặng Văn",
                        LastName = $"{deptNames[dept]}{handler + 1}",
                        Avatar = $"https://n.sinaimg.cn/sinacn10116/276/w840h1036/20190812/ca86-icapxph6319657.jpg",
                        Dob = new DateTime(1986 + handler, dept + 2, 10),
                        Gender = handler % 2 == 0,
                        Status = 1,
                        OrganizationId = 2,
                        DeptId = dept + 6,
                        RoleId = 8,
                        PhoneNumber = $"09012346{00 + dept * 2 + handler}",
                        PhoneNumberConfirmed = true,
                        CreatedDate = createdDate,
                        ModifiedDate = createdDate,
                        CreatedBy = 1,
                        ModifiedBy = 1,
                        IsDeleted = false,
                        SecurityStamp = Guid.NewGuid().ToString(),
                        ConcurrencyStamp = Guid.NewGuid().ToString()
                    });
                }
            }

            // DOC_OFFICER for Greenwich University
            users.Add(new AppUser
            {
                Id = userId++,
                UserName = "doc.officer.greenwich",
                NormalizedUserName = "DOC.OFFICER.GREENWICH",
                Email = "doc.officer@greenwich.edu.vn",
                NormalizedEmail = "DOC.OFFICER@GREENWICH.EDU.VN",
                EmailConfirmed = true,
                PasswordHash = hashedPassword,
                FirstName = "Cao Thị",
                LastName = "Lan",
                Avatar = $"https://n.sinaimg.cn/sinacn10116/276/w840h1036/20190812/ca86-icapxph6319657.jpg",
                Dob = new DateTime(1982, 7, 15),
                Gender = false,
                Status = 1,
                OrganizationId = 2,
                DeptId = 6,
                RoleId = 9,
                PhoneNumber = "0901234610",
                PhoneNumberConfirmed = true,
                CreatedDate = createdDate,
                ModifiedDate = createdDate,
                CreatedBy = 1,
                ModifiedBy = 1,
                IsDeleted = false,
                SecurityStamp = Guid.NewGuid().ToString(),
                ConcurrencyStamp = Guid.NewGuid().ToString()
            });




            ///=================================================================



            // Fpt Polytechnic Users
            // ORG_LEADER
            users.Add(new AppUser
            {
                Id = userId++,
                UserName = "org.leader.poly",
                NormalizedUserName = "ORG.LEADER.POLY",
                Email = "org.leader@poly.edu.vn",
                NormalizedEmail = "ORG.LEADER@POLY.EDU.VN",
                EmailConfirmed = true,
                PasswordHash = hashedPassword,
                FirstName = "Bùi Văn",
                LastName = "Hùng",
                Avatar = $"https://n.sinaimg.cn/sinacn10116/276/w840h1036/20190812/ca86-icapxph6319657.jpg",
                Dob = new DateTime(1976, 12, 5),
                Gender = true,
                Status = 1,
                OrganizationId = 3,
                DeptId = 11,
                RoleId = 11,
                PhoneNumber = "0901234620",
                PhoneNumberConfirmed = true,
                CreatedDate = createdDate,
                ModifiedDate = createdDate,
                CreatedBy = 1,
                ModifiedBy = 1,
                IsDeleted = false,
                SecurityStamp = Guid.NewGuid().ToString(),
                ConcurrencyStamp = Guid.NewGuid().ToString()
            });

            // DEPT_LEADERS for Fpt Polytechnic
            for (int i = 0; i < 5; i++)
            {
                users.Add(new AppUser
                {
                    Id = userId++,
                    UserName = $"dept.leader.{deptNames[i].ToLower()}.poly",
                    NormalizedUserName = $"DEPT.LEADER.{deptNames[i]}.POLY",
                    Email = $"dept.leader.{deptNames[i].ToLower()}@poly.edu.vn",
                    NormalizedEmail = $"DEPT.LEADER.{deptNames[i]}@POLY.EDU.VN",
                    EmailConfirmed = true,
                    PasswordHash = hashedPassword,
                    FirstName = "Đinh Văn",
                    LastName = $"{deptNames[i]}",
                    Avatar = $"https://n.sinaimg.cn/sinacn10116/276/w840h1036/20190812/ca86-icapxph6319657.jpg",
                    Dob = new DateTime(1980 + i, 6, 25),
                    Gender = i % 2 == 0,
                    Status = 1,
                    OrganizationId = 3,
                    DeptId = i + 11,
                    RoleId = 12,
                    PhoneNumber = $"090123462{1 + i}",
                    PhoneNumberConfirmed = true,
                    CreatedDate = createdDate,
                    ModifiedDate = createdDate,
                    CreatedBy = 1,
                    ModifiedBy = 1,
                    IsDeleted = false,
                    SecurityStamp = Guid.NewGuid().ToString(),
                    ConcurrencyStamp = Guid.NewGuid().ToString()
                });
            }

            // DOC_HANDLERS for Fpt Polytechnic (2 per department)
            for (int dept = 0; dept < 5; dept++)
            {
                for (int handler = 0; handler < 2; handler++)
                {
                    users.Add(new AppUser
                    {
                        Id = userId++,
                        UserName = $"handler.{deptNames[dept].ToLower()}.{handler + 1}.poly",
                        NormalizedUserName = $"HANDLER.{deptNames[dept]}.{handler + 1}.POLY",
                        Email = $"handler.{deptNames[dept].ToLower()}.{handler + 1}@poly.edu.vn",
                        NormalizedEmail = $"HANDLER.{deptNames[dept]}.{handler + 1}@POLY.EDU.VN",
                        EmailConfirmed = true,
                        PasswordHash = hashedPassword,
                        FirstName = "Tô Thị",
                        LastName = $"{deptNames[dept]}{handler + 1}",
                        Avatar = $"https://n.sinaimg.cn/sinacn10116/276/w840h1036/20190812/ca86-icapxph6319657.jpg",
                        Dob = new DateTime(1987 + handler, dept + 3, 5),
                        Gender = handler % 2 == 1,
                        Status = 1,
                        OrganizationId = 3,
                        DeptId = dept + 11,
                        RoleId = 13,
                        PhoneNumber = $"09012463{0 + dept * 2 + handler}",
                        PhoneNumberConfirmed = true,
                        CreatedDate = createdDate,
                        ModifiedDate = createdDate,
                        CreatedBy = 1,
                        ModifiedBy = 1,
                        IsDeleted = false,
                        SecurityStamp = Guid.NewGuid().ToString(),
                        ConcurrencyStamp = Guid.NewGuid().ToString()
                    });
                }
            }

            // DOC_OFFICER for Fpt Polytechnic
            users.Add(new AppUser
            {
                Id = userId++,
                UserName = "doc.officer.poly",
                NormalizedUserName = "DOC.OFFICER.POLY",
                Email = "doc.officer@poly.edu.vn",
                NormalizedEmail = "DOC.OFFICER@POLY.EDU.VN",
                EmailConfirmed = true,
                PasswordHash = hashedPassword,
                FirstName = "Lý Văn",
                LastName = "Nam",
                Avatar = $"https://n.sinaimg.cn/sinacn10116/276/w840h1036/20190812/ca86-icapxph6319657.jpg",
                Dob = new DateTime(1983, 9, 30),
                Gender = true,
                Status = 1,
                OrganizationId = 3,
                DeptId = 11,
                RoleId = 14,
                PhoneNumber = "0901234640",
                PhoneNumberConfirmed = true,
                CreatedDate = createdDate,
                ModifiedDate = createdDate,
                CreatedBy = 1,
                ModifiedBy = 1,
                IsDeleted = false,
                SecurityStamp = Guid.NewGuid().ToString(),
                ConcurrencyStamp = Guid.NewGuid().ToString()
            });

            modelBuilder.Entity<AppUser>().HasData(users);
        }

        private static void SeedDocuments(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Document>().HasData(
                // FPT University Documents
                new Document
                {
                    Id = 1,
                    Summary = "Document A - FPT University",
                    Urgency = UrgencyLevel.Normal,
                    Security = SecurityLevel.Normal,
                    Type = DocumentType.IncommingDocument,
                    ProcessingEndDate = DateTime.Now.AddDays(7),
                    ProcessingContent = "ProcessingContent Demo 1 - FPT University",
                    Location = LocationType.Go,
                    SymbolNumber = "FPT-DOC-001",
                    CategoryId = 1,
                    DeptId = 1,
                    OrganizationId = 1,
                    CreatedBy = 1
                },
                new Document
                {
                    Id = 2,
                    Summary = "Document B - FPT University",
                    Urgency = UrgencyLevel.Fast,
                    Security = SecurityLevel.Confidential,
                    Type = DocumentType.OutgoingDocument,
                    ProcessingContent = "ProcessingContent Demo 2 - FPT University",
                    ProcessingEndDate = DateTime.Now.AddDays(3),
                    Location = LocationType.Arrive,
                    SymbolNumber = "FPT-DOC-002",
                    CategoryId = 2,
                    DeptId = 2,
                    OrganizationId = 1,
                    CreatedBy = 2
                },

                // Greenwich University Documents
                new Document
                {
                    Id = 3,
                    Summary = "Document C - Greenwich University",
                    Urgency = UrgencyLevel.Normal,
                    Security = SecurityLevel.Normal,
                    Type = DocumentType.IncommingDocument,
                    ProcessingEndDate = DateTime.Now.AddDays(5),
                    ProcessingContent = "ProcessingContent Demo 3 - Greenwich University",
                    Location = LocationType.Go,
                    SymbolNumber = "GRW-DOC-001",
                    CategoryId = 4,
                    DeptId = 6,
                    OrganizationId = 2,
                    CreatedBy = 18 // ORG_LEADER of Greenwich
                },

                // Fpt Polytechnic Documents
                new Document
                {
                    Id = 4,
                    Summary = "Document D - Fpt Polytechnic",
                    Urgency = UrgencyLevel.Urgent,
                    Security = SecurityLevel.Secret,
                    Type = DocumentType.OutgoingDocument,
                    ProcessingEndDate = DateTime.Now.AddDays(2),
                    ProcessingContent = "ProcessingContent Demo 4 - Fpt Polytechnic",
                    Location = LocationType.Arrive,
                    SymbolNumber = "POLY-DOC-001",
                    CategoryId = 6,
                    DeptId = 11,
                    OrganizationId = 3,
                    CreatedBy = 35 // ORG_LEADER of Fpt Polytechnic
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
                // FPT University Tracking Books
                new TrackingBook
                {
                    Id = 1,
                    Name = "Sổ công văn đến năm 2025 - FPT University",
                    Status = TrackingBookStatus.Active,
                    Type = TrackingBookType.IncomingTrackingBook,
                    StartNumber = 1,
                    DisplayOrderNumber = 1,
                    ResetBook = false,
                    StartDate = new DateTime(2025, 1, 1),
                    EndDate = new DateTime(2025, 12, 31),
                    OrganizationId = 1,
                    CreatedDate = DateTime.UtcNow,
                    ModifiedDate = DateTime.UtcNow,
                    CreatedBy = 1,
                    ModifiedBy = 1,
                    IsDeleted = false
                },
                new TrackingBook
                {
                    Id = 2,
                    Name = "Sổ công văn đi năm 2025 - FPT University",
                    Status = TrackingBookStatus.Active,
                    Type = TrackingBookType.OutcomingTrackingBook,
                    StartNumber = 1,
                    DisplayOrderNumber = 1,
                    ResetBook = false,
                    StartDate = new DateTime(2025, 1, 1),
                    EndDate = new DateTime(2025, 12, 31),
                    OrganizationId = 1,
                    CreatedDate = DateTime.UtcNow,
                    ModifiedDate = DateTime.UtcNow,
                    CreatedBy = 1,
                    ModifiedBy = 1,
                    IsDeleted = false
                },

                // Greenwich University Tracking Books
                new TrackingBook
                {
                    Id = 3,
                    Name = "Sổ công văn đến năm 2025 - Greenwich University",
                    Status = TrackingBookStatus.Active,
                    Type = TrackingBookType.IncomingTrackingBook,
                    StartNumber = 1,
                    DisplayOrderNumber = 1,
                    ResetBook = false,
                    StartDate = new DateTime(2025, 1, 1),
                    EndDate = new DateTime(2025, 12, 31),
                    OrganizationId = 2,
                    CreatedDate = DateTime.UtcNow,
                    ModifiedDate = DateTime.UtcNow,
                    CreatedBy = 18,
                    ModifiedBy = 18,
                    IsDeleted = false
                },

                // Fpt Polytechnic Tracking Books
                new TrackingBook
                {
                    Id = 4,
                    Name = "Sổ công văn đến năm 2025 - Fpt Polytechnic",
                    Status = TrackingBookStatus.Active,
                    Type = TrackingBookType.IncomingTrackingBook,
                    StartNumber = 1,
                    DisplayOrderNumber = 1,
                    ResetBook = false,
                    StartDate = new DateTime(2025, 1, 1),
                    EndDate = new DateTime(2025, 12, 31),
                    OrganizationId = 3,
                    CreatedDate = DateTime.UtcNow,
                    ModifiedDate = DateTime.UtcNow,
                    CreatedBy = 35,
                    ModifiedBy = 35,
                    IsDeleted = false
                }
            );
        }




        private static void SeedOrganizationLinks(ModelBuilder modelBuilder)
        {
            var now = DateTimeOffset.UtcNow;
            var systemUserId = 1; // Giả định ID của người dùng hệ thống hoặc admin

            modelBuilder.Entity<OrganizationLink>().HasData(
                new OrganizationLink
                {
                    Id = 1, // ID duy nhất cho bản ghi liên kết
                    Organization1Id = 1, // FPT University
                    Organization2Id = 2, // Greenwich University
                    LinkDate = now,
                    Status = LinkStatus.Active, // Trạng thái Active
                    TerminatedDate = null,
                    CreatedDate = now,
                    ModifiedDate = now,
                    CreatedBy = systemUserId,
                    ModifiedBy = systemUserId,
                    IsDeleted = false,
                    DeleteAt = null
                },
                new OrganizationLink
                {
                    Id = 2, // ID duy nhất cho bản ghi liên kết
                    Organization1Id = 1, // FPT University
                    Organization2Id = 3, // FPT Polytechnic
                    LinkDate = now,
                    Status = LinkStatus.Active, // Trạng thái Active
                    TerminatedDate = null,
                    CreatedDate = now,
                    ModifiedDate = now,
                    CreatedBy = systemUserId,
                    ModifiedBy = systemUserId,
                    IsDeleted = false,
                    DeleteAt = null
                }
            );
        }





    }
}
