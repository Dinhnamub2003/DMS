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
            SeedOrganizations(modelBuilder);
            SeedDepartments(modelBuilder);
            SeedAppUsers(modelBuilder);
            SeedCategories(modelBuilder);
            SeedTrackingBooks(modelBuilder);
            SeedComponentReferenceTemplate(modelBuilder);
            SeedOrganizationLinks(modelBuilder);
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
                new AppRole { Id = 12, Name = "PRESIDENT", DisplayName = "Chủ tịch", Description = "Chủ tịch tổ chức Greenwich", OrganizationId = 2, IsCustom = true },

                // Polytechnic College Roles
                new AppRole { Id = 13, Name = "ORG_LEADER", DisplayName = "Trưởng đơn vị", Description = "Trưởng đơn vị", OrganizationId = 3, IsCustom = true },
                new AppRole { Id = 14, Name = "DEPT_LEADER", DisplayName = "Trưởng phòng ban", Description = "Trưởng phòng ban", OrganizationId = 3, IsCustom = true },
                new AppRole { Id = 15, Name = "DOC_HANDLER", DisplayName = "Chuyên viên", Description = "Chuyên viên", OrganizationId = 3, IsCustom = true },
                new AppRole { Id = 16, Name = "DOC_OFFICER", DisplayName = "Văn thư", Description = "Văn thư", OrganizationId = 3, IsCustom = true },
                new AppRole { Id = 17, Name = "ADMIN_ORG", DisplayName = "Admin đơn vị", Description = "Admin đơn vị", OrganizationId = 3, IsCustom = true },
                new AppRole { Id = 18, Name = "PRESIDENT", DisplayName = "Chủ tịch", Description = "Chủ tịch tổ chức Polytechnic", OrganizationId = 3, IsCustom = true }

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

            // ======================
            // ORG 3: Polytechnic
            // ======================
            AddPermissions(13, "ORG_LEADER",
                1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11,
                26, 27, 28, 29, 30,
                24, 25
            );
            AddPermissions(14, "DEPT_LEADER",
                1, 2, 3, 4, 5, 6, 7, 8, 9
            );
            AddPermissions(15, "DOC_HANDLER",
                1, 2, 3, 7, 8, 9
            );
            AddPermissions(16, "DOC_OFFICER",
                1, 2, 3, 4, 5, 6, 7, 8, 9, 11,
                12, 13, 14, 15, 16,
                24
            );
            AddPermissions(17, "ADMIN_ORG",
                17, 18, 19, 20,
                31, 21, 22, 23,
                26, 27, 28, 29, 30
            );
            AddPermissions(18, "PRESIDENT", Enumerable.Range(1, 31).ToArray());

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
                new Organization { Id = 1, Name = "FPT University", Description = "Đại học FPT", Status = 1, CreatedBy = 1, ModifiedBy = 1, CreatedDate = DateTimeOffset.UtcNow, ModifiedDate = DateTimeOffset.UtcNow },
                new Organization { Id = 2, Name = "Greenwich University", Description = "Đại học Greenwich", Status = 1, CreatedBy = 18, ModifiedBy = 18, CreatedDate = DateTimeOffset.UtcNow, ModifiedDate = DateTimeOffset.UtcNow },
                new Organization { Id = 3, Name = "Polytechnic College", Description = "Cao đẳng FPT Polytechnic", Status = 1, CreatedBy = 25, ModifiedBy = 25, CreatedDate = DateTimeOffset.UtcNow, ModifiedDate = DateTimeOffset.UtcNow }
            );
        }

        private static void SeedDepartments(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Department>().HasData(
                // FPT University Departments (3 phòng ban) - CreatedBy = ORG_LEADER (RoleId=1, UserId=1)
                new Department { Id = 1, Name = "ALPHA", Description = "Phòng ban ALPHA - FPT", Status = 1, OrganizationId = 1, CreatedBy = 1, ModifiedBy = 1, CreatedDate = DateTimeOffset.UtcNow, ModifiedDate = DateTimeOffset.UtcNow },
                new Department { Id = 2, Name = "BETA", Description = "Phòng ban BETA - FPT", Status = 1, OrganizationId = 1, CreatedBy = 1, ModifiedBy = 1, CreatedDate = DateTimeOffset.UtcNow, ModifiedDate = DateTimeOffset.UtcNow },
                new Department { Id = 3, Name = "DELTA", Description = "Phòng ban DELTA - FPT", Status = 1, OrganizationId = 1, CreatedBy = 1, ModifiedBy = 1, CreatedDate = DateTimeOffset.UtcNow, ModifiedDate = DateTimeOffset.UtcNow },

                // Greenwich University Departments (3 phòng ban) - CreatedBy = ORG_LEADER (RoleId=6, UserId=18)
                new Department { Id = 4, Name = "ALPHA", Description = "Phòng ban ALPHA - Greenwich", Status = 1, OrganizationId = 2, CreatedBy = 18, ModifiedBy = 18, CreatedDate = DateTimeOffset.UtcNow, ModifiedDate = DateTimeOffset.UtcNow },
                new Department { Id = 5, Name = "BETA", Description = "Phòng ban BETA - Greenwich", Status = 1, OrganizationId = 2, CreatedBy = 18, ModifiedBy = 18, CreatedDate = DateTimeOffset.UtcNow, ModifiedDate = DateTimeOffset.UtcNow },
                new Department { Id = 6, Name = "DELTA", Description = "Phòng ban DELTA - Greenwich", Status = 1, OrganizationId = 2, CreatedBy = 18, ModifiedBy = 18, CreatedDate = DateTimeOffset.UtcNow, ModifiedDate = DateTimeOffset.UtcNow },

                // Polytechnic College Departments (3 phòng ban) - CreatedBy = ORG_LEADER (RoleId=13, UserId=25)
                new Department { Id = 7, Name = "ALPHA", Description = "Phòng ban ALPHA - Polytechnic", Status = 1, OrganizationId = 3, CreatedBy = 25, ModifiedBy = 25, CreatedDate = DateTimeOffset.UtcNow, ModifiedDate = DateTimeOffset.UtcNow },
                new Department { Id = 8, Name = "BETA", Description = "Phòng ban BETA - Polytechnic", Status = 1, OrganizationId = 3, CreatedBy = 25, ModifiedBy = 25, CreatedDate = DateTimeOffset.UtcNow, ModifiedDate = DateTimeOffset.UtcNow },
                new Department { Id = 9, Name = "DELTA", Description = "Phòng ban DELTA - Polytechnic", Status = 1, OrganizationId = 3, CreatedBy = 25, ModifiedBy = 25, CreatedDate = DateTimeOffset.UtcNow, ModifiedDate = DateTimeOffset.UtcNow }
            );
        }

        private static void SeedCategories(ModelBuilder modelBuilder)
        {
            var now = DateTimeOffset.UtcNow;
            var systemUserId = 1;

            var categories = new List<Category>();
            int nextCategoryId = 1;

            // Departments seeded earlier have Ids 1..9 (3 for each org)
            var departmentIds = new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 };

            foreach (var deptId in departmentIds)
            {
                // Báo cáo
                categories.Add(new Category
                {
                    Id = nextCategoryId++,
                    Name = "Báo cáo",
                    Description = "Báo cáo định kỳ hoặc đột xuất của các phòng ban",
                    Acronym = "BC",
                    Status = 1,
                    DeptId = deptId,
                    CreatedDate = now,
                    ModifiedDate = now,
                    CreatedBy = systemUserId,
                    ModifiedBy = systemUserId,
                    IsDeleted = false
                });

                // Hướng dẫn
                categories.Add(new Category
                {
                    Id = nextCategoryId++,
                    Name = "Hướng dẫn",
                    Description = "Tài liệu hướng dẫn, quy trình, quy định của phòng ban",
                    Acronym = "HD",
                    Status = 1,
                    DeptId = deptId,
                    CreatedDate = now,
                    ModifiedDate = now,
                    CreatedBy = systemUserId,
                    ModifiedBy = systemUserId,
                    IsDeleted = false
                });
            }

            modelBuilder.Entity<Category>().HasData(categories);
        }




       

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

            // Add 2 ADMIN_ORG users per organization
            // Org 1: ADMIN_ORG RoleId = 5, DeptId = 1
            users.Add(new AppUser
            {
                Id = userId++,
                UserName = "admin.org1.1",
                NormalizedUserName = "ADMIN.ORG1.1",
                Email = "admin.org1.1@fpt.edu.vn",
                NormalizedEmail = "ADMIN.ORG1.1@FPT.EDU.VN",
                EmailConfirmed = true,
                PasswordHash = hashedPassword,
                FirstName = "Admin",
                LastName = "Org1.1",
                Avatar = "https://example.com/avatar/admin-org1-1.png",
                Dob = new DateTime(1985, 1, 1),
                Gender = true,
                Status = 1,
                OrganizationId = 1,
                DeptId = 1,
                RoleId = 5,
                PhoneNumber = "0901111001",
                PhoneNumberConfirmed = true,
                CreatedDate = createdDate,
                ModifiedDate = createdDate,
                CreatedBy = 1,
                ModifiedBy = 1,
                IsDeleted = false,
                SecurityStamp = Guid.NewGuid().ToString(),
                ConcurrencyStamp = Guid.NewGuid().ToString()
            });

            

            // Org 2: ADMIN_ORG RoleId = 10, DeptId = 4
           

            users.Add(new AppUser
            {
                Id = userId++,
                UserName = "admin.org2.2",
                NormalizedUserName = "ADMIN.ORG2.2",
                Email = "admin.org2.2@greenwich.edu.vn",
                NormalizedEmail = "ADMIN.ORG2.2@GREENWICH.EDU.VN",
                EmailConfirmed = true,
                PasswordHash = hashedPassword,
                FirstName = "Admin",
                LastName = "Org2.2",
                Avatar = "https://example.com/avatar/admin-org2-2.png",
                Dob = new DateTime(1988, 4, 4),
                Gender = false,
                Status = 1,
                OrganizationId = 2,
                DeptId = 5,
                RoleId = 10,
                PhoneNumber = "0902222002",
                PhoneNumberConfirmed = true,
                CreatedDate = createdDate,
                ModifiedDate = createdDate,
                CreatedBy = 1,
                ModifiedBy = 1,
                IsDeleted = false,
                SecurityStamp = Guid.NewGuid().ToString(),
                ConcurrencyStamp = Guid.NewGuid().ToString()
            });

            // Org 3: ADMIN_ORG RoleId = 17, DeptIds = 7,8
            users.Add(new AppUser
            {
                Id = userId++,
                UserName = "admin.org3.1",
                NormalizedUserName = "ADMIN.ORG3.1",
                Email = "admin.org3.1@poly.edu.vn",
                NormalizedEmail = "ADMIN.ORG3.1@POLY.EDU.VN",
                EmailConfirmed = true,
                PasswordHash = hashedPassword,
                FirstName = "Admin",
                LastName = "Org3.1",
                Avatar = "https://example.com/avatar/admin-org3-1.png",
                Dob = new DateTime(1989, 5, 5),
                Gender = true,
                Status = 1,
                OrganizationId = 3,
                DeptId = 7,
                RoleId = 17,
                PhoneNumber = "0903333001",
                PhoneNumberConfirmed = true,
                CreatedDate = createdDate,
                ModifiedDate = createdDate,
                CreatedBy = 1,
                ModifiedBy = 1,
                IsDeleted = false,
                SecurityStamp = Guid.NewGuid().ToString(),
                ConcurrencyStamp = Guid.NewGuid().ToString()
            });

            users.Add(new AppUser
            {
                Id = userId++,
                UserName = "admin.org3.2",
                NormalizedUserName = "ADMIN.ORG3.2",
                Email = "admin.org3.2@poly.edu.vn",
                NormalizedEmail = "ADMIN.ORG3.2@POLY.EDU.VN",
                EmailConfirmed = true,
                PasswordHash = hashedPassword,
                FirstName = "Admin",
                LastName = "Org3.2",
                Avatar = "https://example.com/avatar/admin-org3-2.png",
                Dob = new DateTime(1990, 6, 6),
                Gender = false,
                Status = 1,
                OrganizationId = 3,
                DeptId = 8,
                RoleId = 17,
                PhoneNumber = "0903333002",
                PhoneNumberConfirmed = true,
                CreatedDate = createdDate,
                ModifiedDate = createdDate,
                CreatedBy = 1,
                ModifiedBy = 1,
                IsDeleted = false,
                SecurityStamp = Guid.NewGuid().ToString(),
                ConcurrencyStamp = Guid.NewGuid().ToString()
            });


            // ======================
            // ORG 3: Polytechnic - Full users
            // ======================

            // PRESIDENT for Polytechnic (Organization 3)
            users.Add(new AppUser
            {
                Id = userId++,
                UserName = "president.poly",
                NormalizedUserName = "PRESIDENT.POLY",
                Email = "president@poly.edu.vn",
                NormalizedEmail = "PRESIDENT@POLY.EDU.VN",
                EmailConfirmed = true,
                PasswordHash = hashedPassword,
                FirstName = "Nguyễn",
                LastName = "Chủ tịch",
                Avatar = "https://n.sinaimg.cn/sinacn10116/276/w840h1036/20190812/ca86-icapxph6319657.jpg",
                Dob = new DateTime(1970, 3, 3),
                Gender = true,
                Status = 1,
                OrganizationId = 3,
                DeptId = 7,
                RoleId = 18, // PRESIDENT (Polytechnic)
                PhoneNumber = "0900000003",
                PhoneNumberConfirmed = true,
                CreatedDate = createdDate,
                ModifiedDate = createdDate,
                CreatedBy = 1,
                ModifiedBy = 1,
                IsDeleted = false,
                SecurityStamp = Guid.NewGuid().ToString(),
                ConcurrencyStamp = Guid.NewGuid().ToString()
            });

            // ORG_LEADER for Polytechnic
            users.Add(new AppUser
            {
                Id = userId++,
                UserName = "org.leader.poly",
                NormalizedUserName = "ORG.LEADER.POLY",
                Email = "org.leader@poly.edu.vn",
                NormalizedEmail = "ORG.LEADER@POLY.EDU.VN",
                EmailConfirmed = true,
                PasswordHash = hashedPassword,
                FirstName = "Phạm Văn",
                LastName = "Quảng",
                Avatar = "https://n.sinaimg.cn/sinacn10116/276/w840h1036/20190812/ca86-icapxph6319657.jpg",
                Dob = new DateTime(1976, 9, 9),
                Gender = true,
                Status = 1,
                OrganizationId = 3,
                DeptId = 7,
                RoleId = 13, // ORG_LEADER (Polytechnic)
                PhoneNumber = "0901234700",
                PhoneNumberConfirmed = true,
                CreatedDate = createdDate,
                ModifiedDate = createdDate,
                CreatedBy = 1,
                ModifiedBy = 1,
                IsDeleted = false,
                SecurityStamp = Guid.NewGuid().ToString(),
                ConcurrencyStamp = Guid.NewGuid().ToString()
            });

            // DEPT_LEADERS for Polytechnic (3 departments: 7,8,9)
            string[] polyDeptNames = { "ALPHA", "BETA", "DELTA" };
            string[] polyDeptLeaderNames = { "Xuân", "Yến", "Zara" };
            for (int i = 0; i < 3; i++)
            {
                users.Add(new AppUser
                {
                    Id = userId++,
                    UserName = $"dept.leader.{polyDeptNames[i].ToLower()}.poly",
                    NormalizedUserName = $"DEPT.LEADER.{polyDeptNames[i]}.POLY",
                    Email = $"dept.leader.{polyDeptNames[i].ToLower()}@poly.edu.vn",
                    NormalizedEmail = $"DEPT.LEADER.{polyDeptNames[i]}@POLY.EDU.VN",
                    EmailConfirmed = true,
                    PasswordHash = hashedPassword,
                    FirstName = "Lê",
                    LastName = polyDeptLeaderNames[i],
                    Avatar = "https://n.sinaimg.cn/sinacn10116/276/w840h1036/20190812/ca86-icapxph6319657.jpg",
                    Dob = new DateTime(1980 + i, 6, 10),
                    Gender = i % 2 == 0,
                    Status = 1,
                    OrganizationId = 3,
                    DeptId = i + 7, // 7,8,9
                    RoleId = 14, // DEPT_LEADER (Polytechnic)
                    PhoneNumber = $"09012347{10 + i}",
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

            // DOC_HANDLERS for Polytechnic (2 per department = 6 users)
            string[] polyHandlerNames = { "Ân", "Bảo", "Chinh", "Duyên", "Em", "Giang" };
            int polyHandlerIndex = 0;
            for (int dept = 0; dept < 3; dept++)
            {
                for (int handler = 0; handler < 2; handler++)
                {
                    users.Add(new AppUser
                    {
                        Id = userId++,
                        UserName = $"handler.{polyDeptNames[dept].ToLower()}.{handler + 1}.poly",
                        NormalizedUserName = $"HANDLER.{polyDeptNames[dept]}.{handler + 1}.POLY",
                        Email = $"handler.{polyDeptNames[dept].ToLower()}.{handler + 1}@poly.edu.vn",
                        NormalizedEmail = $"HANDLER.{polyDeptNames[dept]}.{handler + 1}@POLY.EDU.VN",
                        EmailConfirmed = true,
                        PasswordHash = hashedPassword,
                        FirstName = "Ngô",
                        LastName = polyHandlerNames[polyHandlerIndex++],
                        Avatar = "https://n.sinaimg.cn/sinacn10116/276/w840h1036/20190812/ca86-icapxph6319657.jpg",
                        Dob = new DateTime(1987 + handler, dept + 3, 12),
                        Gender = handler % 2 == 0,
                        Status = 1,
                        OrganizationId = 3,
                        DeptId = dept + 7,
                        RoleId = 15, // DOC_HANDLER (Polytechnic)
                        PhoneNumber = $"09012348{dept * 2 + handler:00}",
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

            // DOC_OFFICER for Polytechnic
            users.Add(new AppUser
            {
                Id = userId++,
                UserName = "doc.officer.poly",
                NormalizedUserName = "DOC.OFFICER.POLY",
                Email = "doc.officer@poly.edu.vn",
                NormalizedEmail = "DOC.OFFICER@POLY.EDU.VN",
                EmailConfirmed = true,
                PasswordHash = hashedPassword,
                FirstName = "Huỳnh",
                LastName = "Tấn",
                Avatar = "https://n.sinaimg.cn/sinacn10116/276/w840h1036/20190812/ca86-icapxph6319657.jpg",
                Dob = new DateTime(1984, 11, 22),
                Gender = true,
                Status = 1,
                OrganizationId = 3,
                DeptId = 7,
                RoleId = 16, // DOC_OFFICER (Polytechnic)
                PhoneNumber = "0901234899",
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
