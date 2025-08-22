using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Project.Data.Migrations
{
    /// <inheritdoc />
    public partial class intDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "component_reference_template",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Element = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Acronym = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeleteAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_component_reference_template", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "document_transfers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrganizationId = table.Column<int>(type: "int", nullable: false),
                    DepartmentIds = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DocumentId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    UserIds = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OrganizationSenderId = table.Column<int>(type: "int", nullable: false),
                    SymbolNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Signer = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreatedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeleteAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_document_transfers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "email_request_queue",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Subject = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    MsgBody = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ToList = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CcList = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    BccList = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    RequestTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SentTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsHtml = table.Column<bool>(type: "bit", nullable: false),
                    Retry = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    NumberOfTimeRetried = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    Status = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ExpectedSendTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AttachmentsJson = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_email_request_queue", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "email_template",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Keyword = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Subject = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ToList = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CcList = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    BccList = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    MsgBody = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsHtml = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    Retry = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    AvailablePlaceholders = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_email_template", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "organizations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    CreatedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeleteAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_organizations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "permission",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeleteAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_permission", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "sign_now_accounts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrganizationId = table.Column<int>(type: "int", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    AuthorizationCode = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeleteAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sign_now_accounts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "departments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    OrganizationId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeleteAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_departments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_departments_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "organization_links",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Organization1Id = table.Column<int>(type: "int", nullable: false),
                    Organization2Id = table.Column<int>(type: "int", nullable: false),
                    LinkDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    Status = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    TerminatedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    CreatedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeleteAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_organization_links", x => x.Id);
                    table.ForeignKey(
                        name: "FK_organization_links_organizations_Organization1Id",
                        column: x => x.Organization1Id,
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_organization_links_organizations_Organization2Id",
                        column: x => x.Organization2Id,
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "role",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IsCustom = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    OrganizationId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeleteAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_role", x => x.Id);
                    table.ForeignKey(
                        name: "FK_role_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "tracking_books",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Status = table.Column<int>(type: "int", maxLength: 255, nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    StartNumber = table.Column<int>(type: "int", nullable: false),
                    DisplayOrderNumber = table.Column<int>(type: "int", nullable: false),
                    ResetBook = table.Column<bool>(type: "bit", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TemplateReferenceNumber = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    OrganizationId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeleteAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tracking_books", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tracking_books_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Acronym = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    DeptId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeleteAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_categories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_categories_departments_DeptId",
                        column: x => x.DeptId,
                        principalTable: "departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "role_claims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_role_claims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_role_claims_role_RoleId",
                        column: x => x.RoleId,
                        principalTable: "role",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "role_permission",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    PermissionName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    PermissionId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeleteAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_role_permission", x => x.Id);
                    table.ForeignKey(
                        name: "FK_role_permission_permission_PermissionId",
                        column: x => x.PermissionId,
                        principalTable: "permission",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_role_permission_role_RoleId",
                        column: x => x.RoleId,
                        principalTable: "role",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "user",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Avatar = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Dob = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Gender = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    Status = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    OrganizationId = table.Column<int>(type: "int", nullable: true),
                    DeptId = table.Column<int>(type: "int", nullable: true),
                    RoleId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeleteAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user", x => x.Id);
                    table.ForeignKey(
                        name: "FK_user_departments_DeptId",
                        column: x => x.DeptId,
                        principalTable: "departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_user_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_user_role_RoleId",
                        column: x => x.RoleId,
                        principalTable: "role",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "tracking_book_numbers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TrackingBookId = table.Column<int>(type: "int", nullable: false),
                    ExpriedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: true),
                    Number = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeleteAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tracking_book_numbers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tracking_book_numbers_tracking_books_TrackingBookId",
                        column: x => x.TrackingBookId,
                        principalTable: "tracking_books",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tracking_book_categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    TrackingBookId = table.Column<int>(type: "int", nullable: false),
                    CurrentNumber = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeleteAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tracking_book_categories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tracking_book_categories_categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tracking_book_categories_tracking_books_TrackingBookId",
                        column: x => x.TrackingBookId,
                        principalTable: "tracking_books",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "administrators",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    TrackingBookId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeleteAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_administrators", x => x.Id);
                    table.ForeignKey(
                        name: "FK_administrators_tracking_books_TrackingBookId",
                        column: x => x.TrackingBookId,
                        principalTable: "tracking_books",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_administrators_user_UserId",
                        column: x => x.UserId,
                        principalTable: "user",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "documents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Summary = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DocumentName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Urgency = table.Column<int>(type: "int", nullable: false),
                    Security = table.Column<int>(type: "int", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    ProcessingEndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ProcessingContent = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WorkflowId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    DeptId = table.Column<int>(type: "int", nullable: false),
                    OrganizationId = table.Column<int>(type: "int", nullable: false),
                    DocumentTransferId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeleteAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_documents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_documents_categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_documents_departments_DeptId",
                        column: x => x.DeptId,
                        principalTable: "departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_documents_document_transfers_DocumentTransferId",
                        column: x => x.DocumentTransferId,
                        principalTable: "document_transfers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_documents_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_documents_user_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "user",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "followers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    TrackingBookId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeleteAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_followers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_followers_tracking_books_TrackingBookId",
                        column: x => x.TrackingBookId,
                        principalTable: "tracking_books",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_followers_user_UserId",
                        column: x => x.UserId,
                        principalTable: "user",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "notifications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Message = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    RelatedEntityId = table.Column<int>(type: "int", nullable: true),
                    RelatedEntityType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Link = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeleteAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_notifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_notifications_user_UserId",
                        column: x => x.UserId,
                        principalTable: "user",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "organization_invitations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SenderOrganizationId = table.Column<int>(type: "int", nullable: false),
                    ReceiverOrganizationId = table.Column<int>(type: "int", nullable: false),
                    SenderUserId = table.Column<int>(type: "int", nullable: false),
                    ReceiverUserId = table.Column<int>(type: "int", nullable: true),
                    InvitationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    ExpiryDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    AcceptanceDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    Message = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    IsCheck = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeleteAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_organization_invitations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_organization_invitations_organizations_ReceiverOrganizationId",
                        column: x => x.ReceiverOrganizationId,
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_organization_invitations_organizations_SenderOrganizationId",
                        column: x => x.SenderOrganizationId,
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_organization_invitations_user_ReceiverUserId",
                        column: x => x.ReceiverUserId,
                        principalTable: "user",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_organization_invitations_user_SenderUserId",
                        column: x => x.SenderUserId,
                        principalTable: "user",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "refresh_tokens",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Token = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    JwtId = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Expires = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Created = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Revoked = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    ReplacedByToken = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ReasonRevoked = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    CreatedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeleteAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_refresh_tokens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_refresh_tokens_user_UserId",
                        column: x => x.UserId,
                        principalTable: "user",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "user_claims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_claims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_user_claims_user_UserId",
                        column: x => x.UserId,
                        principalTable: "user",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "user_logins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_logins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_user_logins_user_UserId",
                        column: x => x.UserId,
                        principalTable: "user",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "user_permission",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PermissionId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ProvideUser = table.Column<int>(type: "int", nullable: false),
                    FromDatetime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ToDatetime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsForever = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    IsExpired = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeleteAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_permission", x => x.Id);
                    table.ForeignKey(
                        name: "FK_user_permission_permission_PermissionId",
                        column: x => x.PermissionId,
                        principalTable: "permission",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_user_permission_user_ProvideUser",
                        column: x => x.ProvideUser,
                        principalTable: "user",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_user_permission_user_UserId",
                        column: x => x.UserId,
                        principalTable: "user",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "user_tokens",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_tokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_user_tokens_user_UserId",
                        column: x => x.UserId,
                        principalTable: "user",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "document_tracking_books",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DocumentId = table.Column<int>(type: "int", nullable: false),
                    TrackingBookId = table.Column<int>(type: "int", nullable: false),
                    PublishDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    ArriveDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    NumberPage = table.Column<int>(type: "int", nullable: true),
                    Signer = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    ValueReferenceNumber = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ReceiversInfor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeleteAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_document_tracking_books", x => x.Id);
                    table.CheckConstraint("CK_DocumentTrackingBook_ValidAuditUsers", "CreatedBy > 0 AND ModifiedBy > 0");
                    table.CheckConstraint("CK_DocumentTrackingBook_ValidForeignKeys", "DocumentId > 0 AND TrackingBookId > 0");
                    table.CheckConstraint("CK_DocumentTrackingBook_ValidNumbers", "NumberPage IS NULL OR NumberPage > 0");
                    table.ForeignKey(
                        name: "FK_document_tracking_books_documents_DocumentId",
                        column: x => x.DocumentId,
                        principalTable: "documents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_document_tracking_books_tracking_books_TrackingBookId",
                        column: x => x.TrackingBookId,
                        principalTable: "tracking_books",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "documents_shared",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DocumentId = table.Column<int>(type: "int", nullable: true),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    IsViewable = table.Column<bool>(type: "bit", nullable: false),
                    IsEditable = table.Column<bool>(type: "bit", nullable: false),
                    IsDeletable = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeleteAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_documents_shared", x => x.Id);
                    table.ForeignKey(
                        name: "FK_documents_shared_documents_DocumentId",
                        column: x => x.DocumentId,
                        principalTable: "documents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_documents_shared_user_UserId",
                        column: x => x.UserId,
                        principalTable: "user",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "file_uploads",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DocumentId = table.Column<int>(type: "int", nullable: false),
                    Version = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Path = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EncryptedFileName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FileSize = table.Column<long>(type: "bigint", nullable: false),
                    IsRelatedDoc = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    IsEncryptedFile = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    EncryptedKey = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AppUserId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeleteAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_file_uploads", x => x.Id);
                    table.ForeignKey(
                        name: "FK_file_uploads_documents_DocumentId",
                        column: x => x.DocumentId,
                        principalTable: "documents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_file_uploads_user_AppUserId",
                        column: x => x.AppUserId,
                        principalTable: "user",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "sign_documents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DocumentId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SingNowDocumentId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    isCompleted = table.Column<bool>(type: "bit", nullable: true, defaultValue: false),
                    FileId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeleteAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sign_documents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_sign_documents_documents_DocumentId",
                        column: x => x.DocumentId,
                        principalTable: "documents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_sign_documents_user_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "user",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "invitation_tokens",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Token = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    InvitationId = table.Column<int>(type: "int", nullable: false),
                    SenderUserId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsUsed = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    UsedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UsedBy = table.Column<int>(type: "int", nullable: true),
                    InvitationType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValue: "OrganizationLink")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_invitation_tokens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_invitation_tokens_organization_invitations_InvitationId",
                        column: x => x.InvitationId,
                        principalTable: "organization_invitations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_invitation_tokens_user_SenderUserId",
                        column: x => x.SenderUserId,
                        principalTable: "user",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_invitation_tokens_user_UsedBy",
                        column: x => x.UsedBy,
                        principalTable: "user",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "documents_process",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Status = table.Column<int>(type: "int", maxLength: 50, nullable: true),
                    DocumentName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TargetName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    request = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    DocumentShareId = table.Column<int>(type: "int", nullable: false),
                    AppUserId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeleteAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_documents_process", x => x.Id);
                    table.ForeignKey(
                        name: "FK_documents_process_documents_shared_DocumentShareId",
                        column: x => x.DocumentShareId,
                        principalTable: "documents_shared",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_documents_process_user_AppUserId",
                        column: x => x.AppUserId,
                        principalTable: "user",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "component_reference_template",
                columns: new[] { "Id", "Acronym", "CreatedBy", "CreatedDate", "DeleteAt", "Element", "ModifiedBy", "ModifiedDate" },
                values: new object[,]
                {
                    { 1, "[stt]", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Số thứ tự", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { 2, "[hinhthucvanban]", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Hình thức văn bản", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { 3, "[donvi]", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Đơn vị", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { 4, "[nam]", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Năm", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) }
                });

            migrationBuilder.InsertData(
                table: "organizations",
                columns: new[] { "Id", "CreatedBy", "CreatedDate", "DeleteAt", "Description", "ModifiedBy", "ModifiedDate", "Name", "Status" },
                values: new object[,]
                {
                    { 1, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Đại học FPT", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "FPT University", 1 },
                    { 2, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Đại học Greenwich", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Greenwich University", 1 }
                });

            migrationBuilder.InsertData(
                table: "permission",
                columns: new[] { "Id", "Code", "CreatedBy", "CreatedDate", "DeleteAt", "Description", "DisplayName", "ModifiedBy", "ModifiedDate" },
                values: new object[,]
                {
                    { 1, "CREATE_DOCUMENT", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Quyền tạo mới văn bản", "Tạo mới văn bản", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { 2, "VIEW_DOCUMENT", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Quyền xem văn bản", "Xem văn bản", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { 3, "EDIT_DOCUMENT", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Quyền chỉnh sửa văn bản", "Chỉnh sửa văn bản", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { 4, "DELETE_DOCUMENT", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Quyền xóa văn bản", "Xóa văn bản", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { 5, "SUBMIT_DOCUMENT", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Quyền trình văn bản lên cấp cao hơn", "Trình văn bản lên cấp cao hơn", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { 6, "PROCESS_DOCUMENT", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Quyền Xử lý văn bản", "Xử lý văn bản", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { 7, "SIGN_FINAL_DOCUMENT", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Quyền ký chính văn bản", "Ký chính văn bản", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { 8, "SIGN_DOCUMENT", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Quyền ký phụ văn bản", "Ký phụ văn bản", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { 9, "PUBLISH_DOCUMENT", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Quyền ban hành, gửi văn bản", "Ban hành, gửi văn bản", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { 10, "CREATE_DOC_BOOK", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Quyền tạo sổ công văn", "Tạo sổ công văn", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { 11, "VIEW_DOC_BOOK", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Quyền xem sổ công văn", "Xem sổ công văn", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { 12, "EDIT_DOC_BOOK", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Quyền chỉnh sửa sổ công văn", "Chỉnh sửa sổ công", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { 13, "FOLLOW_DOC_BOOK", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Quyền theo dõi sổ công văn", "Theo dõi sổ công văn", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { 14, "WRITE_DOC_BOOK", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Quyền ghi văn bản vào sổ công văn", "Ghi văn bản vào sổ công văn", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { 15, "VIEW_WORKFLOW", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Quyền xem luồng quy trình", "Xem luồng quy trình", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { 16, "APPLY_WORKFLOW", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Quyền triển khai luồng quy trình", "Triển khai luồng quy trình", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { 17, "EDIT_WORKFLOW", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Quyền chỉnh sửa luồng quy trình", "Chỉnh sửa luồng quy trình", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { 18, "DELETE_WORKFLOW", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Quyền xóa luồng quy trình", "Xóa luồng quy trình", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { 19, "CREATE_BPMN", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Quyền tạo mới biểu đồ quy trình", "Tạo mới biểu đồ quy trình", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { 20, "EDIT_BPMN", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Quyền chỉnh sửa biểu đồ quy trình", "Chỉnh sửa biểu đồ quy trình", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { 21, "DELETE_BPMN", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Quyền xóa biểu đồ quy trình", "Xóa biểu đồ quy trình", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { 22, "DELEGATE_PROCESS", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Quyền ủy quyền cho người dưới mình một cấp", "Ủy quyền cho người dưới mình một cấp", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { 23, "INVITE_ORGANIZATION", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Quyền cho phép mời đơn vị khác liên kết", "Cho phép mời đơn vị khác liên kết", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { 24, "ACCEPT_INVITE", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Quyền chấp nhận yêu cầu liên kết đơn vị", "Chấp nhận yêu cầu liên kết đơn vị", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { 25, "VIEW_BPMN", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Quyền xem biểu đồ quy trình", "Xem biểu đồ quy trình", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) }
                });

            migrationBuilder.InsertData(
                table: "sign_now_accounts",
                columns: new[] { "Id", "AuthorizationCode", "CreatedBy", "CreatedDate", "DeleteAt", "ModifiedBy", "ModifiedDate", "OrganizationId", "Password", "UserName" },
                values: new object[] { 1, "MDYxMTczNjY5MDU2YjA0ZmI3OGQ0ZTdlYzQzMjc4ZjU6MmIyMmI5ZmZlYjdhMDY3ZmE1ODVmYTRiOTg0N2ZjZWI=", 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 105, DateTimeKind.Unspecified).AddTicks(8451), new TimeSpan(0, 0, 0, 0, 0)), null, 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 105, DateTimeKind.Unspecified).AddTicks(8452), new TimeSpan(0, 0, 0, 0, 0)), 1, "Nam@18092003", "namqdhe176026@fpt.edu.vn" });

            migrationBuilder.InsertData(
                table: "departments",
                columns: new[] { "Id", "CreatedBy", "CreatedDate", "DeleteAt", "Description", "ModifiedBy", "ModifiedDate", "Name", "OrganizationId", "Status" },
                values: new object[,]
                {
                    { 1, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Phòng ban ALPHA - FPT", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "ALPHA", 1, 1 },
                    { 2, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Phòng ban BETA - FPT", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "BETA", 1, 1 },
                    { 3, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Phòng ban DELTA - FPT", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "DELTA", 1, 1 },
                    { 4, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Phòng ban ALPHA - Greenwich", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "ALPHA", 2, 1 },
                    { 5, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Phòng ban BETA - Greenwich", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "BETA", 2, 1 },
                    { 6, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Phòng ban DELTA - Greenwich", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "DELTA", 2, 1 }
                });

            migrationBuilder.InsertData(
                table: "organization_links",
                columns: new[] { "Id", "CreatedBy", "CreatedDate", "DeleteAt", "LinkDate", "ModifiedBy", "ModifiedDate", "Organization1Id", "Organization2Id", "TerminatedDate" },
                values: new object[] { 1, 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 105, DateTimeKind.Unspecified).AddTicks(8349), new TimeSpan(0, 0, 0, 0, 0)), null, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 105, DateTimeKind.Unspecified).AddTicks(8349), new TimeSpan(0, 0, 0, 0, 0)), 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 105, DateTimeKind.Unspecified).AddTicks(8349), new TimeSpan(0, 0, 0, 0, 0)), 1, 2, null });

            migrationBuilder.InsertData(
                table: "role",
                columns: new[] { "Id", "ConcurrencyStamp", "CreatedBy", "CreatedDate", "DeleteAt", "Description", "DisplayName", "IsCustom", "ModifiedBy", "ModifiedDate", "Name", "NormalizedName", "OrganizationId" },
                values: new object[,]
                {
                    { 1, null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Trưởng đơn vị", "Trưởng đơn vị", true, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "ORG_LEADER", null, 1 },
                    { 2, null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Trưởng phòng ban", "Trưởng phòng ban", true, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "DEPT_LEADER", null, 1 },
                    { 3, null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Chuyên viên", "Chuyên viên", true, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "DOC_HANDLER", null, 1 },
                    { 4, null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Văn thư", "Văn thư", true, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "DOC_OFFICER", null, 1 },
                    { 5, null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Admin đơn vị", "Admin đơn vị", true, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "ADMIN_ORG", null, 1 },
                    { 6, null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Trưởng đơn vị", "Trưởng đơn vị", true, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "ORG_LEADER", null, 2 },
                    { 7, null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Trưởng phòng ban", "Trưởng phòng ban", true, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "DEPT_LEADER", null, 2 },
                    { 8, null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Chuyên viên", "Chuyên viên", true, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "DOC_HANDLER", null, 2 },
                    { 9, null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Văn thư", "Văn thư", true, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "DOC_OFFICER", null, 2 },
                    { 10, null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Admin đơn vị", "Admin đơn vị", true, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "ADMIN_ORG", null, 2 }
                });

            migrationBuilder.InsertData(
                table: "tracking_books",
                columns: new[] { "Id", "CreatedBy", "CreatedDate", "DeleteAt", "DisplayOrderNumber", "EndDate", "ModifiedBy", "ModifiedDate", "Name", "OrganizationId", "ResetBook", "StartDate", "StartNumber", "Status", "TemplateReferenceNumber", "Type" },
                values: new object[,]
                {
                    { 1, 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 105, DateTimeKind.Unspecified).AddTicks(8163), new TimeSpan(0, 0, 0, 0, 0)), null, 1, new DateTime(2025, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 105, DateTimeKind.Unspecified).AddTicks(8180), new TimeSpan(0, 0, 0, 0, 0)), "Sổ công văn đến năm 2025 - FPT University", 1, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 2, null, 1 },
                    { 2, 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 105, DateTimeKind.Unspecified).AddTicks(8185), new TimeSpan(0, 0, 0, 0, 0)), null, 1, new DateTime(2025, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 105, DateTimeKind.Unspecified).AddTicks(8186), new TimeSpan(0, 0, 0, 0, 0)), "Sổ công văn đi năm 2025 - FPT University", 1, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 2, null, 2 },
                    { 3, 18, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 105, DateTimeKind.Unspecified).AddTicks(8190), new TimeSpan(0, 0, 0, 0, 0)), null, 1, new DateTime(2025, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), 18, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 105, DateTimeKind.Unspecified).AddTicks(8191), new TimeSpan(0, 0, 0, 0, 0)), "Sổ công văn đến năm 2025 - Greenwich University", 2, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 2, null, 1 }
                });

            migrationBuilder.InsertData(
                table: "categories",
                columns: new[] { "Id", "Acronym", "CreatedBy", "CreatedDate", "DeleteAt", "DeptId", "Description", "ModifiedBy", "ModifiedDate", "Name", "Status" },
                values: new object[,]
                {
                    { 1, "CVĐ", 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 105, DateTimeKind.Unspecified).AddTicks(7859), new TimeSpan(0, 0, 0, 0, 0)), null, 1, "Công văn từ cơ quan cấp trên hoặc đơn vị khác gửi đến", 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 105, DateTimeKind.Unspecified).AddTicks(7859), new TimeSpan(0, 0, 0, 0, 0)), "Công văn đến", 1 },
                    { 2, "CVD", 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 105, DateTimeKind.Unspecified).AddTicks(7859), new TimeSpan(0, 0, 0, 0, 0)), null, 2, "Công văn do đơn vị soạn thảo và gửi đi", 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 105, DateTimeKind.Unspecified).AddTicks(7859), new TimeSpan(0, 0, 0, 0, 0)), "Công văn đi", 1 },
                    { 3, "BC", 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 105, DateTimeKind.Unspecified).AddTicks(7859), new TimeSpan(0, 0, 0, 0, 0)), null, 3, "Báo cáo định kỳ hoặc đột xuất của các phòng ban", 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 105, DateTimeKind.Unspecified).AddTicks(7859), new TimeSpan(0, 0, 0, 0, 0)), "Báo cáo", 1 },
                    { 4, "CVĐ", 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 105, DateTimeKind.Unspecified).AddTicks(7859), new TimeSpan(0, 0, 0, 0, 0)), null, 4, "Công văn từ cơ quan cấp trên hoặc đơn vị khác gửi đến", 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 105, DateTimeKind.Unspecified).AddTicks(7859), new TimeSpan(0, 0, 0, 0, 0)), "Công văn đến", 1 },
                    { 5, "CVD", 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 105, DateTimeKind.Unspecified).AddTicks(7859), new TimeSpan(0, 0, 0, 0, 0)), null, 5, "Công văn do đơn vị soạn thảo và gửi đi", 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 105, DateTimeKind.Unspecified).AddTicks(7859), new TimeSpan(0, 0, 0, 0, 0)), "Công văn đi", 1 },
                    { 6, "BC", 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 105, DateTimeKind.Unspecified).AddTicks(7859), new TimeSpan(0, 0, 0, 0, 0)), null, 6, "Báo cáo định kỳ hoặc đột xuất của các phòng ban", 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 105, DateTimeKind.Unspecified).AddTicks(7859), new TimeSpan(0, 0, 0, 0, 0)), "Báo cáo", 1 }
                });

            migrationBuilder.InsertData(
                table: "role_permission",
                columns: new[] { "Id", "CreatedBy", "CreatedDate", "DeleteAt", "ModifiedBy", "ModifiedDate", "PermissionId", "PermissionName", "RoleId", "RoleName" },
                values: new object[,]
                {
                    { 1, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1, "CREATE_DOCUMENT", 1, "ORG_LEADER" },
                    { 2, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 2, "VIEW_DOCUMENT", 1, "ORG_LEADER" },
                    { 3, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 3, "EDIT_DOCUMENT", 1, "ORG_LEADER" },
                    { 4, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 4, "DELETE_DOCUMENT", 1, "ORG_LEADER" },
                    { 5, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 5, "SUBMIT_DOCUMENT", 1, "ORG_LEADER" },
                    { 6, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 6, "PROCESS_DOCUMENT", 1, "ORG_LEADER" },
                    { 7, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 7, "SIGN_FINAL_DOCUMENT", 1, "ORG_LEADER" },
                    { 8, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 20, "DELEGATE_PROCESS", 1, "ORG_LEADER" },
                    { 9, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 21, "INVITE_ORGANIZATION", 1, "ORG_LEADER" },
                    { 10, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 22, "ACCEPT_INVITE", 1, "ORG_LEADER" },
                    { 11, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1, "CREATE_DOCUMENT", 2, "DEPT_LEADER" },
                    { 12, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 2, "VIEW_DOCUMENT", 2, "DEPT_LEADER" },
                    { 13, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 3, "EDIT_DOCUMENT", 2, "DEPT_LEADER" },
                    { 14, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 4, "DELETE_DOCUMENT", 2, "DEPT_LEADER" },
                    { 15, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 5, "SUBMIT_DOCUMENT", 2, "DEPT_LEADER" },
                    { 16, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 6, "PROCESS_DOCUMENT", 2, "DEPT_LEADER" },
                    { 17, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 8, "SIGN_DOCUMENT", 2, "DEPT_LEADER" },
                    { 18, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1, "CREATE_DOCUMENT", 3, "DOC_HANDLER" },
                    { 19, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 2, "VIEW_DOCUMENT", 3, "DOC_HANDLER" },
                    { 20, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 3, "EDIT_DOCUMENT", 3, "DOC_HANDLER" },
                    { 21, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 4, "DELETE_DOCUMENT", 3, "DOC_HANDLER" },
                    { 22, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 5, "SUBMIT_DOCUMENT", 3, "DOC_HANDLER" },
                    { 23, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 6, "PROCESS_DOCUMENT", 3, "DOC_HANDLER" },
                    { 24, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 9, "PUBLISH_DOCUMENT", 4, "DOC_OFFICER" },
                    { 25, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 10, "CREATE_DOC_BOOK", 4, "DOC_OFFICER" },
                    { 26, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 11, "VIEW_DOC_BOOK", 4, "DOC_OFFICER" },
                    { 27, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 12, "EDIT_DOC_BOOK", 4, "DOC_OFFICER" },
                    { 28, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 14, "WRITE_DOC_BOOK", 4, "DOC_OFFICER" },
                    { 29, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 15, "VIEW_WORKFLOW", 5, "ADMIN_ORG" },
                    { 30, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 16, "APPLY_WORKFLOW", 5, "ADMIN_ORG" },
                    { 31, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 17, "EDIT_WORKFLOW", 5, "ADMIN_ORG" },
                    { 32, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 18, "DELETE_WORKFLOW", 5, "ADMIN_ORG" },
                    { 33, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 19, "CREATE_BPMN", 5, "ADMIN_ORG" },
                    { 34, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 20, "EDIT_BPMN", 5, "ADMIN_ORG" },
                    { 35, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 21, "DELETE_BPMN", 5, "ADMIN_ORG" },
                    { 36, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 25, "VIEW_BPMN", 5, "ADMIN_ORG" },
                    { 37, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1, "CREATE_DOCUMENT", 6, "ORG_LEADER" },
                    { 38, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 2, "VIEW_DOCUMENT", 6, "ORG_LEADER" },
                    { 39, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 3, "EDIT_DOCUMENT", 6, "ORG_LEADER" },
                    { 40, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 4, "DELETE_DOCUMENT", 6, "ORG_LEADER" },
                    { 41, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 5, "SUBMIT_DOCUMENT", 6, "ORG_LEADER" },
                    { 42, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 6, "PROCESS_DOCUMENT", 6, "ORG_LEADER" },
                    { 43, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 7, "SIGN_FINAL_DOCUMENT", 6, "ORG_LEADER" },
                    { 44, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 20, "DELEGATE_PROCESS", 6, "ORG_LEADER" },
                    { 45, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 21, "INVITE_ORGANIZATION", 6, "ORG_LEADER" },
                    { 46, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 22, "ACCEPT_INVITE", 6, "ORG_LEADER" },
                    { 47, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1, "CREATE_DOCUMENT", 7, "DEPT_LEADER" },
                    { 48, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 2, "VIEW_DOCUMENT", 7, "DEPT_LEADER" },
                    { 49, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 3, "EDIT_DOCUMENT", 7, "DEPT_LEADER" },
                    { 50, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 4, "DELETE_DOCUMENT", 7, "DEPT_LEADER" },
                    { 51, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 5, "SUBMIT_DOCUMENT", 7, "DEPT_LEADER" },
                    { 52, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 6, "PROCESS_DOCUMENT", 7, "DEPT_LEADER" },
                    { 53, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 8, "SIGN_DOCUMENT", 7, "DEPT_LEADER" },
                    { 54, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1, "CREATE_DOCUMENT", 8, "DOC_HANDLER" },
                    { 55, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 2, "VIEW_DOCUMENT", 8, "DOC_HANDLER" },
                    { 56, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 3, "EDIT_DOCUMENT", 8, "DOC_HANDLER" },
                    { 57, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 4, "DELETE_DOCUMENT", 8, "DOC_HANDLER" },
                    { 58, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 5, "SUBMIT_DOCUMENT", 8, "DOC_HANDLER" },
                    { 59, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 6, "PROCESS_DOCUMENT", 8, "DOC_HANDLER" },
                    { 60, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 9, "PUBLISH_DOCUMENT", 9, "DOC_OFFICER" },
                    { 61, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 10, "CREATE_DOC_BOOK", 9, "DOC_OFFICER" },
                    { 62, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 11, "VIEW_DOC_BOOK", 9, "DOC_OFFICER" },
                    { 63, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 12, "EDIT_DOC_BOOK", 9, "DOC_OFFICER" },
                    { 64, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 14, "WRITE_DOC_BOOK", 9, "DOC_OFFICER" },
                    { 65, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 15, "VIEW_WORKFLOW", 10, "ADMIN_ORG" },
                    { 66, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 16, "APPLY_WORKFLOW", 10, "ADMIN_ORG" },
                    { 67, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 17, "EDIT_WORKFLOW", 10, "ADMIN_ORG" },
                    { 68, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 18, "DELETE_WORKFLOW", 10, "ADMIN_ORG" },
                    { 69, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 19, "CREATE_BPMN", 10, "ADMIN_ORG" },
                    { 70, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 20, "EDIT_BPMN", 10, "ADMIN_ORG" },
                    { 71, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 21, "DELETE_BPMN", 10, "ADMIN_ORG" },
                    { 72, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 25, "VIEW_BPMN", 10, "ADMIN_ORG" }
                });

            migrationBuilder.InsertData(
                table: "user",
                columns: new[] { "Id", "AccessFailedCount", "Avatar", "ConcurrencyStamp", "CreatedBy", "CreatedDate", "DeleteAt", "DeptId", "Dob", "Email", "EmailConfirmed", "FirstName", "Gender", "LastName", "LockoutEnabled", "LockoutEnd", "ModifiedBy", "ModifiedDate", "NormalizedEmail", "NormalizedUserName", "OrganizationId", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RoleId", "SecurityStamp", "Status", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { 1, 0, "https://n.sinaimg.cn/sinacn10116/276/w840h1036/20190812/ca86-icapxph6319657.jpg", "d7325c65-8815-48ad-9ae8-9b0802055852", 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 44, DateTimeKind.Unspecified).AddTicks(8421), new TimeSpan(0, 0, 0, 0, 0)), null, 1, new DateTime(1975, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "truongkunnn1@gmail.com", true, "Nguyễn Văn", true, "An", false, null, 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 44, DateTimeKind.Unspecified).AddTicks(8421), new TimeSpan(0, 0, 0, 0, 0)), "TRUONGKUNNN1@GMAIL.COM", "ORG.LEADER.FPT", 1, "AQAAAAIAAYagAAAAEOwpqOFFHzPsRmqthGI/aw46VZ6WZ4Wy6AGpWfMMAEfTLmWkCIO2Fcud26Q5Up0O4A==", "0901234567", true, 1, "0ab7c25e-d374-4003-b59d-5450146752bd", 1, false, "org.leader.fpt" },
                    { 2, 0, "https://n.sinaimg.cn/sinacn10116/276/w840h1036/20190812/ca86-icapxph6319657.jpg", "2d418cea-768c-4ef0-8fb5-d08d07d5c9bc", 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 44, DateTimeKind.Unspecified).AddTicks(8421), new TimeSpan(0, 0, 0, 0, 0)), null, 1, new DateTime(1978, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "dept.leader.alpha@fpt.edu.vn", true, "Trần Văn", true, "Bình", false, null, 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 44, DateTimeKind.Unspecified).AddTicks(8421), new TimeSpan(0, 0, 0, 0, 0)), "DEPT.LEADER.ALPHA@FPT.EDU.VN", "DEPT.LEADER.ALPHA.FPT", 1, "AQAAAAIAAYagAAAAEOwpqOFFHzPsRmqthGI/aw46VZ6WZ4Wy6AGpWfMMAEfTLmWkCIO2Fcud26Q5Up0O4A==", "0901234568", true, 2, "c3adb94f-c42b-456b-b333-5836a7805efd", 1, false, "dept.leader.alpha.fpt" }
                });

            migrationBuilder.InsertData(
                table: "user",
                columns: new[] { "Id", "AccessFailedCount", "Avatar", "ConcurrencyStamp", "CreatedBy", "CreatedDate", "DeleteAt", "DeptId", "Dob", "Email", "EmailConfirmed", "FirstName", "LastName", "LockoutEnabled", "LockoutEnd", "ModifiedBy", "ModifiedDate", "NormalizedEmail", "NormalizedUserName", "OrganizationId", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RoleId", "SecurityStamp", "Status", "TwoFactorEnabled", "UserName" },
                values: new object[] { 3, 0, "https://n.sinaimg.cn/sinacn10116/276/w840h1036/20190812/ca86-icapxph6319657.jpg", "571e62e1-c8ff-4b44-b6bc-18faec787bd1", 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 44, DateTimeKind.Unspecified).AddTicks(8421), new TimeSpan(0, 0, 0, 0, 0)), null, 2, new DateTime(1979, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "dept.leader.beta@fpt.edu.vn", true, "Trần Văn", "Cường", false, null, 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 44, DateTimeKind.Unspecified).AddTicks(8421), new TimeSpan(0, 0, 0, 0, 0)), "DEPT.LEADER.BETA@FPT.EDU.VN", "DEPT.LEADER.BETA.FPT", 1, "AQAAAAIAAYagAAAAEOwpqOFFHzPsRmqthGI/aw46VZ6WZ4Wy6AGpWfMMAEfTLmWkCIO2Fcud26Q5Up0O4A==", "0901234569", true, 2, "987045e5-67b5-48f0-8d2a-4b1faa12fc37", 1, false, "dept.leader.beta.fpt" });

            migrationBuilder.InsertData(
                table: "user",
                columns: new[] { "Id", "AccessFailedCount", "Avatar", "ConcurrencyStamp", "CreatedBy", "CreatedDate", "DeleteAt", "DeptId", "Dob", "Email", "EmailConfirmed", "FirstName", "Gender", "LastName", "LockoutEnabled", "LockoutEnd", "ModifiedBy", "ModifiedDate", "NormalizedEmail", "NormalizedUserName", "OrganizationId", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RoleId", "SecurityStamp", "Status", "TwoFactorEnabled", "UserName" },
                values: new object[] { 4, 0, "https://n.sinaimg.cn/sinacn10116/276/w840h1036/20190812/ca86-icapxph6319657.jpg", "e0b08d88-adbc-490a-b502-8d29e0f2d17e", 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 44, DateTimeKind.Unspecified).AddTicks(8421), new TimeSpan(0, 0, 0, 0, 0)), null, 3, new DateTime(1980, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "dept.leader.delta@fpt.edu.vn", true, "Trần Văn", true, "Dũng", false, null, 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 44, DateTimeKind.Unspecified).AddTicks(8421), new TimeSpan(0, 0, 0, 0, 0)), "DEPT.LEADER.DELTA@FPT.EDU.VN", "DEPT.LEADER.DELTA.FPT", 1, "AQAAAAIAAYagAAAAEOwpqOFFHzPsRmqthGI/aw46VZ6WZ4Wy6AGpWfMMAEfTLmWkCIO2Fcud26Q5Up0O4A==", "09012345610", true, 2, "ba71d748-aa51-42d2-a811-916589f1257e", 1, false, "dept.leader.delta.fpt" });

            migrationBuilder.InsertData(
                table: "user",
                columns: new[] { "Id", "AccessFailedCount", "Avatar", "ConcurrencyStamp", "CreatedBy", "CreatedDate", "DeleteAt", "DeptId", "Dob", "Email", "EmailConfirmed", "FirstName", "LastName", "LockoutEnabled", "LockoutEnd", "ModifiedBy", "ModifiedDate", "NormalizedEmail", "NormalizedUserName", "OrganizationId", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RoleId", "SecurityStamp", "Status", "TwoFactorEnabled", "UserName" },
                values: new object[] { 5, 0, "https://n.sinaimg.cn/sinacn10116/276/w840h1036/20190812/ca86-icapxph6319657.jpg", "ee0c3dd6-3f6b-4cd8-bb18-10a2a14078f6", 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 44, DateTimeKind.Unspecified).AddTicks(8421), new TimeSpan(0, 0, 0, 0, 0)), null, 1, new DateTime(1985, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "handler.alpha.1@fpt.edu.vn", true, "Lê Thị", "Hương", false, null, 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 44, DateTimeKind.Unspecified).AddTicks(8421), new TimeSpan(0, 0, 0, 0, 0)), "HANDLER.ALPHA.1@FPT.EDU.VN", "HANDLER.ALPHA.1.FPT", 1, "AQAAAAIAAYagAAAAEOwpqOFFHzPsRmqthGI/aw46VZ6WZ4Wy6AGpWfMMAEfTLmWkCIO2Fcud26Q5Up0O4A==", "0901234570", true, 3, "44731704-bdf2-45b7-9757-d2bb31a150cd", 1, false, "handler.alpha.1.fpt" });

            migrationBuilder.InsertData(
                table: "user",
                columns: new[] { "Id", "AccessFailedCount", "Avatar", "ConcurrencyStamp", "CreatedBy", "CreatedDate", "DeleteAt", "DeptId", "Dob", "Email", "EmailConfirmed", "FirstName", "Gender", "LastName", "LockoutEnabled", "LockoutEnd", "ModifiedBy", "ModifiedDate", "NormalizedEmail", "NormalizedUserName", "OrganizationId", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RoleId", "SecurityStamp", "Status", "TwoFactorEnabled", "UserName" },
                values: new object[] { 6, 0, "https://n.sinaimg.cn/sinacn10116/276/w840h1036/20190812/ca86-icapxph6319657.jpg", "c9bd4fa7-4bae-4746-b67a-6c4cbf3248f1", 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 44, DateTimeKind.Unspecified).AddTicks(8421), new TimeSpan(0, 0, 0, 0, 0)), null, 1, new DateTime(1986, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "handler.alpha.2@fpt.edu.vn", true, "Lê Thị", true, "Lan", false, null, 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 44, DateTimeKind.Unspecified).AddTicks(8421), new TimeSpan(0, 0, 0, 0, 0)), "HANDLER.ALPHA.2@FPT.EDU.VN", "HANDLER.ALPHA.2.FPT", 1, "AQAAAAIAAYagAAAAEOwpqOFFHzPsRmqthGI/aw46VZ6WZ4Wy6AGpWfMMAEfTLmWkCIO2Fcud26Q5Up0O4A==", "0901234571", true, 3, "fb252127-b455-4a34-8654-9ffa82771d1b", 1, false, "handler.alpha.2.fpt" });

            migrationBuilder.InsertData(
                table: "user",
                columns: new[] { "Id", "AccessFailedCount", "Avatar", "ConcurrencyStamp", "CreatedBy", "CreatedDate", "DeleteAt", "DeptId", "Dob", "Email", "EmailConfirmed", "FirstName", "LastName", "LockoutEnabled", "LockoutEnd", "ModifiedBy", "ModifiedDate", "NormalizedEmail", "NormalizedUserName", "OrganizationId", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RoleId", "SecurityStamp", "Status", "TwoFactorEnabled", "UserName" },
                values: new object[] { 7, 0, "https://n.sinaimg.cn/sinacn10116/276/w840h1036/20190812/ca86-icapxph6319657.jpg", "7a9cf0db-6d46-4b41-a1c9-9d9f93cad269", 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 44, DateTimeKind.Unspecified).AddTicks(8421), new TimeSpan(0, 0, 0, 0, 0)), null, 2, new DateTime(1985, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "handler.beta.1@fpt.edu.vn", true, "Lê Thị", "Mai", false, null, 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 44, DateTimeKind.Unspecified).AddTicks(8421), new TimeSpan(0, 0, 0, 0, 0)), "HANDLER.BETA.1@FPT.EDU.VN", "HANDLER.BETA.1.FPT", 1, "AQAAAAIAAYagAAAAEOwpqOFFHzPsRmqthGI/aw46VZ6WZ4Wy6AGpWfMMAEfTLmWkCIO2Fcud26Q5Up0O4A==", "0901234572", true, 3, "f2d357fa-c4d9-4b1c-8bba-d2ea0b114f90", 1, false, "handler.beta.1.fpt" });

            migrationBuilder.InsertData(
                table: "user",
                columns: new[] { "Id", "AccessFailedCount", "Avatar", "ConcurrencyStamp", "CreatedBy", "CreatedDate", "DeleteAt", "DeptId", "Dob", "Email", "EmailConfirmed", "FirstName", "Gender", "LastName", "LockoutEnabled", "LockoutEnd", "ModifiedBy", "ModifiedDate", "NormalizedEmail", "NormalizedUserName", "OrganizationId", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RoleId", "SecurityStamp", "Status", "TwoFactorEnabled", "UserName" },
                values: new object[] { 8, 0, "https://n.sinaimg.cn/sinacn10116/276/w840h1036/20190812/ca86-icapxph6319657.jpg", "1bb59124-d22e-400a-9972-d817d6ce9021", 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 44, DateTimeKind.Unspecified).AddTicks(8421), new TimeSpan(0, 0, 0, 0, 0)), null, 2, new DateTime(1986, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "handler.beta.2@fpt.edu.vn", true, "Lê Thị", true, "Nga", false, null, 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 44, DateTimeKind.Unspecified).AddTicks(8421), new TimeSpan(0, 0, 0, 0, 0)), "HANDLER.BETA.2@FPT.EDU.VN", "HANDLER.BETA.2.FPT", 1, "AQAAAAIAAYagAAAAEOwpqOFFHzPsRmqthGI/aw46VZ6WZ4Wy6AGpWfMMAEfTLmWkCIO2Fcud26Q5Up0O4A==", "0901234573", true, 3, "de8673d1-fd99-4a67-8c7d-484e2a4042e3", 1, false, "handler.beta.2.fpt" });

            migrationBuilder.InsertData(
                table: "user",
                columns: new[] { "Id", "AccessFailedCount", "Avatar", "ConcurrencyStamp", "CreatedBy", "CreatedDate", "DeleteAt", "DeptId", "Dob", "Email", "EmailConfirmed", "FirstName", "LastName", "LockoutEnabled", "LockoutEnd", "ModifiedBy", "ModifiedDate", "NormalizedEmail", "NormalizedUserName", "OrganizationId", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RoleId", "SecurityStamp", "Status", "TwoFactorEnabled", "UserName" },
                values: new object[] { 9, 0, "https://n.sinaimg.cn/sinacn10116/276/w840h1036/20190812/ca86-icapxph6319657.jpg", "530ad9e9-6496-42bd-a0f9-d69fd165179a", 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 44, DateTimeKind.Unspecified).AddTicks(8421), new TimeSpan(0, 0, 0, 0, 0)), null, 3, new DateTime(1985, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "handler.delta.1@fpt.edu.vn", true, "Lê Thị", "Oanh", false, null, 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 44, DateTimeKind.Unspecified).AddTicks(8421), new TimeSpan(0, 0, 0, 0, 0)), "HANDLER.DELTA.1@FPT.EDU.VN", "HANDLER.DELTA.1.FPT", 1, "AQAAAAIAAYagAAAAEOwpqOFFHzPsRmqthGI/aw46VZ6WZ4Wy6AGpWfMMAEfTLmWkCIO2Fcud26Q5Up0O4A==", "0901234574", true, 3, "d7140a1d-c779-4ece-b1c8-c819fa6f7a8e", 1, false, "handler.delta.1.fpt" });

            migrationBuilder.InsertData(
                table: "user",
                columns: new[] { "Id", "AccessFailedCount", "Avatar", "ConcurrencyStamp", "CreatedBy", "CreatedDate", "DeleteAt", "DeptId", "Dob", "Email", "EmailConfirmed", "FirstName", "Gender", "LastName", "LockoutEnabled", "LockoutEnd", "ModifiedBy", "ModifiedDate", "NormalizedEmail", "NormalizedUserName", "OrganizationId", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RoleId", "SecurityStamp", "Status", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { 10, 0, "https://n.sinaimg.cn/sinacn10116/276/w840h1036/20190812/ca86-icapxph6319657.jpg", "24013e16-8459-4842-9c3f-5cfe58a18a20", 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 44, DateTimeKind.Unspecified).AddTicks(8421), new TimeSpan(0, 0, 0, 0, 0)), null, 3, new DateTime(1986, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "handler.delta.2@fpt.edu.vn", true, "Lê Thị", true, "Phương", false, null, 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 44, DateTimeKind.Unspecified).AddTicks(8421), new TimeSpan(0, 0, 0, 0, 0)), "HANDLER.DELTA.2@FPT.EDU.VN", "HANDLER.DELTA.2.FPT", 1, "AQAAAAIAAYagAAAAEOwpqOFFHzPsRmqthGI/aw46VZ6WZ4Wy6AGpWfMMAEfTLmWkCIO2Fcud26Q5Up0O4A==", "0901234575", true, 3, "0bf130e2-1173-423d-a460-2ed116a4ca43", 1, false, "handler.delta.2.fpt" },
                    { 11, 0, "https://n.sinaimg.cn/sinacn10116/276/w840h1036/20190812/ca86-icapxph6319657.jpg", "0f867081-f23b-4669-875d-d9d46af734aa", 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 44, DateTimeKind.Unspecified).AddTicks(8421), new TimeSpan(0, 0, 0, 0, 0)), null, 1, new DateTime(1980, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "doc.officer@fpt.edu.vn", true, "Phạm Văn", true, "Thành", false, null, 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 44, DateTimeKind.Unspecified).AddTicks(8421), new TimeSpan(0, 0, 0, 0, 0)), "DOC.OFFICER@FPT.EDU.VN", "DOC.OFFICER.FPT", 1, "AQAAAAIAAYagAAAAEOwpqOFFHzPsRmqthGI/aw46VZ6WZ4Wy6AGpWfMMAEfTLmWkCIO2Fcud26Q5Up0O4A==", "0901234580", true, 4, "7f8c3d6e-e2e1-4a87-8d67-860a06180698", 1, false, "doc.officer.fpt" },
                    { 12, 0, "https://n.sinaimg.cn/sinacn10116/276/w840h1036/20190812/ca86-icapxph6319657.jpg", "b6ef9615-e699-4019-8ffb-1e7e9143cc4d", 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 44, DateTimeKind.Unspecified).AddTicks(8421), new TimeSpan(0, 0, 0, 0, 0)), null, 1, new DateTime(1970, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "admin.org@fpt.edu.vn", true, "Lê Văn", true, "Hùng", false, null, 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 44, DateTimeKind.Unspecified).AddTicks(8421), new TimeSpan(0, 0, 0, 0, 0)), "ADMIN.ORG@FPT.EDU.VN", "ADMIN.ORG.FPT", 1, "AQAAAAIAAYagAAAAEOwpqOFFHzPsRmqthGI/aw46VZ6WZ4Wy6AGpWfMMAEfTLmWkCIO2Fcud26Q5Up0O4A==", "0901234581", true, 5, "0b817be5-ab75-436e-bee5-abc67306a6fa", 1, false, "admin.org.fpt" },
                    { 13, 0, "https://n.sinaimg.cn/sinacn10116/276/w840h1036/20190812/ca86-icapxph6319657.jpg", "f20e9781-17c4-485b-8d8b-529aeb055529", 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 44, DateTimeKind.Unspecified).AddTicks(8421), new TimeSpan(0, 0, 0, 0, 0)), null, 4, new DateTime(1973, 8, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "kibyhunter99@gmail.com", true, "Hoàng Văn", true, "Minh", false, null, 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 44, DateTimeKind.Unspecified).AddTicks(8421), new TimeSpan(0, 0, 0, 0, 0)), "KIBYHUNTER99@GMAIL.COM", "ORG.LEADER.GREENWICH", 2, "AQAAAAIAAYagAAAAEOwpqOFFHzPsRmqthGI/aw46VZ6WZ4Wy6AGpWfMMAEfTLmWkCIO2Fcud26Q5Up0O4A==", "0901234590", true, 6, "a22eba96-6bfa-4c98-8c40-da6015d02ac7", 1, false, "org.leader.greenwich" }
                });

            migrationBuilder.InsertData(
                table: "user",
                columns: new[] { "Id", "AccessFailedCount", "Avatar", "ConcurrencyStamp", "CreatedBy", "CreatedDate", "DeleteAt", "DeptId", "Dob", "Email", "EmailConfirmed", "FirstName", "LastName", "LockoutEnabled", "LockoutEnd", "ModifiedBy", "ModifiedDate", "NormalizedEmail", "NormalizedUserName", "OrganizationId", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RoleId", "SecurityStamp", "Status", "TwoFactorEnabled", "UserName" },
                values: new object[] { 14, 0, "https://n.sinaimg.cn/sinacn10116/276/w840h1036/20190812/ca86-icapxph6319657.jpg", "c7eaafdb-2c92-4fda-9230-1b277884e908", 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 44, DateTimeKind.Unspecified).AddTicks(8421), new TimeSpan(0, 0, 0, 0, 0)), null, 4, new DateTime(1979, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "dept.leader.alpha@greenwich.edu.vn", true, "Vũ Thị", "Hà", false, null, 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 44, DateTimeKind.Unspecified).AddTicks(8421), new TimeSpan(0, 0, 0, 0, 0)), "DEPT.LEADER.ALPHA@GREENWICH.EDU.VN", "DEPT.LEADER.ALPHA.GREENWICH", 2, "AQAAAAIAAYagAAAAEOwpqOFFHzPsRmqthGI/aw46VZ6WZ4Wy6AGpWfMMAEfTLmWkCIO2Fcud26Q5Up0O4A==", "0901234591", true, 7, "f3f300bc-294a-4cc7-b538-69d7d0fd0ed8", 1, false, "dept.leader.alpha.greenwich" });

            migrationBuilder.InsertData(
                table: "user",
                columns: new[] { "Id", "AccessFailedCount", "Avatar", "ConcurrencyStamp", "CreatedBy", "CreatedDate", "DeleteAt", "DeptId", "Dob", "Email", "EmailConfirmed", "FirstName", "Gender", "LastName", "LockoutEnabled", "LockoutEnd", "ModifiedBy", "ModifiedDate", "NormalizedEmail", "NormalizedUserName", "OrganizationId", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RoleId", "SecurityStamp", "Status", "TwoFactorEnabled", "UserName" },
                values: new object[] { 15, 0, "https://n.sinaimg.cn/sinacn10116/276/w840h1036/20190812/ca86-icapxph6319657.jpg", "dad7edec-441a-435f-8b35-2520147d0ff1", 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 44, DateTimeKind.Unspecified).AddTicks(8421), new TimeSpan(0, 0, 0, 0, 0)), null, 5, new DateTime(1980, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "dept.leader.beta@greenwich.edu.vn", true, "Vũ Thị", true, "Khang", false, null, 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 44, DateTimeKind.Unspecified).AddTicks(8421), new TimeSpan(0, 0, 0, 0, 0)), "DEPT.LEADER.BETA@GREENWICH.EDU.VN", "DEPT.LEADER.BETA.GREENWICH", 2, "AQAAAAIAAYagAAAAEOwpqOFFHzPsRmqthGI/aw46VZ6WZ4Wy6AGpWfMMAEfTLmWkCIO2Fcud26Q5Up0O4A==", "0901234592", true, 7, "017777ae-492b-48eb-ae8b-af8c4ba9476e", 1, false, "dept.leader.beta.greenwich" });

            migrationBuilder.InsertData(
                table: "user",
                columns: new[] { "Id", "AccessFailedCount", "Avatar", "ConcurrencyStamp", "CreatedBy", "CreatedDate", "DeleteAt", "DeptId", "Dob", "Email", "EmailConfirmed", "FirstName", "LastName", "LockoutEnabled", "LockoutEnd", "ModifiedBy", "ModifiedDate", "NormalizedEmail", "NormalizedUserName", "OrganizationId", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RoleId", "SecurityStamp", "Status", "TwoFactorEnabled", "UserName" },
                values: new object[] { 16, 0, "https://n.sinaimg.cn/sinacn10116/276/w840h1036/20190812/ca86-icapxph6319657.jpg", "64b8ad46-56de-4e33-990c-1e028d706208", 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 44, DateTimeKind.Unspecified).AddTicks(8421), new TimeSpan(0, 0, 0, 0, 0)), null, 6, new DateTime(1981, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "dept.leader.delta@greenwich.edu.vn", true, "Vũ Thị", "Linh", false, null, 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 44, DateTimeKind.Unspecified).AddTicks(8421), new TimeSpan(0, 0, 0, 0, 0)), "DEPT.LEADER.DELTA@GREENWICH.EDU.VN", "DEPT.LEADER.DELTA.GREENWICH", 2, "AQAAAAIAAYagAAAAEOwpqOFFHzPsRmqthGI/aw46VZ6WZ4Wy6AGpWfMMAEfTLmWkCIO2Fcud26Q5Up0O4A==", "0901234593", true, 7, "d1458391-8411-4fdc-a142-7154dbd3a4d5", 1, false, "dept.leader.delta.greenwich" });

            migrationBuilder.InsertData(
                table: "user",
                columns: new[] { "Id", "AccessFailedCount", "Avatar", "ConcurrencyStamp", "CreatedBy", "CreatedDate", "DeleteAt", "DeptId", "Dob", "Email", "EmailConfirmed", "FirstName", "Gender", "LastName", "LockoutEnabled", "LockoutEnd", "ModifiedBy", "ModifiedDate", "NormalizedEmail", "NormalizedUserName", "OrganizationId", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RoleId", "SecurityStamp", "Status", "TwoFactorEnabled", "UserName" },
                values: new object[] { 17, 0, "https://n.sinaimg.cn/sinacn10116/276/w840h1036/20190812/ca86-icapxph6319657.jpg", "e0652315-566c-4613-bd77-5a32cdf27add", 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 44, DateTimeKind.Unspecified).AddTicks(8421), new TimeSpan(0, 0, 0, 0, 0)), null, 4, new DateTime(1986, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "handler.alpha.1@greenwich.edu.vn", true, "Đặng Văn", true, "Quân", false, null, 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 44, DateTimeKind.Unspecified).AddTicks(8421), new TimeSpan(0, 0, 0, 0, 0)), "HANDLER.ALPHA.1@GREENWICH.EDU.VN", "HANDLER.ALPHA.1.GREENWICH", 2, "AQAAAAIAAYagAAAAEOwpqOFFHzPsRmqthGI/aw46VZ6WZ4Wy6AGpWfMMAEfTLmWkCIO2Fcud26Q5Up0O4A==", "090123460", true, 8, "7b3a028b-dc14-440e-a2f3-6e60227ad788", 1, false, "handler.alpha.1.greenwich" });

            migrationBuilder.InsertData(
                table: "user",
                columns: new[] { "Id", "AccessFailedCount", "Avatar", "ConcurrencyStamp", "CreatedBy", "CreatedDate", "DeleteAt", "DeptId", "Dob", "Email", "EmailConfirmed", "FirstName", "LastName", "LockoutEnabled", "LockoutEnd", "ModifiedBy", "ModifiedDate", "NormalizedEmail", "NormalizedUserName", "OrganizationId", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RoleId", "SecurityStamp", "Status", "TwoFactorEnabled", "UserName" },
                values: new object[] { 18, 0, "https://n.sinaimg.cn/sinacn10116/276/w840h1036/20190812/ca86-icapxph6319657.jpg", "fad2e44c-c271-4dd5-a5e2-83e3a41fabf6", 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 44, DateTimeKind.Unspecified).AddTicks(8421), new TimeSpan(0, 0, 0, 0, 0)), null, 4, new DateTime(1987, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "handler.alpha.2@greenwich.edu.vn", true, "Đặng Văn", "Rồng", false, null, 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 44, DateTimeKind.Unspecified).AddTicks(8421), new TimeSpan(0, 0, 0, 0, 0)), "HANDLER.ALPHA.2@GREENWICH.EDU.VN", "HANDLER.ALPHA.2.GREENWICH", 2, "AQAAAAIAAYagAAAAEOwpqOFFHzPsRmqthGI/aw46VZ6WZ4Wy6AGpWfMMAEfTLmWkCIO2Fcud26Q5Up0O4A==", "090123461", true, 8, "905ec0f0-fcec-4545-833e-8a7866976b0c", 1, false, "handler.alpha.2.greenwich" });

            migrationBuilder.InsertData(
                table: "user",
                columns: new[] { "Id", "AccessFailedCount", "Avatar", "ConcurrencyStamp", "CreatedBy", "CreatedDate", "DeleteAt", "DeptId", "Dob", "Email", "EmailConfirmed", "FirstName", "Gender", "LastName", "LockoutEnabled", "LockoutEnd", "ModifiedBy", "ModifiedDate", "NormalizedEmail", "NormalizedUserName", "OrganizationId", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RoleId", "SecurityStamp", "Status", "TwoFactorEnabled", "UserName" },
                values: new object[] { 19, 0, "https://n.sinaimg.cn/sinacn10116/276/w840h1036/20190812/ca86-icapxph6319657.jpg", "0cb4fd29-4479-4255-8d6c-e04e43efef36", 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 44, DateTimeKind.Unspecified).AddTicks(8421), new TimeSpan(0, 0, 0, 0, 0)), null, 5, new DateTime(1986, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "handler.beta.1@greenwich.edu.vn", true, "Đặng Văn", true, "Sơn", false, null, 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 44, DateTimeKind.Unspecified).AddTicks(8421), new TimeSpan(0, 0, 0, 0, 0)), "HANDLER.BETA.1@GREENWICH.EDU.VN", "HANDLER.BETA.1.GREENWICH", 2, "AQAAAAIAAYagAAAAEOwpqOFFHzPsRmqthGI/aw46VZ6WZ4Wy6AGpWfMMAEfTLmWkCIO2Fcud26Q5Up0O4A==", "090123462", true, 8, "59365920-901e-4281-b330-274c5338f05d", 1, false, "handler.beta.1.greenwich" });

            migrationBuilder.InsertData(
                table: "user",
                columns: new[] { "Id", "AccessFailedCount", "Avatar", "ConcurrencyStamp", "CreatedBy", "CreatedDate", "DeleteAt", "DeptId", "Dob", "Email", "EmailConfirmed", "FirstName", "LastName", "LockoutEnabled", "LockoutEnd", "ModifiedBy", "ModifiedDate", "NormalizedEmail", "NormalizedUserName", "OrganizationId", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RoleId", "SecurityStamp", "Status", "TwoFactorEnabled", "UserName" },
                values: new object[] { 20, 0, "https://n.sinaimg.cn/sinacn10116/276/w840h1036/20190812/ca86-icapxph6319657.jpg", "1974bfe4-88ae-4def-9677-a8d010eddba5", 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 44, DateTimeKind.Unspecified).AddTicks(8421), new TimeSpan(0, 0, 0, 0, 0)), null, 5, new DateTime(1987, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "handler.beta.2@greenwich.edu.vn", true, "Đặng Văn", "Tâm", false, null, 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 44, DateTimeKind.Unspecified).AddTicks(8421), new TimeSpan(0, 0, 0, 0, 0)), "HANDLER.BETA.2@GREENWICH.EDU.VN", "HANDLER.BETA.2.GREENWICH", 2, "AQAAAAIAAYagAAAAEOwpqOFFHzPsRmqthGI/aw46VZ6WZ4Wy6AGpWfMMAEfTLmWkCIO2Fcud26Q5Up0O4A==", "090123463", true, 8, "ac90caed-f999-44c2-a42b-ae06002091a4", 1, false, "handler.beta.2.greenwich" });

            migrationBuilder.InsertData(
                table: "user",
                columns: new[] { "Id", "AccessFailedCount", "Avatar", "ConcurrencyStamp", "CreatedBy", "CreatedDate", "DeleteAt", "DeptId", "Dob", "Email", "EmailConfirmed", "FirstName", "Gender", "LastName", "LockoutEnabled", "LockoutEnd", "ModifiedBy", "ModifiedDate", "NormalizedEmail", "NormalizedUserName", "OrganizationId", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RoleId", "SecurityStamp", "Status", "TwoFactorEnabled", "UserName" },
                values: new object[] { 21, 0, "https://n.sinaimg.cn/sinacn10116/276/w840h1036/20190812/ca86-icapxph6319657.jpg", "f625e374-df01-47cb-b30a-bb118443303f", 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 44, DateTimeKind.Unspecified).AddTicks(8421), new TimeSpan(0, 0, 0, 0, 0)), null, 6, new DateTime(1986, 4, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "handler.delta.1@greenwich.edu.vn", true, "Đặng Văn", true, "Uyên", false, null, 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 44, DateTimeKind.Unspecified).AddTicks(8421), new TimeSpan(0, 0, 0, 0, 0)), "HANDLER.DELTA.1@GREENWICH.EDU.VN", "HANDLER.DELTA.1.GREENWICH", 2, "AQAAAAIAAYagAAAAEOwpqOFFHzPsRmqthGI/aw46VZ6WZ4Wy6AGpWfMMAEfTLmWkCIO2Fcud26Q5Up0O4A==", "090123464", true, 8, "8b123858-412c-4810-880e-8a65312b27d6", 1, false, "handler.delta.1.greenwich" });

            migrationBuilder.InsertData(
                table: "user",
                columns: new[] { "Id", "AccessFailedCount", "Avatar", "ConcurrencyStamp", "CreatedBy", "CreatedDate", "DeleteAt", "DeptId", "Dob", "Email", "EmailConfirmed", "FirstName", "LastName", "LockoutEnabled", "LockoutEnd", "ModifiedBy", "ModifiedDate", "NormalizedEmail", "NormalizedUserName", "OrganizationId", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RoleId", "SecurityStamp", "Status", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { 22, 0, "https://n.sinaimg.cn/sinacn10116/276/w840h1036/20190812/ca86-icapxph6319657.jpg", "7dfd8d9c-f001-4bd9-b5ea-6ce6eb00cca0", 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 44, DateTimeKind.Unspecified).AddTicks(8421), new TimeSpan(0, 0, 0, 0, 0)), null, 6, new DateTime(1987, 4, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "handler.delta.2@greenwich.edu.vn", true, "Đặng Văn", "Vân", false, null, 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 44, DateTimeKind.Unspecified).AddTicks(8421), new TimeSpan(0, 0, 0, 0, 0)), "HANDLER.DELTA.2@GREENWICH.EDU.VN", "HANDLER.DELTA.2.GREENWICH", 2, "AQAAAAIAAYagAAAAEOwpqOFFHzPsRmqthGI/aw46VZ6WZ4Wy6AGpWfMMAEfTLmWkCIO2Fcud26Q5Up0O4A==", "090123465", true, 8, "32f9fbea-7bac-465e-9341-5c60e0218a32", 1, false, "handler.delta.2.greenwich" },
                    { 23, 0, "https://n.sinaimg.cn/sinacn10116/276/w840h1036/20190812/ca86-icapxph6319657.jpg", "bc09af9c-107e-4063-abb8-c8d8f46fc55a", 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 44, DateTimeKind.Unspecified).AddTicks(8421), new TimeSpan(0, 0, 0, 0, 0)), null, 4, new DateTime(1982, 7, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "doc.officer@greenwich.edu.vn", true, "Cao Thị", "Hương", false, null, 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 44, DateTimeKind.Unspecified).AddTicks(8421), new TimeSpan(0, 0, 0, 0, 0)), "DOC.OFFICER@GREENWICH.EDU.VN", "DOC.OFFICER.GREENWICH", 2, "AQAAAAIAAYagAAAAEOwpqOFFHzPsRmqthGI/aw46VZ6WZ4Wy6AGpWfMMAEfTLmWkCIO2Fcud26Q5Up0O4A==", "0901234610", true, 9, "75364f48-3e69-404f-9f89-88b7bfd5b4e1", 1, false, "doc.officer.greenwich" }
                });

            migrationBuilder.InsertData(
                table: "user",
                columns: new[] { "Id", "AccessFailedCount", "Avatar", "ConcurrencyStamp", "CreatedBy", "CreatedDate", "DeleteAt", "DeptId", "Dob", "Email", "EmailConfirmed", "FirstName", "Gender", "LastName", "LockoutEnabled", "LockoutEnd", "ModifiedBy", "ModifiedDate", "NormalizedEmail", "NormalizedUserName", "OrganizationId", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RoleId", "SecurityStamp", "Status", "TwoFactorEnabled", "UserName" },
                values: new object[] { 24, 0, "https://n.sinaimg.cn/sinacn10116/276/w840h1036/20190812/ca86-icapxph6319657.jpg", "50986d47-429c-4cad-8982-24e729b37cd2", 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 44, DateTimeKind.Unspecified).AddTicks(8421), new TimeSpan(0, 0, 0, 0, 0)), null, 4, new DateTime(1972, 6, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "admin.org@greenwich.edu.vn", true, "Trần Văn", true, "Minh", false, null, 1, new DateTimeOffset(new DateTime(2025, 8, 22, 3, 1, 14, 44, DateTimeKind.Unspecified).AddTicks(8421), new TimeSpan(0, 0, 0, 0, 0)), "ADMIN.ORG@GREENWICH.EDU.VN", "ADMIN.ORG.GREENWICH", 2, "AQAAAAIAAYagAAAAEOwpqOFFHzPsRmqthGI/aw46VZ6WZ4Wy6AGpWfMMAEfTLmWkCIO2Fcud26Q5Up0O4A==", "0901234611", true, 10, "278d252c-025d-45b6-88f3-459697f2d5ae", 1, false, "admin.org.greenwich" });

            migrationBuilder.InsertData(
                table: "documents",
                columns: new[] { "Id", "CategoryId", "CreatedBy", "CreatedDate", "DeleteAt", "DeptId", "DocumentName", "DocumentTransferId", "ModifiedBy", "ModifiedDate", "OrganizationId", "ProcessingContent", "ProcessingEndDate", "Security", "Status", "Summary", "Type", "Urgency", "WorkflowId" },
                values: new object[,]
                {
                    { 1, 1, 7, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1, null, null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1, "ProcessingContent Demo 1 - FPT University", new DateTime(2025, 8, 29, 10, 1, 14, 105, DateTimeKind.Local).AddTicks(8036), 1, 0, "Document A - FPT University", 1, 1, 0 },
                    { 2, 2, 2, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 2, null, null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1, "ProcessingContent Demo 2 - FPT University", new DateTime(2025, 8, 25, 10, 1, 14, 105, DateTimeKind.Local).AddTicks(8084), 2, 0, "Document B - FPT University", 2, 2, 0 },
                    { 3, 4, 18, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 4, null, null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 2, "ProcessingContent Demo 3 - Greenwich University", new DateTime(2025, 8, 27, 10, 1, 14, 105, DateTimeKind.Local).AddTicks(8087), 1, 0, "Document C - Greenwich University", 1, 1, 0 }
                });

            migrationBuilder.InsertData(
                table: "documents_shared",
                columns: new[] { "Id", "CreatedBy", "CreatedDate", "DeleteAt", "DocumentId", "IsDeletable", "IsEditable", "IsViewable", "ModifiedBy", "ModifiedDate", "Status", "UserId" },
                values: new object[,]
                {
                    { 1, 7, new DateTimeOffset(new DateTime(2025, 8, 22, 10, 1, 14, 105, DateTimeKind.Unspecified).AddTicks(8312), new TimeSpan(0, 7, 0, 0, 0)), null, 1, true, true, true, 1, new DateTimeOffset(new DateTime(2025, 8, 22, 10, 1, 14, 105, DateTimeKind.Unspecified).AddTicks(8336), new TimeSpan(0, 7, 0, 0, 0)), 1, 1 },
                    { 2, 7, new DateTimeOffset(new DateTime(2025, 8, 22, 10, 1, 14, 105, DateTimeKind.Unspecified).AddTicks(8340), new TimeSpan(0, 7, 0, 0, 0)), null, 1, true, true, true, 1, new DateTimeOffset(new DateTime(2025, 8, 22, 10, 1, 14, 105, DateTimeKind.Unspecified).AddTicks(8341), new TimeSpan(0, 7, 0, 0, 0)), 1, 3 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_administrators_TrackingBookId",
                table: "administrators",
                column: "TrackingBookId");

            migrationBuilder.CreateIndex(
                name: "IX_administrators_UserId",
                table: "administrators",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_administrators_UserId_TrackingBookId",
                table: "administrators",
                columns: new[] { "UserId", "TrackingBookId" });

            migrationBuilder.CreateIndex(
                name: "IX_categories_CreatedDate",
                table: "categories",
                column: "CreatedDate");

            migrationBuilder.CreateIndex(
                name: "IX_categories_DeptId",
                table: "categories",
                column: "DeptId");

            migrationBuilder.CreateIndex(
                name: "IX_categories_Name",
                table: "categories",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_departments_CreatedDate",
                table: "departments",
                column: "CreatedDate");

            migrationBuilder.CreateIndex(
                name: "IX_departments_Name",
                table: "departments",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_departments_OrganizationId",
                table: "departments",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_document_tracking_books_ArriveDate",
                table: "document_tracking_books",
                column: "ArriveDate");

            migrationBuilder.CreateIndex(
                name: "IX_document_tracking_books_CreatedBy",
                table: "document_tracking_books",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_document_tracking_books_CreatedDate",
                table: "document_tracking_books",
                column: "CreatedDate");

            migrationBuilder.CreateIndex(
                name: "IX_document_tracking_books_DocumentId",
                table: "document_tracking_books",
                column: "DocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_document_tracking_books_DocumentId_ArriveDate",
                table: "document_tracking_books",
                columns: new[] { "DocumentId", "ArriveDate" });

            migrationBuilder.CreateIndex(
                name: "IX_document_tracking_books_DocumentId_PublishDate",
                table: "document_tracking_books",
                columns: new[] { "DocumentId", "PublishDate" });

            migrationBuilder.CreateIndex(
                name: "IX_document_tracking_books_DocumentId_TrackingBookId",
                table: "document_tracking_books",
                columns: new[] { "DocumentId", "TrackingBookId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_document_tracking_books_ModifiedBy",
                table: "document_tracking_books",
                column: "ModifiedBy");

            migrationBuilder.CreateIndex(
                name: "IX_document_tracking_books_ModifiedDate",
                table: "document_tracking_books",
                column: "ModifiedDate");

            migrationBuilder.CreateIndex(
                name: "IX_document_tracking_books_PublishDate",
                table: "document_tracking_books",
                column: "PublishDate");

            migrationBuilder.CreateIndex(
                name: "IX_document_tracking_books_TrackingBookId",
                table: "document_tracking_books",
                column: "TrackingBookId");

            migrationBuilder.CreateIndex(
                name: "IX_document_tracking_books_TrackingBookId_ArriveDate",
                table: "document_tracking_books",
                columns: new[] { "TrackingBookId", "ArriveDate" });

            migrationBuilder.CreateIndex(
                name: "IX_document_tracking_books_TrackingBookId_PublishDate",
                table: "document_tracking_books",
                columns: new[] { "TrackingBookId", "PublishDate" });

            migrationBuilder.CreateIndex(
                name: "IX_document_transfers_CreatedDate",
                table: "document_transfers",
                column: "CreatedDate");

            migrationBuilder.CreateIndex(
                name: "IX_document_transfers_OrganizationId",
                table: "document_transfers",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_document_transfers_OrganizationSenderId",
                table: "document_transfers",
                column: "OrganizationSenderId");

            migrationBuilder.CreateIndex(
                name: "IX_document_transfers_Status",
                table: "document_transfers",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_documents_CategoryId_Type",
                table: "documents",
                columns: new[] { "CategoryId", "Type" });

            migrationBuilder.CreateIndex(
                name: "IX_documents_CreatedBy",
                table: "documents",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_documents_CreatedDate",
                table: "documents",
                column: "CreatedDate");

            migrationBuilder.CreateIndex(
                name: "IX_documents_DeptId",
                table: "documents",
                column: "DeptId");

            migrationBuilder.CreateIndex(
                name: "IX_documents_DocumentTransferId",
                table: "documents",
                column: "DocumentTransferId");

            migrationBuilder.CreateIndex(
                name: "IX_documents_OrganizationId",
                table: "documents",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_documents_ProcessingEndDate",
                table: "documents",
                column: "ProcessingEndDate");

            migrationBuilder.CreateIndex(
                name: "IX_documents_process_AppUserId",
                table: "documents_process",
                column: "AppUserId");

            migrationBuilder.CreateIndex(
                name: "IX_documents_process_CreatedDate",
                table: "documents_process",
                column: "CreatedDate");

            migrationBuilder.CreateIndex(
                name: "IX_documents_process_DocumentShareId",
                table: "documents_process",
                column: "DocumentShareId");

            migrationBuilder.CreateIndex(
                name: "IX_documents_shared_CreatedDate",
                table: "documents_shared",
                column: "CreatedDate");

            migrationBuilder.CreateIndex(
                name: "IX_documents_shared_DocumentId",
                table: "documents_shared",
                column: "DocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_documents_shared_UserId",
                table: "documents_shared",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_email_request_queue_RequestTime",
                table: "email_request_queue",
                column: "RequestTime");

            migrationBuilder.CreateIndex(
                name: "IX_email_request_queue_Status",
                table: "email_request_queue",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_email_template_Keyword",
                table: "email_template",
                column: "Keyword",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_file_uploads_AppUserId",
                table: "file_uploads",
                column: "AppUserId");

            migrationBuilder.CreateIndex(
                name: "IX_file_uploads_CreatedDate",
                table: "file_uploads",
                column: "CreatedDate");

            migrationBuilder.CreateIndex(
                name: "IX_file_uploads_DocumentId",
                table: "file_uploads",
                column: "DocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_file_uploads_Version",
                table: "file_uploads",
                column: "Version");

            migrationBuilder.CreateIndex(
                name: "IX_followers_TrackingBookId",
                table: "followers",
                column: "TrackingBookId");

            migrationBuilder.CreateIndex(
                name: "IX_followers_UserId",
                table: "followers",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_followers_UserId_TrackingBookId",
                table: "followers",
                columns: new[] { "UserId", "TrackingBookId" });

            migrationBuilder.CreateIndex(
                name: "IX_invitation_tokens_ExpiresAt",
                table: "invitation_tokens",
                column: "ExpiresAt");

            migrationBuilder.CreateIndex(
                name: "IX_invitation_tokens_InvitationId",
                table: "invitation_tokens",
                column: "InvitationId");

            migrationBuilder.CreateIndex(
                name: "IX_invitation_tokens_IsUsed",
                table: "invitation_tokens",
                column: "IsUsed");

            migrationBuilder.CreateIndex(
                name: "IX_invitation_tokens_SenderUserId",
                table: "invitation_tokens",
                column: "SenderUserId");

            migrationBuilder.CreateIndex(
                name: "IX_invitation_tokens_Token",
                table: "invitation_tokens",
                column: "Token",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_invitation_tokens_UsedBy",
                table: "invitation_tokens",
                column: "UsedBy");

            migrationBuilder.CreateIndex(
                name: "IX_notifications_CreatedDate",
                table: "notifications",
                column: "CreatedDate");

            migrationBuilder.CreateIndex(
                name: "IX_notifications_IsRead",
                table: "notifications",
                column: "IsRead");

            migrationBuilder.CreateIndex(
                name: "IX_notifications_UserId",
                table: "notifications",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_organization_invitations_ExpiryDate",
                table: "organization_invitations",
                column: "ExpiryDate");

            migrationBuilder.CreateIndex(
                name: "IX_organization_invitations_InvitationDate",
                table: "organization_invitations",
                column: "InvitationDate");

            migrationBuilder.CreateIndex(
                name: "IX_organization_invitations_ReceiverOrganizationId",
                table: "organization_invitations",
                column: "ReceiverOrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_organization_invitations_ReceiverUserId",
                table: "organization_invitations",
                column: "ReceiverUserId");

            migrationBuilder.CreateIndex(
                name: "IX_organization_invitations_SenderOrganizationId",
                table: "organization_invitations",
                column: "SenderOrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_organization_invitations_SenderUserId",
                table: "organization_invitations",
                column: "SenderUserId");

            migrationBuilder.CreateIndex(
                name: "IX_organization_invitations_Status",
                table: "organization_invitations",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_organization_links_LinkDate",
                table: "organization_links",
                column: "LinkDate");

            migrationBuilder.CreateIndex(
                name: "IX_organization_links_Organization1Id",
                table: "organization_links",
                column: "Organization1Id");

            migrationBuilder.CreateIndex(
                name: "IX_organization_links_Organization2Id",
                table: "organization_links",
                column: "Organization2Id");

            migrationBuilder.CreateIndex(
                name: "IX_organization_links_Status",
                table: "organization_links",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_organizations_CreatedDate",
                table: "organizations",
                column: "CreatedDate");

            migrationBuilder.CreateIndex(
                name: "IX_organizations_Name",
                table: "organizations",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_permission_Code",
                table: "permission",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_permission_CreatedDate",
                table: "permission",
                column: "CreatedDate");

            migrationBuilder.CreateIndex(
                name: "IX_permission_DisplayName",
                table: "permission",
                column: "DisplayName");

            migrationBuilder.CreateIndex(
                name: "IX_refresh_tokens_IsDeleted",
                table: "refresh_tokens",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_refresh_tokens_Token",
                table: "refresh_tokens",
                column: "Token",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_refresh_tokens_UserId",
                table: "refresh_tokens",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_role_CreatedDate",
                table: "role",
                column: "CreatedDate");

            migrationBuilder.CreateIndex(
                name: "IX_role_OrganizationId",
                table: "role",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "role",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_role_claims_RoleId",
                table: "role_claims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_role_permission_CreatedDate",
                table: "role_permission",
                column: "CreatedDate");

            migrationBuilder.CreateIndex(
                name: "IX_role_permission_PermissionId",
                table: "role_permission",
                column: "PermissionId");

            migrationBuilder.CreateIndex(
                name: "IX_role_permission_RoleId",
                table: "role_permission",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_role_permission_RoleId_PermissionId",
                table: "role_permission",
                columns: new[] { "RoleId", "PermissionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_sign_documents_CreatedBy",
                table: "sign_documents",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_sign_documents_DocumentId",
                table: "sign_documents",
                column: "DocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_tracking_book_categories_CategoryId",
                table: "tracking_book_categories",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_tracking_book_categories_CategoryId_TrackingBookId",
                table: "tracking_book_categories",
                columns: new[] { "CategoryId", "TrackingBookId" });

            migrationBuilder.CreateIndex(
                name: "IX_tracking_book_categories_TrackingBookId",
                table: "tracking_book_categories",
                column: "TrackingBookId");

            migrationBuilder.CreateIndex(
                name: "IX_tracking_book_numbers_CreatedDate",
                table: "tracking_book_numbers",
                column: "CreatedDate");

            migrationBuilder.CreateIndex(
                name: "IX_tracking_book_numbers_ExpriedDate",
                table: "tracking_book_numbers",
                column: "ExpriedDate");

            migrationBuilder.CreateIndex(
                name: "IX_tracking_book_numbers_Status",
                table: "tracking_book_numbers",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_tracking_book_numbers_TrackingBookId",
                table: "tracking_book_numbers",
                column: "TrackingBookId");

            migrationBuilder.CreateIndex(
                name: "IX_tracking_book_numbers_TrackingBookId_Number",
                table: "tracking_book_numbers",
                columns: new[] { "TrackingBookId", "Number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tracking_books_CreatedDate",
                table: "tracking_books",
                column: "CreatedDate");

            migrationBuilder.CreateIndex(
                name: "IX_tracking_books_DisplayOrderNumber",
                table: "tracking_books",
                column: "DisplayOrderNumber");

            migrationBuilder.CreateIndex(
                name: "IX_tracking_books_OrganizationId",
                table: "tracking_books",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_tracking_books_OrganizationId_Type",
                table: "tracking_books",
                columns: new[] { "OrganizationId", "Type" });

            migrationBuilder.CreateIndex(
                name: "IX_tracking_books_StartDate",
                table: "tracking_books",
                column: "StartDate");

            migrationBuilder.CreateIndex(
                name: "IX_tracking_books_StartNumber",
                table: "tracking_books",
                column: "StartNumber");

            migrationBuilder.CreateIndex(
                name: "IX_tracking_books_Type",
                table: "tracking_books",
                column: "Type");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "user",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "IX_user_CreatedDate",
                table: "user",
                column: "CreatedDate");

            migrationBuilder.CreateIndex(
                name: "IX_user_DeptId",
                table: "user",
                column: "DeptId");

            migrationBuilder.CreateIndex(
                name: "IX_user_Email",
                table: "user",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_user_OrganizationId",
                table: "user",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_user_RoleId",
                table: "user",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_user_UserName",
                table: "user",
                column: "UserName",
                unique: true,
                filter: "[UserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "user",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_user_claims_UserId",
                table: "user_claims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_user_logins_UserId",
                table: "user_logins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_user_permission_CreatedDate",
                table: "user_permission",
                column: "CreatedDate");

            migrationBuilder.CreateIndex(
                name: "IX_user_permission_FromDatetime",
                table: "user_permission",
                column: "FromDatetime");

            migrationBuilder.CreateIndex(
                name: "IX_user_permission_PermissionId",
                table: "user_permission",
                column: "PermissionId");

            migrationBuilder.CreateIndex(
                name: "IX_user_permission_ProvideUser",
                table: "user_permission",
                column: "ProvideUser");

            migrationBuilder.CreateIndex(
                name: "IX_user_permission_ToDatetime",
                table: "user_permission",
                column: "ToDatetime");

            migrationBuilder.CreateIndex(
                name: "IX_user_permission_UserId",
                table: "user_permission",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_user_permission_UserId_PermissionId",
                table: "user_permission",
                columns: new[] { "UserId", "PermissionId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "administrators");

            migrationBuilder.DropTable(
                name: "component_reference_template");

            migrationBuilder.DropTable(
                name: "document_tracking_books");

            migrationBuilder.DropTable(
                name: "documents_process");

            migrationBuilder.DropTable(
                name: "email_request_queue");

            migrationBuilder.DropTable(
                name: "email_template");

            migrationBuilder.DropTable(
                name: "file_uploads");

            migrationBuilder.DropTable(
                name: "followers");

            migrationBuilder.DropTable(
                name: "invitation_tokens");

            migrationBuilder.DropTable(
                name: "notifications");

            migrationBuilder.DropTable(
                name: "organization_links");

            migrationBuilder.DropTable(
                name: "refresh_tokens");

            migrationBuilder.DropTable(
                name: "role_claims");

            migrationBuilder.DropTable(
                name: "role_permission");

            migrationBuilder.DropTable(
                name: "sign_documents");

            migrationBuilder.DropTable(
                name: "sign_now_accounts");

            migrationBuilder.DropTable(
                name: "tracking_book_categories");

            migrationBuilder.DropTable(
                name: "tracking_book_numbers");

            migrationBuilder.DropTable(
                name: "user_claims");

            migrationBuilder.DropTable(
                name: "user_logins");

            migrationBuilder.DropTable(
                name: "user_permission");

            migrationBuilder.DropTable(
                name: "user_tokens");

            migrationBuilder.DropTable(
                name: "documents_shared");

            migrationBuilder.DropTable(
                name: "organization_invitations");

            migrationBuilder.DropTable(
                name: "tracking_books");

            migrationBuilder.DropTable(
                name: "permission");

            migrationBuilder.DropTable(
                name: "documents");

            migrationBuilder.DropTable(
                name: "categories");

            migrationBuilder.DropTable(
                name: "document_transfers");

            migrationBuilder.DropTable(
                name: "user");

            migrationBuilder.DropTable(
                name: "departments");

            migrationBuilder.DropTable(
                name: "role");

            migrationBuilder.DropTable(
                name: "organizations");
        }
    }
}
