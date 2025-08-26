using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Project.Data.Entity;
using Project.Data.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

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


       
            SeedTrackingBooks(modelBuilder);

            SeedEmailTemplates(modelBuilder);
            SeedComponentReferenceTemplate(modelBuilder);
            //SeedDocumentsAndRelated(modelBuilder);


            SeedOrganizationLinks(modelBuilder);
            //SeedDocumentProcess(modelBuilder);
            SeedAccountSignNow(modelBuilder);
        }


        public static void SeedRoles(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AppRole>().HasData(
                // FPT University Roles
                new AppRole { Id = 1, Name = "ORG_LEADER", DisplayName = "Trưởng đơn vị", Description = "Trưởng đơn vị", OrganizationId = 1, IsCustom = true },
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

                // Role full permission 
                //President
                new AppRole { Id = 11, Name = "PRESIDENT", DisplayName = "Chủ tịch", Description = "Chủ tịch tổ chức FPT", OrganizationId = 1, IsCustom = true },
                new AppRole { Id = 12, Name = "PRESIDENT", DisplayName = "Chủ tịch", Description = "Chủ tịch tổ chức Greenwich", OrganizationId = 2, IsCustom = true }

            );
        }




      
        public static void SeedPermissions(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Permission>().HasData(
                // Quyền cho văn bản đi (OUTGOING)
                new Permission { Id = 1, Code = "CREATE_OUTGOING_DOCUMENT", DisplayName = "Tạo mới văn bản đi", Description = "Quyền tạo mới văn bản đi" },
                new Permission { Id = 2, Code = "VIEW_OUTGOING_DOCUMENT", DisplayName = "Xem văn bản đi", Description = "Quyền xem văn bản đi" },
                new Permission { Id = 3, Code = "EDIT_OUTGOING_DOCUMENT", DisplayName = "Chỉnh sửa văn bản đi", Description = "Quyền chỉnh sửa văn bản đi" },
                
                // Quyền cho văn bản đến (INCOMING)
                new Permission { Id = 4, Code = "CREATE_INCOMING_DOCUMENT", DisplayName = "Tạo mới văn bản đến", Description = "Quyền tạo mới văn bản đến" },
                new Permission { Id = 5, Code = "VIEW_INCOMING_DOCUMENT", DisplayName = "Xem văn bản đến", Description = "Quyền xem văn bản đến" },
                new Permission { Id = 6, Code = "EDIT_INCOMING_DOCUMENT", DisplayName = "Chỉnh sửa văn bản đến", Description = "Quyền chỉnh sửa văn bản đến" },
                
                new Permission { Id = 7, Code = "DELETE_DOCUMENT", DisplayName = "Xóa văn bản", Description = "Quyền xóa văn bản" },
                new Permission { Id = 8, Code = "SUBMIT_DOCUMENT", DisplayName = "Trình văn bản lên cấp cao hơn", Description = "Quyền trình văn bản đến lên cấp cao hơn" },
                new Permission { Id = 9, Code = "PROCESS_DOCUMENT", DisplayName = "Xử lý văn bản", Description = "Quyền xử lý văn bản" },
                new Permission { Id = 10, Code = "SIGN_FINAL_DOCUMENT", DisplayName = "Ký chính văn bản", Description = "Quyền ký chính văn bản" },
                new Permission { Id = 11, Code = "PUBLISH_DOCUMENT", DisplayName = "Ban hành, gửi văn bản", Description = "Quyền ban hành, gửi văn bản" },

                new Permission { Id = 12, Code = "CREATE_DOC_BOOK", DisplayName = "Tạo sổ công văn", Description = "Quyền tạo sổ công văn" },
                new Permission { Id = 13, Code = "VIEW_DOC_BOOK", DisplayName = "Xem sổ công văn", Description = "Quyền xem sổ công văn" },
                new Permission { Id = 14, Code = "EDIT_DOC_BOOK", DisplayName = "Chỉnh sửa sổ công", Description = "Quyền chỉnh sửa sổ công văn" },
                new Permission { Id = 15, Code = "FOLLOW_DOC_BOOK", DisplayName = "Theo dõi sổ công văn", Description = "Quyền theo dõi sổ công văn" },
                new Permission { Id = 16, Code = "WRITE_DOC_BOOK", DisplayName = "Ghi văn bản vào sổ công văn", Description = "Quyền ghi văn bản vào sổ công văn" },

                new Permission { Id = 17, Code = "VIEW_WORKFLOW", DisplayName = "Xem luồng quy trình", Description = "Quyền xem luồng quy trình" },
                new Permission { Id = 18, Code = "APPLY_WORKFLOW", DisplayName = "Triển khai luồng quy trình", Description = "Quyền triển khai luồng quy trình" },
                new Permission { Id = 19, Code = "EDIT_WORKFLOW", DisplayName = "Chỉnh sửa luồng quy trình", Description = "Quyền chỉnh sửa luồng quy trình" },
                new Permission { Id = 20, Code = "DELETE_WORKFLOW", DisplayName = "Xóa luồng quy trình", Description = "Quyền xóa luồng quy trình" },

                new Permission { Id = 21, Code = "CREATE_BPMN", DisplayName = "Tạo mới biểu đồ quy trình", Description = "Quyền tạo mới biểu đồ quy trình" },
                new Permission { Id = 22, Code = "EDIT_BPMN", DisplayName = "Chỉnh sửa biểu đồ quy trình", Description = "Quyền chỉnh sửa biểu đồ quy trình" },
                new Permission { Id = 23, Code = "DELETE_BPMN", DisplayName = "Xóa biểu đồ quy trình", Description = "Quyền xóa biểu đồ quy trình" },

                new Permission { Id = 24, Code = "INVITE_ORGANIZATION", DisplayName = "Cho phép mời đơn vị khác liên kết", Description = "Quyền cho phép mời đơn vị khác liên kết" },
                new Permission { Id = 25, Code = "ACCEPT_INVITE", DisplayName = "Chấp nhận yêu cầu liên kết đơn vị", Description = "Quyền chấp nhận yêu cầu liên kết đơn vị" },

                new Permission { Id = 26, Code = "CREATE_ROLE", DisplayName = "Tạo mới vai trò", Description = "Quyền tạo mới vai trò" },
                new Permission { Id = 27, Code = "EDIT_ROLE", DisplayName = "Chỉnh sửa vai trò", Description = "Quyền chỉnh sửa vai trò" },
                new Permission { Id = 28, Code = "DELETE_ROLE", DisplayName = "Xóa vai trò", Description = "Quyền xóa vai trò" },
                new Permission { Id = 29, Code = "ASSIGN_ROLE", DisplayName = "Phân vai trò", Description = "Quyền phân vai trò cho người dùng" },
                new Permission { Id = 30, Code = "ASSIGN_PERMISSION", DisplayName = "Phân quyền", Description = "Quyền phân quyền cho vai trò" },
                new Permission { Id = 31, Code = "VIEW_BPMN", DisplayName = "Xem biểu đồ quy trình", Description = "Quyền xem biểu đồ quy trình" },

                new Permission { Id = 32, Code = "CREATE_USER", DisplayName = "Tạo thành viên tổ chức", Description = "Quyền tạo thành viên mới cho tổ chức" }

            );
        }







        public static void SeedRolePermissions(ModelBuilder modelBuilder)
        {
            var rolePermissions = new List<RolePermission>();
            int id = 1;

            // Helper local function để thêm nhanh
            void AddPermissions(int roleId, string roleName, params int[] permissionIds)
            {
                foreach (var pid in permissionIds)
                {
                    rolePermissions.Add(new RolePermission
                    {
                        Id = id++,
                        RoleId = roleId,
                        RoleName = roleName,
                        PermissionId = pid,
                        PermissionName = GetPermissionName(pid)
                    });
                }
            }

            // ======================
            // ORG 1: FPT University
            // ======================

            // ORG_LEADER (RoleId=1)
            AddPermissions(1, "ORG_LEADER",
                1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, // văn bản
                26, 27, 28, 29, 30,               // role
                24, 25                            // liên kết tổ chức
                ,32 // tạo thành viên mới
            );

            // DEPT_LEADER (RoleId=2)
            AddPermissions(2, "DEPT_LEADER",
                1, 2, 3, 4, 5, 6, 7, 8, 9
            );

            // DOC_HANDLER (RoleId=3)
            AddPermissions(3, "DOC_HANDLER",
                1, 2, 3, 7, 8, 9
            );

            // DOC_OFFICER (RoleId=4)
            AddPermissions(4, "DOC_OFFICER",
                1, 2, 3, 4, 5, 6, 7, 8, 9, 11,   // văn bản
                12, 13, 14, 15, 16,              // sổ công văn
                24                               // mời đơn vị khác
            );

            // ADMIN_ORG (RoleId=5)
            AddPermissions(5, "ADMIN_ORG",
                17, 18, 19, 20,       // workflow
                31, 21, 22, 23,       // bpmn (VIEW=31 để đúng theo GetPermissionName)
                26, 27, 28, 29, 30    // role
                , 32 // tạo thành viên mới

            );

            // PRESIDENT (RoleId=11) full quyền
            AddPermissions(11, "PRESIDENT", Enumerable.Range(1, 32).ToArray());


            // ======================
            // ORG 2: Greenwich
            // ======================

            // ORG_LEADER (RoleId=6)
            AddPermissions(6, "ORG_LEADER",
                1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11,
                26, 27, 28, 29, 30,
                24, 25
                , 32 // tạo thành viên mới

            );

            // DEPT_LEADER (RoleId=7)
            AddPermissions(7, "DEPT_LEADER",
                1, 2, 3, 4, 5, 6, 7, 8, 9
            );

            // DOC_HANDLER (RoleId=8)
            AddPermissions(8, "DOC_HANDLER",
                1, 2, 3, 4, 5, 6, 7, 8, 9
            );

            // DOC_OFFICER (RoleId=9)
            AddPermissions(9, "DOC_OFFICER",
                1, 2, 3, 4, 5, 6, 7, 8, 9, 11,
                12, 13, 14, 15, 16,
                24
            );

            // ADMIN_ORG (RoleId=10)
            AddPermissions(10, "ADMIN_ORG",
                17, 18, 19, 20,
                31, 21, 22, 23,
                26, 27, 28, 29, 30
                , 32 // tạo thành viên mới

            );

            // PRESIDENT (RoleId=12) full quyền
            AddPermissions(12, "PRESIDENT", Enumerable.Range(1, 32).ToArray());

            // Commit seed
            modelBuilder.Entity<RolePermission>().HasData(rolePermissions);
        }



        private static string GetPermissionName(int permissionId)
        {
           
            switch (permissionId)
            {
                case 1: return "CREATE_OUTGOING_DOCUMENT";
                case 2: return "VIEW_OUTGOING_DOCUMENT";
                case 3: return "EDIT_OUTGOING_DOCUMENT";
                case 4: return "CREATE_INCOMING_DOCUMENT";
                case 5: return "VIEW_INCOMING_DOCUMENT";
                case 6: return "EDIT_INCOMING_DOCUMENT";
                case 7: return "DELETE_DOCUMENT";
                case 8: return "SUBMIT_DOCUMENT";
                case 9: return "PROCESS_DOCUMENT";
                case 10: return "SIGN_FINAL_DOCUMENT";
                case 11: return "PUBLISH_DOCUMENT";
                case 12: return "CREATE_DOC_BOOK";
                case 13: return "VIEW_DOC_BOOK";
                case 14: return "EDIT_DOC_BOOK";
                case 15: return "FOLLOW_DOC_BOOK";
                case 16: return "WRITE_DOC_BOOK";
                case 17: return "VIEW_WORKFLOW";
                case 18: return "APPLY_WORKFLOW";
                case 19: return "EDIT_WORKFLOW";
                case 20: return "DELETE_WORKFLOW";
                case 21: return "CREATE_BPMN";
                case 22: return "EDIT_BPMN";
                case 23: return "DELETE_BPMN";
                case 24: return "INVITE_ORGANIZATION";
                case 25: return "ACCEPT_INVITE";
                case 26: return "CREATE_ROLE";
                case 27: return "EDIT_ROLE";
                case 28: return "DELETE_ROLE";
                case 29: return "ASSIGN_ROLE";
                case 30: return "ASSIGN_PERMISSION";
                case 31: return "VIEW_BPMN";
                case 32: return "CREATE_USER";

                default: return "UNKNOWN_PERMISSION";
            }
        }



        private static void SeedOrganizations(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Organization>().HasData(
                new Organization { Id = 1, Name = "FPT University", Description = "Đại học FPT", Status = 1 },
                new Organization { Id = 2, Name = "Greenwich University", Description = "Đại học Greenwich", Status = 1 }
            );
        }

        private static void SeedDepartments(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Department>().HasData(
                // FPT University Departments (3 phòng ban)
                new Department { Id = 1, Name = "ALPHA", Description = "Phòng ban ALPHA - FPT", Status = 1, OrganizationId = 1 },
                new Department { Id = 2, Name = "BETA", Description = "Phòng ban BETA - FPT", Status = 1, OrganizationId = 1 },
                new Department { Id = 3, Name = "DELTA", Description = "Phòng ban DELTA - FPT", Status = 1, OrganizationId = 1 },

                // Greenwich University Departments (3 phòng ban)
                new Department { Id = 4, Name = "ALPHA", Description = "Phòng ban ALPHA - Greenwich", Status = 1, OrganizationId = 2 },
                new Department { Id = 5, Name = "BETA", Description = "Phòng ban BETA - Greenwich", Status = 1, OrganizationId = 2 },
                new Department { Id = 6, Name = "DELTA", Description = "Phòng ban DELTA - Greenwich", Status = 1, OrganizationId = 2 }
            );
        }

        private static void SeedCategories(ModelBuilder modelBuilder)
        {
            var now = DateTimeOffset.UtcNow;
            var systemUserId = 1;

            modelBuilder.Entity<Category>().HasData(
                // FPT University Categories (3 category chuẩn công văn)
                new Category
                {
                    Id = 1,
                    Name = "Công văn đến",
                    Description = "Công văn từ cơ quan cấp trên hoặc đơn vị khác gửi đến",
                    Acronym = "CVĐ",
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
                    Name = "Công văn đi",
                    Description = "Công văn do đơn vị soạn thảo và gửi đi",
                    Acronym = "CVD",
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
                    Name = "Báo cáo",
                    Description = "Báo cáo định kỳ hoặc đột xuất của các phòng ban",
                    Acronym = "BC",
                    Status = 1,
                    DeptId = 3, // DELTA - FPT University
                    CreatedDate = now,
                    ModifiedDate = now,
                    CreatedBy = systemUserId,
                    ModifiedBy = systemUserId,
                    IsDeleted = false
                },
                new Category
                {
                    Id = 7,
                    Name = "Công văn đi",
                    Description = "Công văn do đơn vị soạn thảo và gửi đi",
                    Acronym = "CVD",
                    Status = 1,
                    DeptId = 1, // BETA - FPT University
                    CreatedDate = now,
                    ModifiedDate = now,
                    CreatedBy = systemUserId,
                    ModifiedBy = systemUserId,
                    IsDeleted = false
                },
                new Category
                {
                    Id = 8,
                    Name = "Báo cáo",
                    Description = "Báo cáo định kỳ hoặc đột xuất của các phòng ban",
                    Acronym = "BC",
                    Status = 1,
                    DeptId = 1, // DELTA - FPT University
                    CreatedDate = now,
                    ModifiedDate = now,
                    CreatedBy = systemUserId,
                    ModifiedBy = systemUserId,
                    IsDeleted = false
                },
                // Greenwich University Categories (3 category chuẩn công văn)
                new Category
                {
                    Id = 4,
                    Name = "Công văn đến",
                    Description = "Công văn từ cơ quan cấp trên hoặc đơn vị khác gửi đến",
                    Acronym = "CVĐ",
                    Status = 1,
                    DeptId = 4, // ALPHA - Greenwich University
                    CreatedDate = now,
                    ModifiedDate = now,
                    CreatedBy = systemUserId,
                    ModifiedBy = systemUserId,
                    IsDeleted = false
                },
                new Category
                {
                    Id = 5,
                    Name = "Công văn đi",
                    Description = "Công văn do đơn vị soạn thảo và gửi đi",
                    Acronym = "CVD",
                    Status = 1,
                    DeptId = 5, // BETA - Greenwich University
                    CreatedDate = now,
                    ModifiedDate = now,
                    CreatedBy = systemUserId,
                    ModifiedBy = systemUserId,
                    IsDeleted = false
                },
                new Category
                {
                    Id = 6,
                    Name = "Báo cáo",
                    Description = "Báo cáo định kỳ hoặc đột xuất của các phòng ban",
                    Acronym = "BC",
                    Status = 1,
                    DeptId = 6, // DELTA - Greenwich University
                    CreatedDate = now,
                    ModifiedDate = now,
                    CreatedBy = systemUserId,
                    ModifiedBy = systemUserId,
                    IsDeleted = false
                }
            );
        }




        //private static void SeedDocumentsAndRelated(ModelBuilder modelBuilder)
        //{
        //    var now = DateTimeOffset.UtcNow;

        //    // ========= 1) DOCUMENTS (8 bản ghi: đủ 4 sổ, mỗi sổ 2 văn bản) =========
        //    modelBuilder.Entity<Document>().HasData(
        //        // FPT - ĐẾN (TrackingBookId = 1, OrgId=1, Dept 1..3, CategoryId=1)
        //        new Document
        //        {
        //            Id = 1001,
        //            Summary = "Công văn đến số 0001 - FPT",
        //            DocumentName = "CV-ĐẾN-FPT-2025-0001",
        //            Urgency = (UrgencyLevel)1,
        //            Security = (SecurityLevel)1,
        //            Type = (DocumentType)1,
        //            ProcessingEndDate = new DateTime(2025, 9, 5),
        //            ProcessingContent = "Nội dung xử lý CV đến 0001 FPT",
        //            WorkflowId = 1,
        //            Status = (DocumentStatus)2,
        //            CategoryId = 1,
        //            DeptId = 1,
        //            OrganizationId = 1,
        //            DocumentTransferId = null,
        //            CreatedDate = now,
        //            ModifiedDate = now,
        //            CreatedBy = 1,
        //            ModifiedBy = 1,
        //            IsDeleted = false,
        //            DeleteAt = null
        //        },
        //        new Document
        //        {
        //            Id = 1002,
        //            Summary = "Công văn đến số 0002 - FPT",
        //            DocumentName = "CV-ĐẾN-FPT-2025-0002",
        //            Urgency = (UrgencyLevel)2,
        //            Security = (SecurityLevel)1,
        //            Type = (DocumentType)1,
        //            ProcessingEndDate = new DateTime(2025, 9, 10),
        //            ProcessingContent = "Nội dung xử lý CV đến 0002 FPT",
        //            WorkflowId = 1,
        //            Status = (DocumentStatus)2,
        //            CategoryId = 1,
        //            DeptId = 2,
        //            OrganizationId = 1,
        //            DocumentTransferId = null,
        //            CreatedDate = now,
        //            ModifiedDate = now,
        //            CreatedBy = 1,
        //            ModifiedBy = 1,
        //            IsDeleted = false,
        //            DeleteAt = null
        //        },

        //        // FPT - ĐI (TrackingBookId = 2, OrgId=1, CategoryId=2)
        //        new Document
        //        {
        //            Id = 1003,
        //            Summary = "Văn bản đi số 0001 - FPT",
        //            DocumentName = "VB-ĐI-FPT-2025-0001",
        //            Urgency = (UrgencyLevel)1,
        //            Security = (SecurityLevel)1,
        //            Type = (DocumentType)2,
        //            ProcessingEndDate = new DateTime(2025, 9, 3),
        //            ProcessingContent = "VB đi 0001 FPT",
        //            WorkflowId = 2,
        //            Status = (DocumentStatus)2,
        //            CategoryId = 2,
        //            DeptId = 3,
        //            OrganizationId = 1,
        //            DocumentTransferId = null,
        //            CreatedDate = now,
        //            ModifiedDate = now,
        //            CreatedBy = 1,
        //            ModifiedBy = 1,
        //            IsDeleted = false,
        //            DeleteAt = null
        //        },
        //        new Document
        //        {
        //            Id = 1004,
        //            Summary = "Văn bản đi số 0002 - FPT",
        //            DocumentName = "VB-ĐI-FPT-2025-0002",
        //            Urgency = (UrgencyLevel)2,
        //            Security = (SecurityLevel)1,
        //            Type = (DocumentType)2,
        //            ProcessingEndDate = new DateTime(2025, 9, 12),
        //            ProcessingContent = "VB đi 0002 FPT",
        //            WorkflowId = 2,
        //            Status = (DocumentStatus)2,
        //            CategoryId = 2,
        //            DeptId = 1,
        //            OrganizationId = 1,
        //            DocumentTransferId = null,
        //            CreatedDate = now,
        //            ModifiedDate = now,
        //            CreatedBy = 1,
        //            ModifiedBy = 1,
        //            IsDeleted = false,
        //            DeleteAt = null
        //        },

        //        // GREENWICH - ĐẾN (TrackingBookId = 3, OrgId=2, CategoryId=4)
        //        new Document
        //        {
        //            Id = 1005,
        //            Summary = "Công văn đến số 0001 - GW",
        //            DocumentName = "CV-ĐẾN-GW-2025-0001",
        //            Urgency = (UrgencyLevel)1,
        //            Security = (SecurityLevel)1,
        //            Type = (DocumentType)1,
        //            ProcessingEndDate = new DateTime(2025, 9, 6),
        //            ProcessingContent = "Nội dung xử lý CV đến 0001 GW",
        //            WorkflowId = 1,
        //            Status = (DocumentStatus)2,
        //            CategoryId = 4,
        //            DeptId = 4,
        //            OrganizationId = 2,
        //            DocumentTransferId = null,
        //            CreatedDate = now,
        //            ModifiedDate = now,
        //            CreatedBy = 18,
        //            ModifiedBy = 18,
        //            IsDeleted = false,
        //            DeleteAt = null
        //        },
        //        new Document
        //        {
        //            Id = 1006,
        //            Summary = "Công văn đến số 0002 - GW",
        //            DocumentName = "CV-ĐẾN-GW-2025-0002",
        //            Urgency = (UrgencyLevel)2,
        //            Security = (SecurityLevel)1,
        //            Type = (DocumentType)1,
        //            ProcessingEndDate = new DateTime(2025, 9, 11),
        //            ProcessingContent = "Nội dung xử lý CV đến 0002 GW",
        //            WorkflowId = 1,
        //            Status = (DocumentStatus)2,
        //            CategoryId = 4,
        //            DeptId = 5,
        //            OrganizationId = 2,
        //            DocumentTransferId = null,
        //            CreatedDate = now,
        //            ModifiedDate = now,
        //            CreatedBy = 18,
        //            ModifiedBy = 18,
        //            IsDeleted = false,
        //            DeleteAt = null
        //        },

        //        // GREENWICH - ĐI (TrackingBookId = 4, OrgId=2, CategoryId=5)
        //        new Document
        //        {
        //            Id = 1007,
        //            Summary = "Văn bản đi số 0001 - GW",
        //            DocumentName = "VB-ĐI-GW-2025-0001",
        //            Urgency = (UrgencyLevel)1,
        //            Security = (SecurityLevel)1,
        //            Type = (DocumentType)2,
        //            ProcessingEndDate = new DateTime(2025, 9, 4),
        //            ProcessingContent = "VB đi 0001 GW",
        //            WorkflowId = 2,
        //            Status = (DocumentStatus)2,
        //            CategoryId = 5,
        //            DeptId = 6,
        //            OrganizationId = 2,
        //            DocumentTransferId = null,
        //            CreatedDate = now,
        //            ModifiedDate = now,
        //            CreatedBy = 18,
        //            ModifiedBy = 18,
        //            IsDeleted = false,
        //            DeleteAt = null
        //        },
        //        new Document
        //        {
        //            Id = 1008,
        //            Summary = "Văn bản đi số 0002 - GW",
        //            DocumentName = "VB-ĐI-GW-2025-0002",
        //            Urgency = (UrgencyLevel)2,
        //            Security = (SecurityLevel)1,
        //            Type = (DocumentType)2,
        //            ProcessingEndDate = new DateTime(2025, 9, 14),
        //            ProcessingContent = "VB đi 0002 GW",
        //            WorkflowId = 2,
        //            Status = (DocumentStatus)2,
        //            CategoryId = 5,
        //            DeptId = 4,
        //            OrganizationId = 2,
        //            DocumentTransferId = null,
        //            CreatedDate = now,
        //            ModifiedDate = now,
        //            CreatedBy = 18,
        //            ModifiedBy = 18,
        //            IsDeleted = false,
        //            DeleteAt = null
        //        }
        //    );

        //    // ========= 2) DOCUMENT TRANSFERS (trỏ về DocumentId) =========
        //    modelBuilder.Entity<DocumentTransfer>().HasData(
        //        // FPT - ĐẾN (sender = Greenwich = 2)
        //        new DocumentTransfer
        //        {
        //            Id = 2001,
        //            OrganizationId = 1,
        //            DepartmentIds = "1,2",
        //            DocumentId = 1001,
        //            Status = (DocumentTransferStatus)1,
        //            UserIds = "1,2,4",
        //            OrganizationSenderId = 2,
        //            Signer = "Lý Văn (Chủ tịch)",
        //            CreatedDate = now,
        //            ModifiedDate = now,
        //            CreatedBy = 1,
        //            ModifiedBy = 1,
        //            IsDeleted = false
        //        },
        //        new DocumentTransfer
        //        {
        //            Id = 2002,
        //            OrganizationId = 1,
        //            DepartmentIds = "2,3",
        //            DocumentId = 1002,
        //            Status = (DocumentTransferStatus)1,
        //            UserIds = "1,5",
        //            OrganizationSenderId = 2,
        //            Signer = "Lý Văn (Chủ tịch)",
        //            CreatedDate = now,
        //            ModifiedDate = now,
        //            CreatedBy = 1,
        //            ModifiedBy = 1,
        //            IsDeleted = false
        //        },

        //        // FPT - ĐI (sender = FPT = 1)
        //        new DocumentTransfer
        //        {
        //            Id = 2003,
        //            OrganizationId = 1,
        //            DepartmentIds = "1,4",
        //            DocumentId = 1003,
        //            Status = (DocumentTransferStatus)1,
        //            UserIds = "1,2,4",
        //            OrganizationSenderId = 1,
        //            Signer = "Lý Văn (Chủ tịch)",
        //            CreatedDate = now,
        //            ModifiedDate = now,
        //            CreatedBy = 1,
        //            ModifiedBy = 1,
        //            IsDeleted = false
        //        },
        //        new DocumentTransfer
        //        {
        //            Id = 2004,
        //            OrganizationId = 1,
        //            DepartmentIds = "1,2",
        //            DocumentId = 1004,
        //            Status = (DocumentTransferStatus)1,
        //            UserIds = "1,5",
        //            OrganizationSenderId = 1,
        //            Signer = "Lý Văn (Chủ tịch)",
        //            CreatedDate = now,
        //            ModifiedDate = now,
        //            CreatedBy = 1,
        //            ModifiedBy = 1,
        //            IsDeleted = false
        //        },

        //        // GW - ĐẾN (sender = FPT = 1)
        //        new DocumentTransfer
        //        {
        //            Id = 2005,
        //            OrganizationId = 2,
        //            DepartmentIds = "6,7",
        //            DocumentId = 1005,
        //            Status = (DocumentTransferStatus)1,
        //            UserIds = "18,19,20",
        //            OrganizationSenderId = 1,
        //            Signer = "Đặng Văn Quân (Trưởng phòng)",
        //            CreatedDate = now,
        //            ModifiedDate = now,
        //            CreatedBy = 18,
        //            ModifiedBy = 18,
        //            IsDeleted = false
        //        },
        //        new DocumentTransfer
        //        {
        //            Id = 2006,
        //            OrganizationId = 2,
        //            DepartmentIds = "7,8",
        //            DocumentId = 1006,
        //            Status = (DocumentTransferStatus)1,
        //            UserIds = "18,21,22",
        //            OrganizationSenderId = 1,
        //            Signer = "Đặng Văn Quân (Trưởng phòng)",
        //            CreatedDate = now,
        //            ModifiedDate = now,
        //            CreatedBy = 18,
        //            ModifiedBy = 18,
        //            IsDeleted = false
        //        },

        //        // GW - ĐI (sender = GW = 2)
        //        new DocumentTransfer
        //        {
        //            Id = 2007,
        //            OrganizationId = 2,
        //            DepartmentIds = "6,8",
        //            DocumentId = 1007,
        //            Status = (DocumentTransferStatus)1,
        //            UserIds = "18,19,22",
        //            OrganizationSenderId = 2,
        //            Signer = "Đặng Văn Quân (Trưởng phòng)",
        //            CreatedDate = now,
        //            ModifiedDate = now,
        //            CreatedBy = 18,
        //            ModifiedBy = 18,
        //            IsDeleted = false
        //        },
        //        new DocumentTransfer
        //        {
        //            Id = 2008,
        //            OrganizationId = 2,
        //            DepartmentIds = "6,7",
        //            DocumentId = 1008,
        //            Status = (DocumentTransferStatus)1,
        //            UserIds = "18,20,21",
        //            OrganizationSenderId = 2,
        //            Signer = "Đặng Văn Quân (Trưởng phòng)",
        //            CreatedDate = now,
        //            ModifiedDate = now,
        //            CreatedBy = 18,
        //            ModifiedBy = 18,
        //            IsDeleted = false
        //        }
        //    );

        //    // ========= 3) DOCUMENT TRACKING BOOKS (đủ cả 4 sổ) =========
        //    modelBuilder.Entity<DocumentTrackingBook>().HasData(
        //        // FPT - ĐẾN → TB = 1 (ArriveDate)
        //        new DocumentTrackingBook
        //        {
        //            Id = 3001,
        //            DocumentId = 1001,
        //            TrackingBookId = 1,
        //            PublishDate = null,
        //            ArriveDate = now,
        //            NumberPage = 2,
        //            Signer = "Lý Văn (Chủ tịch)",
        //            ValueReferenceNumber = "0001/2025/CV-FPT",
        //            SymbolNumber = "Số: 0001/CV-Đến",
        //            ReceiversInfor = "Ban Giám hiệu; Phòng Hành chính.",
        //            CreatedDate = now,
        //            ModifiedDate = now,
        //            CreatedBy = 1,
        //            ModifiedBy = 1,
        //            IsDeleted = false
        //        },
        //        new DocumentTrackingBook
        //        {
        //            Id = 3002,
        //            DocumentId = 1002,
        //            TrackingBookId = 1,
        //            PublishDate = null,
        //            ArriveDate = now,
        //            NumberPage = 3,
        //            Signer = "Lý Văn (Chủ tịch)",
        //            ValueReferenceNumber = "0002/2025/CV-FPT",
        //            SymbolNumber = "Số: 0002/CV-Đến",
        //            ReceiversInfor = "Ban Giám hiệu; Phòng Hành chính.",
        //            CreatedDate = now,
        //            ModifiedDate = now,
        //            CreatedBy = 1,
        //            ModifiedBy = 1,
        //            IsDeleted = false
        //        },

        //        // FPT - ĐI → TB = 2 (PublishDate)
        //        new DocumentTrackingBook
        //        {
        //            Id = 3003,
        //            DocumentId = 1003,
        //            TrackingBookId = 2,
        //            PublishDate = now,
        //            ArriveDate = null,
        //            NumberPage = 2,
        //            Signer = "Lý Văn (Chủ tịch)",
        //            ValueReferenceNumber = "0001/2025/VB-FPT",
        //            SymbolNumber = "Số: 0001/CV-Đi",
        //            ReceiversInfor = "Phòng Hành chính; Phòng Đào tạo.",
        //            CreatedDate = now,
        //            ModifiedDate = now,
        //            CreatedBy = 1,
        //            ModifiedBy = 1,
        //            IsDeleted = false
        //        },
        //        new DocumentTrackingBook
        //        {
        //            Id = 3004,
        //            DocumentId = 1004,
        //            TrackingBookId = 2,
        //            PublishDate = now,
        //            ArriveDate = null,
        //            NumberPage = 3,
        //            Signer = "Lý Văn (Chủ tịch)",
        //            ValueReferenceNumber = "0002/2025/VB-FPT",
        //            SymbolNumber = "Số: 0002/CV-Đi",
        //            ReceiversInfor = "Phòng Hành chính; Các đơn vị liên quan.",
        //            CreatedDate = now,
        //            ModifiedDate = now,
        //            CreatedBy = 1,
        //            ModifiedBy = 1,
        //            IsDeleted = false
        //        },

        //        // GW - ĐẾN → TB = 3
        //        new DocumentTrackingBook
        //        {
        //            Id = 3005,
        //            DocumentId = 1005,
        //            TrackingBookId = 3,
        //            PublishDate = null,
        //            ArriveDate = now,
        //            NumberPage = 2,
        //            Signer = "Đặng Văn Quân (Trưởng phòng)",
        //            ValueReferenceNumber = "0001/2025/CV-GW",
        //            SymbolNumber = "Số: 0001/CV-Đến",
        //            ReceiversInfor = "Ban Giám hiệu; Phòng Hành chính.",
        //            CreatedDate = now,
        //            ModifiedDate = now,
        //            CreatedBy = 18,
        //            ModifiedBy = 18,
        //            IsDeleted = false
        //        },
        //        new DocumentTrackingBook
        //        {
        //            Id = 3006,
        //            DocumentId = 1006,
        //            TrackingBookId = 3,
        //            PublishDate = null,
        //            ArriveDate = now,
        //            NumberPage = 3,
        //            Signer = "Đặng Văn Quân (Trưởng phòng)",
        //            ValueReferenceNumber = "0002/2025/CV-GW",
        //            SymbolNumber = "Số: 0002/CV-Đến",
        //            ReceiversInfor = "Ban Giám hiệu; Phòng Hành chính.",
        //            CreatedDate = now,
        //            ModifiedDate = now,
        //            CreatedBy = 18,
        //            ModifiedBy = 18,
        //            IsDeleted = false
        //        },

        //        // GW - ĐI → TB = 4
        //        new DocumentTrackingBook
        //        {
        //            Id = 3007,
        //            DocumentId = 1007,
        //            TrackingBookId = 4,
        //            PublishDate = now,
        //            ArriveDate = null,
        //            NumberPage = 2,
        //            Signer = "Đặng Văn Quân (Trưởng phòng)",
        //            ValueReferenceNumber = "0001/2025/VB-GW",
        //            SymbolNumber = "Số: 0001/CV-Đi",
        //            ReceiversInfor = "Phòng Hành chính; Các đơn vị liên quan.",
        //            CreatedDate = now,
        //            ModifiedDate = now,
        //            CreatedBy = 18,
        //            ModifiedBy = 18,
        //            IsDeleted = false
        //        },
        //        new DocumentTrackingBook
        //        {
        //            Id = 3008,
        //            DocumentId = 1008,
        //            TrackingBookId = 4,
        //            PublishDate = now,
        //            ArriveDate = null,
        //            NumberPage = 3,
        //            Signer = "Đặng Văn Quân (Trưởng phòng)",
        //            ValueReferenceNumber = "0002/2025/VB-GW",
        //            SymbolNumber = "Số: 0002/CV-Đi",
        //            ReceiversInfor = "Phòng Hành chính; Các đơn vị liên quan.",
        //            CreatedDate = now,
        //            ModifiedDate = now,
        //            CreatedBy = 18,
        //            ModifiedBy = 18,
        //            IsDeleted = false
        //        }
        //    );

        //    // ========= 4) DOCUMENT SHARED (ví dụ tối thiểu) =========
        //    modelBuilder.Entity<DocumentShared>().HasData(
        //        new DocumentShared
        //        {
        //            Id = 4001,
        //            DocumentId = 1003,
        //            UserId = 3,   // share VB đi FPT cho Org Leader FPT
        //            Status = (DocumentShareStatus)1,
        //            IsViewable = true,
        //            IsEditable = false,
        //            IsDeletable = false,
        //            CreatedDate = now,
        //            ModifiedDate = now,
        //            CreatedBy = 1,
        //            ModifiedBy = 1,
        //            IsDeleted = false
        //        },
        //        new DocumentShared
        //        {
        //            Id = 4002,
        //            DocumentId = 1005,
        //            UserId = 18,  // share CV đến GW cho 1 user GW
        //            Status = (DocumentShareStatus)1,
        //            IsViewable = true,
        //            IsEditable = false,
        //            IsDeletable = false,
        //            CreatedDate = now,
        //            ModifiedDate = now,
        //            CreatedBy = 18,
        //            ModifiedBy = 18,
        //            IsDeleted = false
        //        }
        //    );

        //    // ========= 5) DOCUMENT PROCESS (ví dụ, Status để null) =========
        //    modelBuilder.Entity<DocumentProcess>().HasData(
        //        new DocumentProcess
        //        {
        //            Id = 5001,
        //            Status = null,
        //            DocumentName = "VB-ĐI-FPT-2025-0001",
        //            UserName = "org.leader.fpt",
        //            TargetName = "dept.leader.alpha.fpt",
        //            Request = "Xem xét và góp ý",
        //            DocumentShareId = 4001,
        //            CreatedDate = now,
        //            ModifiedDate = now,
        //            CreatedBy = 1,
        //            ModifiedBy = 1,
        //            IsDeleted = false
        //        },
        //        new DocumentProcess
        //        {
        //            Id = 5002,
        //            Status = null,
        //            DocumentName = "CV-ĐẾN-GW-2025-0001",
        //            UserName = "org.leader.greenwich",
        //            TargetName = "dept.leader.alpha.greenwich",
        //            Request = "Chuyển xử lý",
        //            DocumentShareId = 4002,
        //            CreatedDate = now,
        //            ModifiedDate = now,
        //            CreatedBy = 18,
        //            ModifiedBy = 18,
        //            IsDeleted = false
        //        }
        //    );
        //}

        private static void SeedAppUsers(ModelBuilder modelBuilder)
        {
            var createdDate = DateTimeOffset.UtcNow;
            var passwordHasher = new PasswordHasher<AppUser>();
            var dummyUser = new AppUser();
            var hashedPassword = passwordHasher.HashPassword(dummyUser, "Password123!");

            var users = new List<AppUser>();
            int userId = 1;



            // PRESIDENT for FPT University (Organization 1)
            users.Add(new AppUser
            {
                Id = userId++,
                UserName = "president.fpt",
                NormalizedUserName = "PRESIDENT.FPT",
                Email = "president.fpt@fpt.edu.vn",
                NormalizedEmail = "PRESIDENT.FPT@FPT.EDU.VN",
                EmailConfirmed = true,
                PasswordHash = hashedPassword,
                FirstName = "Lý Văn",
                LastName = "Chủ tịch",
                Avatar = "https://n.sinaimg.cn/sinacn10116/276/w840h1036/20190812/ca86-icapxph6319657.jpg",
                Dob = new DateTime(1965, 1, 1),
                Gender = true,
                Status = 1,
                OrganizationId = 1,
                DeptId = 1, // Hoặc một DeptId phù hợp nếu có
                RoleId = 11, // RoleId cho PRESIDENT của FPT University
                PhoneNumber = "0900000001",
                PhoneNumberConfirmed = true,
                CreatedDate = createdDate,
                ModifiedDate = createdDate,
                CreatedBy = 1,
                ModifiedBy = 1,
                IsDeleted = false,
                SecurityStamp = Guid.NewGuid().ToString(),
                ConcurrencyStamp = Guid.NewGuid().ToString()
            });

            // PRESIDENT for Greenwich University (Organization 2)
            users.Add(new AppUser
            {
                Id = userId++,
                UserName = "president.greenwich",
                NormalizedUserName = "PRESIDENT.GREENWICH",
                Email = "president.greenwich@greenwich.edu.vn",
                NormalizedEmail = "PRESIDENT.GREENWICH@GREENWICH.EDU.VN",
                EmailConfirmed = true,
                PasswordHash = hashedPassword,
                FirstName = "Trần Thị",
                LastName = "Chủ tịch",
                Avatar = "https://n.sinaimg.cn/sinacn10116/276/w840h1036/20190812/ca86-icapxph6319657.jpg",
                Dob = new DateTime(1968, 2, 2),
                Gender = false,
                Status = 1,
                OrganizationId = 2,
                DeptId = 4, // Hoặc một DeptId phù hợp nếu có (DeptId của Alpha Greenwich)
                RoleId = 12, // RoleId cho PRESIDENT của Greenwich University
                PhoneNumber = "0900000002",
                PhoneNumberConfirmed = true,
                CreatedDate = createdDate,
                ModifiedDate = createdDate,
                CreatedBy = 1,
                ModifiedBy = 1,
                IsDeleted = false,
                SecurityStamp = Guid.NewGuid().ToString(),
                ConcurrencyStamp = Guid.NewGuid().ToString()
            });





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
                LastName = "An",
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

            // DEPT_LEADERS for FPT University (3 phòng ban)
            string[] fptDeptNames = { "ALPHA", "BETA", "DELTA" };
            string[] fptDeptLeaderNames = { "Bình", "Cường", "Dũng" };
            for (int i = 0; i < 3; i++)
            {
                users.Add(new AppUser
                {
                    Id = userId++,
                    UserName = $"dept.leader.{fptDeptNames[i].ToLower()}.fpt",
                    NormalizedUserName = $"DEPT.LEADER.{fptDeptNames[i]}.FPT",
                    Email = $"dept.leader.{fptDeptNames[i].ToLower()}@fpt.edu.vn",
                    NormalizedEmail = $"DEPT.LEADER.{fptDeptNames[i]}@FPT.EDU.VN",
                    EmailConfirmed = true,
                    PasswordHash = hashedPassword,
                    FirstName = "Trần Văn",
                    LastName = fptDeptLeaderNames[i],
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




            // DOC_HANDLERS for FPT University (2 per department = 6 users)
            string[] fptHandlerNames = { "Hương", "Lan", "Mai", "Nga", "Oanh", "Phương" };
            int handlerIndex = 0;
            for (int dept = 0; dept < 3; dept++)
            {
                for (int handler = 0; handler < 2; handler++)
                {
                    users.Add(new AppUser
                    {
                        Id = userId++,
                        UserName = $"handler.{fptDeptNames[dept].ToLower()}.{handler + 1}.fpt",
                        NormalizedUserName = $"HANDLER.{fptDeptNames[dept]}.{handler + 1}.FPT",
                        Email = $"handler.{fptDeptNames[dept].ToLower()}.{handler + 1}@fpt.edu.vn",
                        NormalizedEmail = $"HANDLER.{fptDeptNames[dept]}.{handler + 1}@FPT.EDU.VN",
                        EmailConfirmed = true,
                        PasswordHash = hashedPassword,
                        FirstName = "Lê Thị",
                        LastName = fptHandlerNames[handlerIndex++],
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

            // DOC_OFFICER for FPT University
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
                LastName = "Thành",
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
                LastName = "Minh",
                Avatar = $"https://n.sinaimg.cn/sinacn10116/276/w840h1036/20190812/ca86-icapxph6319657.jpg",
                Dob = new DateTime(1973, 8, 10),
                Gender = true,
                Status = 1,
                OrganizationId = 2,
                DeptId = 4, // ALPHA - Greenwich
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

            // DEPT_LEADERS for Greenwich University (3 phòng ban)
            string[] greenwichDeptNames = { "ALPHA", "BETA", "DELTA" };
            string[] greenwichDeptLeaderNames = { "Hà", "Khang", "Linh" };
            for (int i = 0; i < 3; i++)
            {
                users.Add(new AppUser
                {
                    Id = userId++,
                    UserName = $"dept.leader.{greenwichDeptNames[i].ToLower()}.greenwich",
                    NormalizedUserName = $"DEPT.LEADER.{greenwichDeptNames[i]}.GREENWICH",
                    Email = $"dept.leader.{greenwichDeptNames[i].ToLower()}@greenwich.edu.vn",
                    NormalizedEmail = $"DEPT.LEADER.{greenwichDeptNames[i]}@GREENWICH.EDU.VN",
                    EmailConfirmed = true,
                    PasswordHash = hashedPassword,
                    FirstName = "Vũ Thị",
                    LastName = greenwichDeptLeaderNames[i],
                    Avatar = $"https://n.sinaimg.cn/sinacn10116/276/w840h1036/20190812/ca86-icapxph6319657.jpg",
                    Dob = new DateTime(1979 + i, 4, 20),
                    Gender = i % 2 == 1,
                    Status = 1,
                    OrganizationId = 2,
                    DeptId = i + 4, // 4, 5, 6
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

            // DOC_HANDLERS for Greenwich University (2 per department = 6 users)
            string[] greenwichHandlerNames = { "Quân", "Rồng", "Sơn", "Tâm", "Uyên", "Vân" };
            int greenwichHandlerIndex = 0;
            for (int dept = 0; dept < 3; dept++)
            {
                for (int handler = 0; handler < 2; handler++)
                {
                    users.Add(new AppUser
                    {
                        Id = userId++,
                        UserName = $"handler.{greenwichDeptNames[dept].ToLower()}.{handler + 1}.greenwich",
                        NormalizedUserName = $"HANDLER.{greenwichDeptNames[dept]}.{handler + 1}.GREENWICH",
                        Email = $"handler.{greenwichDeptNames[dept].ToLower()}.{handler + 1}@greenwich.edu.vn",
                        NormalizedEmail = $"HANDLER.{greenwichDeptNames[dept]}.{handler + 1}@GREENWICH.EDU.VN",
                        EmailConfirmed = true,
                        PasswordHash = hashedPassword,
                        FirstName = "Đặng Văn",
                        LastName = greenwichHandlerNames[greenwichHandlerIndex++],
                        Avatar = $"https://n.sinaimg.cn/sinacn10116/276/w840h1036/20190812/ca86-icapxph6319657.jpg",
                        Dob = new DateTime(1986 + handler, dept + 2, 10),
                        Gender = handler % 2 == 0,
                        Status = 1,
                        OrganizationId = 2,
                        DeptId = dept + 4, // 4, 5, 6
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
                LastName = "Hương",
                Avatar = $"https://n.sinaimg.cn/sinacn10116/276/w840h1036/20190812/ca86-icapxph6319657.jpg",
                Dob = new DateTime(1982, 7, 15),
                Gender = false,
                Status = 1,
                OrganizationId = 2,
                DeptId = 4, // ALPHA - Greenwich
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






            modelBuilder.Entity<AppUser>().HasData(users);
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

            // JSON cho template email thông báo chuyển giao công văn
            var documentTransferEmailJson = @"
            {
              ""Key"": ""DOCUMENT_TRANSFER_EMAIL"",
              ""Name"": ""Email Thông báo Chuyển giao Công văn"",
              ""Description"": ""Template email gửi khi một công văn được chuyển giao đến tổ chức hoặc người dùng khác."",
              ""Subject"": ""Công văn mới từ {{SenderOrganizationName}}: {{DocumentSummary}}"",
              ""ToList"": ""{{RecipientEmail}}"",
              ""CcList"": """",
              ""BccList"": """",
              ""MsgBody"": ""<div style='font-family: Segoe UI, Tahoma, Geneva, Verdana, sans-serif; line-height: 1.6; color: #333333; background-color: #f4f4f4; padding: 20px;'><div style='max-width: 600px; margin: 20px auto; background-color: #ffffff; border-radius: 8px; box-shadow: 0 0 15px rgba(0,0,0,0.05); overflow: hidden;'><div style='background-color: #007bff; color: #ffffff; padding: 25px 20px; text-align: center; border-top-left-radius: 8px; border-top-right-radius: 8px;'><h1 style='margin: 0; font-size: 32px; font-weight: bold;'>DMS</h1><p style='margin: 5px 0 0; font-size: 15px; opacity: 0.9;'>Giải pháp quản lý doanh nghiệp toàn diện</p></div><div style='padding: 30px;'><h2 style='color: #007bff; margin-top: 0; font-size: 24px;'>Thông báo Công văn Chuyển giao</h2><p style='font-size: 16px;'>Kính gửi {{RecipientName}},</p><p style='font-size: 16px;'>Bạn đã nhận được một công văn mới từ tổ chức <strong>{{SenderOrganizationName}}</strong> thông qua hệ thống của DMS.</p><div style='background-color: #f9f9f9; border-left: 4px solid #007bff; padding: 15px; margin: 25px 0; border-radius: 4px;'><p style='margin: 0 0 10px; font-size: 15px;'><strong>Thông tin chi tiết công văn:</strong></p><ul style='list-style: none; padding: 0; margin: 0; font-size: 15px;'><li style='margin-bottom: 8px;'><strong>Người gửi:</strong> {{SenderName}} ({{SenderOrganizationName}})</li><li style='margin-bottom: 8px;'><strong>Tóm tắt:</strong> {{DocumentSummary}}</li><li><strong>Số ký hiệu:</strong> {{DocumentSymbolNumber}}</li></ul></div><p style='margin-top: 25px; font-size: 16px;'>Để xem chi tiết công văn, vui lòng click vào nút dưới đây:</p><p style='text-align: center; margin-top: 35px; margin-bottom: 35px;'><a href='{{DocumentLink}}' style='background-color: #007bff; color: white; padding: 18px 35px; text-decoration: none; border-radius: 6px; font-size: 19px; font-weight: bold; display: inline-block; box-shadow: 0 4px 8px rgba(0,123,255,0.2); transition: background-color 0.3s ease;'>Xem công văn</a></p><p style='font-size: 13px; color: #666666; text-align: center;'><em>Lưu ý: Đây là thông báo tự động, vui lòng không trả lời email này.</em></p></div><div style='background-color: #f0f0f0; padding: 20px; text-align: center; font-size: 12px; color: #777777; border-bottom-left-radius: 8px; border-bottom-right-radius: 8px; border-top: 1px solid #e0e0e0;'><p style='margin: 0;'>&copy; 2025 DMS. All rights reserved.</p><p style='margin: 5px 0 0;'>Giải pháp Quản lý Doanh nghiệp Toàn diện</p><p style='margin: 0;'>Liên hệ hỗ trợ: <a href='mailto:[email_ho_tro_DMS]' style='color: #007bff; text-decoration: none;'>[email_ho_tro_DMS]</a></p></div></div></div>"",
              ""IsHtml"": true,
              ""Retry"": true,
              ""AvailablePlaceholders"": [
                {
                  ""Key"": ""SenderName"",
                  ""Description"": ""Tên đầy đủ của người gửi công văn"",
                  ""SampleValue"": ""Nguyễn Văn A"",
                  ""IsRequired"": true
                },
                {
                  ""Key"": ""SenderOrganizationName"",
                  ""Description"": ""Tên tổ chức của người gửi công văn"",
                  ""SampleValue"": ""Công ty ABC"",
                  ""IsRequired"": true
                },
                {
                  ""Key"": ""DocumentSummary"",
                  ""Description"": ""Tóm tắt nội dung của công văn"",
                  ""SampleValue"": ""Báo cáo tài chính quý 2"",
                  ""IsRequired"": true
                },
                {
                  ""Key"": ""DocumentSymbolNumber"",
                  ""Description"": ""Số ký hiệu của công văn"",
                  ""SampleValue"": ""CV-2025-001"",
                  ""IsRequired"": false
                },
                {
                  ""Key"": ""DocumentLink"",
                  ""Description"": ""Đường dẫn URL để xem chi tiết công văn"",
                  ""SampleValue"": ""https://your-app.com/documents/123"",
                  ""IsRequired"": true
                },
                {
                  ""Key"": ""RecipientName"",
                  ""Description"": ""Tên đầy đủ của người nhận email"",
                  ""SampleValue"": ""Trần Thị B"",
                  ""IsRequired"": true
                },
                {
                  ""Key"": ""RecipientEmail"",
                  ""Description"": ""Địa chỉ email của người nhận"",
                  ""SampleValue"": ""tranb@example.com"",
                  ""IsRequired"": true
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
                    IsDeleted = false,
                    TemplateReferenceNumber = "[stt]/[nam]/[hinhthucvanban]-[donvi]"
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
                    IsDeleted = false,
                    TemplateReferenceNumber = "[stt]/[nam]/[hinhthucvanban]-[donvi]"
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


                  new TrackingBook
                  {
                      Id = 4,
                      Name = "Sổ công văn đi năm 2025 - Greenwich University",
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
                }
            );
        }



        private static void SeedAccountSignNow(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<SignNowAccount>().HasData(
              new SignNowAccount
              {
                  Id = 1, // ID duy nhất cho bản ghi liên kết
                  UserName = "namqdhe176026@fpt.edu.vn",
                  Password = "Nam@18092003",
                  AuthorizationCode = "MDYxMTczNjY5MDU2YjA0ZmI3OGQ0ZTdlYzQzMjc4ZjU6MmIyMmI5ZmZlYjdhMDY3ZmE1ODVmYTRiOTg0N2ZjZWI=",
                  CreatedBy = 1,
                  OrganizationId = 1,
                  CreatedDate = DateTimeOffset.UtcNow,
                  ModifiedDate = DateTimeOffset.UtcNow,
                  DeleteAt = null,
                  IsDeleted = false,
                  ModifiedBy = 1
              }

          );
        }

    }
}
