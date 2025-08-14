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
                name: "EmailRequestQueue",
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
                    table.PrimaryKey("PK_EmailRequestQueue", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EmailTemplate",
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
                    table.PrimaryKey("PK_EmailTemplate", x => x.Id);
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
                name: "reference_templates",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TemplateReferenceNumber = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    NumberingType = table.Column<int>(type: "int", nullable: false),
                    ValueReferenceNumber = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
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
                    table.PrimaryKey("PK_reference_templates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_reference_templates_tracking_books_TrackingBookId",
                        column: x => x.TrackingBookId,
                        principalTable: "tracking_books",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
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
                    Urgency = table.Column<int>(type: "int", nullable: false),
                    Security = table.Column<int>(type: "int", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    ProcessingEndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ProcessingContent = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WorkflowId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Location = table.Column<int>(type: "int", nullable: false),
                    SymbolNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    DeptId = table.Column<int>(type: "int", nullable: false),
                    OrganizationId = table.Column<int>(type: "int", nullable: false),
                    TrackingBookId = table.Column<int>(type: "int", nullable: true),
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
                        name: "FK_documents_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_documents_tracking_books_TrackingBookId",
                        column: x => x.TrackingBookId,
                        principalTable: "tracking_books",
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
                name: "documents_feedback",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Content = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    DocumentId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeleteAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_documents_feedback", x => x.Id);
                    table.ForeignKey(
                        name: "FK_documents_feedback_documents_DocumentId",
                        column: x => x.DocumentId,
                        principalTable: "documents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_documents_feedback_user_UserId",
                        column: x => x.UserId,
                        principalTable: "user",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "documents_history",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ActionId = table.Column<int>(type: "int", nullable: false),
                    DocumentId = table.Column<int>(type: "int", nullable: false),
                    CreatedByName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    ToSomebody = table.Column<string>(type: "NVARCHAR(MAX)", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeleteAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_documents_history", x => x.Id);
                    table.ForeignKey(
                        name: "FK_documents_history_documents_DocumentId",
                        column: x => x.DocumentId,
                        principalTable: "documents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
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
                    Purpose = table.Column<int>(type: "int", nullable: false),
                    IsViewable = table.Column<bool>(type: "bit", nullable: false),
                    IsEditable = table.Column<bool>(type: "bit", nullable: false),
                    IsDeletable = table.Column<bool>(type: "bit", nullable: false),
                    request = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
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
                name: "DocumentTrackingBooks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DocumentId = table.Column<int>(type: "int", nullable: false),
                    TrackingBookId = table.Column<int>(type: "int", nullable: false),
                    PublishDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NumberVersion = table.Column<int>(type: "int", nullable: false),
                    NumberPage = table.Column<int>(type: "int", nullable: false),
                    Signer = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Organizations = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Departments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Receivers = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReferenceTemplate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ModifiedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeleteAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentTrackingBooks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DocumentTrackingBooks_documents_DocumentId",
                        column: x => x.DocumentId,
                        principalTable: "documents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DocumentTrackingBooks_tracking_books_TrackingBookId",
                        column: x => x.TrackingBookId,
                        principalTable: "tracking_books",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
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
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DocumentId = table.Column<int>(type: "int", nullable: true),
                    DocumentShareId = table.Column<int>(type: "int", nullable: true),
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
                        name: "FK_documents_process_documents_DocumentId",
                        column: x => x.DocumentId,
                        principalTable: "documents",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_documents_process_documents_shared_DocumentShareId",
                        column: x => x.DocumentShareId,
                        principalTable: "documents_shared",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_documents_process_user_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "user",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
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
                    { 1, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Tổ chức A", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Organization A", 1 },
                    { 2, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Tổ chức B", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Organization B", 1 }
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
                    { 6, "PROCESS_DOCUMENT", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Quyền phê duyệt văn bản", "Phê duyệt văn bản", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { 7, "SIGN_FINAL_DOCUMENT", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Quyền ký chính văn bản", "Ký chính văn bản", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { 8, "SIGN_DOCUMENT", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Quyền ký phụ văn bản", "Ký phụ văn bản", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { 9, "PUBLISH_DOCUMENT", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Quyền ban hành, gửi văn bản", "Ban hành, gửi văn bản", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { 10, "CREATE_DOC_BOOK", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Quyền tạo sổ công văn", "Tạo sổ công văn", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { 11, "VIEW_DOC_BOOK", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Quyền xem sổ công văn", "Xem sổ công văn", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { 12, "EDIT_DOC_BOOK", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Quyền chỉnh sửa sổ công văn", "Chỉnh sửa sổ công", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { 13, "FOLLOW_DOC_BOOK", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Quyền theo dõi sổ công văn", "Theo dõi sổ công văn", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { 14, "WRITE_DOC_BOOK", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Quyền ghi văn bản vào sổ công văn", "Ghi văn bản vào sổ công văn", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { 15, "CREATE_WORKFLOW", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Quyền tạo mới luồng xử lý", "Tạo mới luồng xử lý", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { 16, "EDIT_WORKFLOW", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Quyền chỉnh sửa luồng xử lý", "Chỉnh sửa luồng xử lý", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { 17, "VIEW_WORKFLOW", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Quyền xem luồng xử lý", "Xem luồng xử lý", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { 18, "DELETE_WORKFLOW", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Quyền xóa luồng xử lý", "Xóa luồng xử lý", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { 19, "APPLY_WORKFLOW", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Quyền thực thi luồng xử lý", "Thực thi luồng xử lý", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { 20, "DELEGATE_PROCESS", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Quyền ủy quyền cho người dưới mình một cấp", "Ủy quyền cho người dưới mình một cấp", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { 21, "INVITE_ORGANIZATION", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Quyền cho phép mời đơn vị khác liên kết", "Cho phép mời đơn vị khác liên kết", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { 22, "ACCEPT_INVITE", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Quyền chấp nhận yêu cầu liên kết đơn vị", "Chấp nhận yêu cầu liên kết đơn vị", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) }
                });

            migrationBuilder.InsertData(
                table: "departments",
                columns: new[] { "Id", "CreatedBy", "CreatedDate", "DeleteAt", "Description", "ModifiedBy", "ModifiedDate", "Name", "OrganizationId", "Status" },
                values: new object[,]
                {
                    { 1, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Phòng ban A", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Department A", 1, 1 },
                    { 2, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Phòng ban B", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Department B", 1, 1 },
                    { 3, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Phòng ban C", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Department C", 2, 1 }
                });

            migrationBuilder.InsertData(
                table: "role",
                columns: new[] { "Id", "ConcurrencyStamp", "CreatedBy", "CreatedDate", "DeleteAt", "Description", "DisplayName", "ModifiedBy", "ModifiedDate", "Name", "NormalizedName", "OrganizationId" },
                values: new object[,]
                {
                    { 1, null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Trưởng đơn vị", "Trưởng đơn vị", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "ORG_LEADER", null, 1 },
                    { 3, null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Trưởng phòng ban", "Trưởng phòng ban", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "DEPT_LEADER", null, 1 },
                    { 6, null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Chuyên viên", "Chuyên viên", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "DOC_HANDLER", null, 1 },
                    { 7, null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Văn thư", "Văn thư", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "DOC_OFFICER", null, 1 },
                    { 8, null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "Admin đơn vị", "Admin đơn vị", 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "ADMIN_ORG", null, 1 }
                });

            migrationBuilder.InsertData(
                table: "tracking_books",
                columns: new[] { "Id", "CreatedBy", "CreatedDate", "DeleteAt", "DisplayOrderNumber", "EndDate", "ModifiedBy", "ModifiedDate", "Name", "OrganizationId", "ResetBook", "StartDate", "StartNumber", "Status", "Type" },
                values: new object[] { 1, 1, new DateTimeOffset(new DateTime(2025, 8, 12, 14, 51, 39, 73, DateTimeKind.Unspecified).AddTicks(7921), new TimeSpan(0, 0, 0, 0, 0)), null, 1, new DateTime(2025, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, new DateTimeOffset(new DateTime(2025, 8, 12, 14, 51, 39, 73, DateTimeKind.Unspecified).AddTicks(7932), new TimeSpan(0, 0, 0, 0, 0)), "Sổ công văn đến năm 2025", 1, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 2, 1 });

            migrationBuilder.InsertData(
                table: "categories",
                columns: new[] { "Id", "Acronym", "CreatedBy", "CreatedDate", "DeleteAt", "DeptId", "Description", "ModifiedBy", "ModifiedDate", "Name", "Status" },
                values: new object[,]
                {
                    { 1, "CA", 1, new DateTimeOffset(new DateTime(2025, 8, 12, 14, 51, 39, 73, DateTimeKind.Unspecified).AddTicks(7707), new TimeSpan(0, 0, 0, 0, 0)), null, 1, "Danh mục A", 1, new DateTimeOffset(new DateTime(2025, 8, 12, 14, 51, 39, 73, DateTimeKind.Unspecified).AddTicks(7707), new TimeSpan(0, 0, 0, 0, 0)), "Category A", 1 },
                    { 2, "CB", 1, new DateTimeOffset(new DateTime(2025, 8, 12, 14, 51, 39, 73, DateTimeKind.Unspecified).AddTicks(7707), new TimeSpan(0, 0, 0, 0, 0)), null, 1, "Danh mục B", 1, new DateTimeOffset(new DateTime(2025, 8, 12, 14, 51, 39, 73, DateTimeKind.Unspecified).AddTicks(7707), new TimeSpan(0, 0, 0, 0, 0)), "Category B", 1 },
                    { 3, "CC", 1, new DateTimeOffset(new DateTime(2025, 8, 12, 14, 51, 39, 73, DateTimeKind.Unspecified).AddTicks(7707), new TimeSpan(0, 0, 0, 0, 0)), null, 2, "Danh mục C", 1, new DateTimeOffset(new DateTime(2025, 8, 12, 14, 51, 39, 73, DateTimeKind.Unspecified).AddTicks(7707), new TimeSpan(0, 0, 0, 0, 0)), "Category C", 1 }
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
                    { 17, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1, "CREATE_DOCUMENT", 3, "DEPT_LEADER" },
                    { 18, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 2, "VIEW_DOCUMENT", 3, "DEPT_LEADER" },
                    { 19, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 3, "EDIT_DOCUMENT", 3, "DEPT_LEADER" },
                    { 20, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 4, "DELETE_DOCUMENT", 3, "DEPT_LEADER" },
                    { 21, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 5, "SUBMIT_DOCUMENT", 3, "DEPT_LEADER" },
                    { 22, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 6, "PROCESS_DOCUMENT", 3, "DEPT_LEADER" },
                    { 23, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 8, "SIGN_DOCUMENT", 3, "DEPT_LEADER" },
                    { 34, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1, "CREATE_DOCUMENT", 6, "DOC_HANDLER" },
                    { 35, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 2, "VIEW_DOCUMENT", 6, "DOC_HANDLER" },
                    { 36, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 3, "EDIT_DOCUMENT", 6, "DOC_HANDLER" },
                    { 37, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 4, "DELETE_DOCUMENT", 6, "DOC_HANDLER" },
                    { 38, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 5, "SUBMIT_DOCUMENT", 6, "DOC_HANDLER" },
                    { 39, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 9, "PUBLISH_DOCUMENT", 7, "DOC_OFFICER" },
                    { 40, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 10, "CREATE_DOC_BOOK", 7, "DOC_OFFICER" },
                    { 41, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 11, "VIEW_DOC_BOOK", 7, "DOC_OFFICER" },
                    { 42, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 12, "EDIT_DOC_BOOK", 7, "DOC_OFFICER" },
                    { 43, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 14, "WRITE_DOC_BOOK", 7, "DOC_OFFICER" }
                });

            migrationBuilder.InsertData(
                table: "user",
                columns: new[] { "Id", "AccessFailedCount", "Avatar", "ConcurrencyStamp", "CreatedBy", "CreatedDate", "DeleteAt", "DeptId", "Dob", "Email", "EmailConfirmed", "FirstName", "Gender", "LastName", "LockoutEnabled", "LockoutEnd", "ModifiedBy", "ModifiedDate", "NormalizedEmail", "NormalizedUserName", "OrganizationId", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RoleId", "SecurityStamp", "Status", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { 1, 0, "https://via.placeholder.com/150/1.jpg", "0cf6f3d9-1b0c-4ea3-9071-17ba1d5b06df", 1, new DateTimeOffset(new DateTime(2025, 8, 12, 14, 51, 39, 12, DateTimeKind.Unspecified).AddTicks(8009), new TimeSpan(0, 0, 0, 0, 0)), null, 1, new DateTime(1975, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "truongkunnn1@gmail.com", true, "Nguyễn Văn", true, "Minh", false, null, 1, new DateTimeOffset(new DateTime(2025, 8, 12, 14, 51, 39, 12, DateTimeKind.Unspecified).AddTicks(8009), new TimeSpan(0, 0, 0, 0, 0)), "TRUONGKUNNN1@GMAIL.COM", "TRUONG.DONVI", 1, "AQAAAAIAAYagAAAAEAwo+zyJCKE5G+VZW+oRH3oDOy5UCl/n/AmnYQiqnLx+h11ZphBWmC5D/yjxzF4y4w==", "0901234567", true, 1, "0d181555-f0c7-4852-ab83-f5299f44aa31", 1, false, "truong.donvi" },
                    { 2, 0, "https://via.placeholder.com/150/17.jpg", "946d87c7-bebe-4660-ac30-0cd36d8c85ce", 1, new DateTimeOffset(new DateTime(2025, 8, 12, 14, 51, 39, 12, DateTimeKind.Unspecified).AddTicks(8009), new TimeSpan(0, 0, 0, 0, 0)), null, 3, new DateTime(1977, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "kibyhunter99@gmail.com", true, "Nguyễn Văn", true, "Trường", false, null, 1, new DateTimeOffset(new DateTime(2025, 8, 12, 14, 51, 39, 12, DateTimeKind.Unspecified).AddTicks(8009), new TimeSpan(0, 0, 0, 0, 0)), "KIBYHUNTER99@GMAIL.COM", "TRUONG.DONVI2", 2, "AQAAAAIAAYagAAAAEAwo+zyJCKE5G+VZW+oRH3oDOy5UCl/n/AmnYQiqnLx+h11ZphBWmC5D/yjxzF4y4w==", "0901234554", true, 1, "0646f809-0a71-4fa2-a03a-975b8cd52fc0", 1, false, "truong.donvi2" },
                    { 3, 0, "https://via.placeholder.com/150/3.jpg", "8ffade26-0f5c-4001-9a5b-481c6bea83f7", 1, new DateTimeOffset(new DateTime(2025, 8, 12, 14, 51, 39, 12, DateTimeKind.Unspecified).AddTicks(8009), new TimeSpan(0, 0, 0, 0, 0)), null, 1, new DateTime(1978, 11, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "truong.phongban.a@company.vn", true, "Lê Văn", true, "Đức", false, null, 1, new DateTimeOffset(new DateTime(2025, 8, 12, 14, 51, 39, 12, DateTimeKind.Unspecified).AddTicks(8009), new TimeSpan(0, 0, 0, 0, 0)), "TRUONG.PHONGBAN.A@COMPANY.VN", "TRUONG.PHONGBAN.A", 1, "AQAAAAIAAYagAAAAEAwo+zyJCKE5G+VZW+oRH3oDOy5UCl/n/AmnYQiqnLx+h11ZphBWmC5D/yjxzF4y4w==", "0901234569", true, 3, "eafce867-285a-453b-bf62-2afc7dc1b70f", 1, false, "truong.phongban.a" }
                });

            migrationBuilder.InsertData(
                table: "user",
                columns: new[] { "Id", "AccessFailedCount", "Avatar", "ConcurrencyStamp", "CreatedBy", "CreatedDate", "DeleteAt", "DeptId", "Dob", "Email", "EmailConfirmed", "FirstName", "LastName", "LockoutEnabled", "LockoutEnd", "ModifiedBy", "ModifiedDate", "NormalizedEmail", "NormalizedUserName", "OrganizationId", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RoleId", "SecurityStamp", "Status", "TwoFactorEnabled", "UserName" },
                values: new object[] { 4, 0, "https://via.placeholder.com/150/4.jpg", "0bd18940-17f6-4c45-bdf3-c3fe3f3fe59a", 1, new DateTimeOffset(new DateTime(2025, 8, 12, 14, 51, 39, 12, DateTimeKind.Unspecified).AddTicks(8009), new TimeSpan(0, 0, 0, 0, 0)), null, 2, new DateTime(1982, 4, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "truong.phongban.b@company.vn", true, "Phạm Thị", "Lan", false, null, 1, new DateTimeOffset(new DateTime(2025, 8, 12, 14, 51, 39, 12, DateTimeKind.Unspecified).AddTicks(8009), new TimeSpan(0, 0, 0, 0, 0)), "TRUONG.PHONGBAN.B@COMPANY.VN", "TRUONG.PHONGBAN.B", 1, "AQAAAAIAAYagAAAAEAwo+zyJCKE5G+VZW+oRH3oDOy5UCl/n/AmnYQiqnLx+h11ZphBWmC5D/yjxzF4y4w==", "0901234570", true, 3, "38f13062-cce2-4889-88f5-caa8edeb7854", 1, false, "truong.phongban.b" });

            migrationBuilder.InsertData(
                table: "user",
                columns: new[] { "Id", "AccessFailedCount", "Avatar", "ConcurrencyStamp", "CreatedBy", "CreatedDate", "DeleteAt", "DeptId", "Dob", "Email", "EmailConfirmed", "FirstName", "Gender", "LastName", "LockoutEnabled", "LockoutEnd", "ModifiedBy", "ModifiedDate", "NormalizedEmail", "NormalizedUserName", "OrganizationId", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RoleId", "SecurityStamp", "Status", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { 5, 0, "https://via.placeholder.com/150/5.jpg", "f8af1948-3752-4a3d-af59-4b7aa1ac5ac4", 1, new DateTimeOffset(new DateTime(2025, 8, 12, 14, 51, 39, 12, DateTimeKind.Unspecified).AddTicks(8009), new TimeSpan(0, 0, 0, 0, 0)), null, 3, new DateTime(1985, 9, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "truong.phongban.c@company.vn", true, "Hoàng Văn", true, "Tùng", false, null, 1, new DateTimeOffset(new DateTime(2025, 8, 12, 14, 51, 39, 12, DateTimeKind.Unspecified).AddTicks(8009), new TimeSpan(0, 0, 0, 0, 0)), "TRUONG.PHONGBAN.C@COMPANY.VN", "TRUONG.PHONGBAN.C", 2, "AQAAAAIAAYagAAAAEAwo+zyJCKE5G+VZW+oRH3oDOy5UCl/n/AmnYQiqnLx+h11ZphBWmC5D/yjxzF4y4w==", "0901234571", true, 3, "cfddc25e-d560-4e49-9eb9-3e97d8de16af", 1, false, "truong.phongban.c" },
                    { 6, 0, "https://via.placeholder.com/150/6.jpg", "2603891d-b838-4f74-8213-6c523733ec82", 1, new DateTimeOffset(new DateTime(2025, 8, 12, 14, 51, 39, 12, DateTimeKind.Unspecified).AddTicks(8009), new TimeSpan(0, 0, 0, 0, 0)), null, 1, new DateTime(1992, 8, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "chuyenvien.a1@company.vn", true, "Ngô Văn", true, "Thành", false, null, 1, new DateTimeOffset(new DateTime(2025, 8, 12, 14, 51, 39, 12, DateTimeKind.Unspecified).AddTicks(8009), new TimeSpan(0, 0, 0, 0, 0)), "CHUYENVIEN.A1@COMPANY.VN", "CHUYENVIEN.A1", 1, "AQAAAAIAAYagAAAAEAwo+zyJCKE5G+VZW+oRH3oDOy5UCl/n/AmnYQiqnLx+h11ZphBWmC5D/yjxzF4y4w==", "0901234572", true, 6, "38d3e156-9239-4549-aa7b-a2eae100e17b", 1, false, "chuyenvien.a1" }
                });

            migrationBuilder.InsertData(
                table: "user",
                columns: new[] { "Id", "AccessFailedCount", "Avatar", "ConcurrencyStamp", "CreatedBy", "CreatedDate", "DeleteAt", "DeptId", "Dob", "Email", "EmailConfirmed", "FirstName", "LastName", "LockoutEnabled", "LockoutEnd", "ModifiedBy", "ModifiedDate", "NormalizedEmail", "NormalizedUserName", "OrganizationId", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RoleId", "SecurityStamp", "Status", "TwoFactorEnabled", "UserName" },
                values: new object[] { 7, 0, "https://via.placeholder.com/150/7.jpg", "eeab376b-661c-4466-95ab-cc1befb3c064", 1, new DateTimeOffset(new DateTime(2025, 8, 12, 14, 51, 39, 12, DateTimeKind.Unspecified).AddTicks(8009), new TimeSpan(0, 0, 0, 0, 0)), null, 1, new DateTime(1993, 10, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "chuyenvien.a2@company.vn", true, "Đinh Thị", "Linh", false, null, 1, new DateTimeOffset(new DateTime(2025, 8, 12, 14, 51, 39, 12, DateTimeKind.Unspecified).AddTicks(8009), new TimeSpan(0, 0, 0, 0, 0)), "CHUYENVIEN.A2@COMPANY.VN", "CHUYENVIEN.A2", 1, "AQAAAAIAAYagAAAAEAwo+zyJCKE5G+VZW+oRH3oDOy5UCl/n/AmnYQiqnLx+h11ZphBWmC5D/yjxzF4y4w==", "0901234573", true, 6, "b4e9da79-ebfe-4e65-ab61-09a88f7a04d4", 1, false, "chuyenvien.a2" });

            migrationBuilder.InsertData(
                table: "user",
                columns: new[] { "Id", "AccessFailedCount", "Avatar", "ConcurrencyStamp", "CreatedBy", "CreatedDate", "DeleteAt", "DeptId", "Dob", "Email", "EmailConfirmed", "FirstName", "Gender", "LastName", "LockoutEnabled", "LockoutEnd", "ModifiedBy", "ModifiedDate", "NormalizedEmail", "NormalizedUserName", "OrganizationId", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RoleId", "SecurityStamp", "Status", "TwoFactorEnabled", "UserName" },
                values: new object[] { 8, 0, "https://via.placeholder.com/150/8.jpg", "ed488baf-10d3-4d49-87e3-8f7b3143ef7b", 1, new DateTimeOffset(new DateTime(2025, 8, 12, 14, 51, 39, 12, DateTimeKind.Unspecified).AddTicks(8009), new TimeSpan(0, 0, 0, 0, 0)), null, 1, new DateTime(1991, 5, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "chuyenvien.a3@company.vn", true, "Lê Văn", true, "Quang", false, null, 1, new DateTimeOffset(new DateTime(2025, 8, 12, 14, 51, 39, 12, DateTimeKind.Unspecified).AddTicks(8009), new TimeSpan(0, 0, 0, 0, 0)), "CHUYENVIEN.A3@COMPANY.VN", "CHUYENVIEN.A3", 1, "AQAAAAIAAYagAAAAEAwo+zyJCKE5G+VZW+oRH3oDOy5UCl/n/AmnYQiqnLx+h11ZphBWmC5D/yjxzF4y4w==", "0901234574", true, 6, "43874152-2ec1-42fd-8e69-ab66aca3575e", 1, false, "chuyenvien.a3" });

            migrationBuilder.InsertData(
                table: "user",
                columns: new[] { "Id", "AccessFailedCount", "Avatar", "ConcurrencyStamp", "CreatedBy", "CreatedDate", "DeleteAt", "DeptId", "Dob", "Email", "EmailConfirmed", "FirstName", "LastName", "LockoutEnabled", "LockoutEnd", "ModifiedBy", "ModifiedDate", "NormalizedEmail", "NormalizedUserName", "OrganizationId", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RoleId", "SecurityStamp", "Status", "TwoFactorEnabled", "UserName" },
                values: new object[] { 9, 0, "https://via.placeholder.com/150/9.jpg", "64d70c0a-7a7d-436b-b4cc-f7a8814d7a11", 1, new DateTimeOffset(new DateTime(2025, 8, 12, 14, 51, 39, 12, DateTimeKind.Unspecified).AddTicks(8009), new TimeSpan(0, 0, 0, 0, 0)), null, 2, new DateTime(1994, 1, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "chuyenvien.b1@company.vn", true, "Cao Thị", "Hương", false, null, 1, new DateTimeOffset(new DateTime(2025, 8, 12, 14, 51, 39, 12, DateTimeKind.Unspecified).AddTicks(8009), new TimeSpan(0, 0, 0, 0, 0)), "CHUYENVIEN.B1@COMPANY.VN", "CHUYENVIEN.B1", 1, "AQAAAAIAAYagAAAAEAwo+zyJCKE5G+VZW+oRH3oDOy5UCl/n/AmnYQiqnLx+h11ZphBWmC5D/yjxzF4y4w==", "0901234575", true, 6, "ed1b5789-b37a-4dc2-90b7-410ed18e6872", 1, false, "chuyenvien.b1" });

            migrationBuilder.InsertData(
                table: "user",
                columns: new[] { "Id", "AccessFailedCount", "Avatar", "ConcurrencyStamp", "CreatedBy", "CreatedDate", "DeleteAt", "DeptId", "Dob", "Email", "EmailConfirmed", "FirstName", "Gender", "LastName", "LockoutEnabled", "LockoutEnd", "ModifiedBy", "ModifiedDate", "NormalizedEmail", "NormalizedUserName", "OrganizationId", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RoleId", "SecurityStamp", "Status", "TwoFactorEnabled", "UserName" },
                values: new object[] { 10, 0, "https://via.placeholder.com/150/10.jpg", "942e1b80-6c16-4223-8d2e-47ad5a025810", 1, new DateTimeOffset(new DateTime(2025, 8, 12, 14, 51, 39, 12, DateTimeKind.Unspecified).AddTicks(8009), new TimeSpan(0, 0, 0, 0, 0)), null, 2, new DateTime(1989, 7, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "chuyenvien.b2@company.vn", true, "Tô Văn", true, "Bình", false, null, 1, new DateTimeOffset(new DateTime(2025, 8, 12, 14, 51, 39, 12, DateTimeKind.Unspecified).AddTicks(8009), new TimeSpan(0, 0, 0, 0, 0)), "CHUYENVIEN.B2@COMPANY.VN", "CHUYENVIEN.B2", 1, "AQAAAAIAAYagAAAAEAwo+zyJCKE5G+VZW+oRH3oDOy5UCl/n/AmnYQiqnLx+h11ZphBWmC5D/yjxzF4y4w==", "0901234576", true, 6, "914231e3-b5c9-471b-912f-94f6c6fdd59a", 1, false, "chuyenvien.b2" });

            migrationBuilder.InsertData(
                table: "user",
                columns: new[] { "Id", "AccessFailedCount", "Avatar", "ConcurrencyStamp", "CreatedBy", "CreatedDate", "DeleteAt", "DeptId", "Dob", "Email", "EmailConfirmed", "FirstName", "LastName", "LockoutEnabled", "LockoutEnd", "ModifiedBy", "ModifiedDate", "NormalizedEmail", "NormalizedUserName", "OrganizationId", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RoleId", "SecurityStamp", "Status", "TwoFactorEnabled", "UserName" },
                values: new object[] { 11, 0, "https://via.placeholder.com/150/11.jpg", "e5d47491-32d8-4335-8086-c6a46604b26c", 1, new DateTimeOffset(new DateTime(2025, 8, 12, 14, 51, 39, 12, DateTimeKind.Unspecified).AddTicks(8009), new TimeSpan(0, 0, 0, 0, 0)), null, 2, new DateTime(1986, 3, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "chuyenvien.b3@company.vn", true, "Dương Thị", "Thu", false, null, 1, new DateTimeOffset(new DateTime(2025, 8, 12, 14, 51, 39, 12, DateTimeKind.Unspecified).AddTicks(8009), new TimeSpan(0, 0, 0, 0, 0)), "CHUYENVIEN.B3@COMPANY.VN", "CHUYENVIEN.B3", 1, "AQAAAAIAAYagAAAAEAwo+zyJCKE5G+VZW+oRH3oDOy5UCl/n/AmnYQiqnLx+h11ZphBWmC5D/yjxzF4y4w==", "0901234577", true, 6, "f3029ec5-3081-425d-bde8-d7a3ad1662fe", 1, false, "chuyenvien.b3" });

            migrationBuilder.InsertData(
                table: "user",
                columns: new[] { "Id", "AccessFailedCount", "Avatar", "ConcurrencyStamp", "CreatedBy", "CreatedDate", "DeleteAt", "DeptId", "Dob", "Email", "EmailConfirmed", "FirstName", "Gender", "LastName", "LockoutEnabled", "LockoutEnd", "ModifiedBy", "ModifiedDate", "NormalizedEmail", "NormalizedUserName", "OrganizationId", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RoleId", "SecurityStamp", "Status", "TwoFactorEnabled", "UserName" },
                values: new object[] { 12, 0, "https://via.placeholder.com/150/12.jpg", "d6a2b5c0-b93d-49c7-b297-05be8aa4d241", 1, new DateTimeOffset(new DateTime(2025, 8, 12, 14, 51, 39, 12, DateTimeKind.Unspecified).AddTicks(8009), new TimeSpan(0, 0, 0, 0, 0)), null, 3, new DateTime(1990, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "chuyenvien.c1@company.vn", true, "Nguyễn Văn", true, "An", false, null, 1, new DateTimeOffset(new DateTime(2025, 8, 12, 14, 51, 39, 12, DateTimeKind.Unspecified).AddTicks(8009), new TimeSpan(0, 0, 0, 0, 0)), "CHUYENVIEN.C1@COMPANY.VN", "CHUYENVIEN.C1", 2, "AQAAAAIAAYagAAAAEAwo+zyJCKE5G+VZW+oRH3oDOy5UCl/n/AmnYQiqnLx+h11ZphBWmC5D/yjxzF4y4w==", "0901234578", true, 6, "55bb51cf-0842-4dc4-94f8-dad84fb3288e", 1, false, "chuyenvien.c1" });

            migrationBuilder.InsertData(
                table: "user",
                columns: new[] { "Id", "AccessFailedCount", "Avatar", "ConcurrencyStamp", "CreatedBy", "CreatedDate", "DeleteAt", "DeptId", "Dob", "Email", "EmailConfirmed", "FirstName", "LastName", "LockoutEnabled", "LockoutEnd", "ModifiedBy", "ModifiedDate", "NormalizedEmail", "NormalizedUserName", "OrganizationId", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RoleId", "SecurityStamp", "Status", "TwoFactorEnabled", "UserName" },
                values: new object[] { 13, 0, "https://via.placeholder.com/150/13.jpg", "23e646da-7e71-46e7-b5af-995c9c915a55", 1, new DateTimeOffset(new DateTime(2025, 8, 12, 14, 51, 39, 12, DateTimeKind.Unspecified).AddTicks(8009), new TimeSpan(0, 0, 0, 0, 0)), null, 3, new DateTime(1995, 11, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "chuyenvien.c2@company.vn", true, "Trần Thị", "Bình", false, null, 1, new DateTimeOffset(new DateTime(2025, 8, 12, 14, 51, 39, 12, DateTimeKind.Unspecified).AddTicks(8009), new TimeSpan(0, 0, 0, 0, 0)), "CHUYENVIEN.C2@COMPANY.VN", "CHUYENVIEN.C2", 2, "AQAAAAIAAYagAAAAEAwo+zyJCKE5G+VZW+oRH3oDOy5UCl/n/AmnYQiqnLx+h11ZphBWmC5D/yjxzF4y4w==", "0901234579", true, 6, "6425fdd8-7e0b-4b49-ad8a-6db2da0d62c5", 1, false, "chuyenvien.c2" });

            migrationBuilder.InsertData(
                table: "user",
                columns: new[] { "Id", "AccessFailedCount", "Avatar", "ConcurrencyStamp", "CreatedBy", "CreatedDate", "DeleteAt", "DeptId", "Dob", "Email", "EmailConfirmed", "FirstName", "Gender", "LastName", "LockoutEnabled", "LockoutEnd", "ModifiedBy", "ModifiedDate", "NormalizedEmail", "NormalizedUserName", "OrganizationId", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RoleId", "SecurityStamp", "Status", "TwoFactorEnabled", "UserName" },
                values: new object[] { 14, 0, "https://via.placeholder.com/150/14.jpg", "7877e95b-5a4d-4130-9922-f12210e065f2", 1, new DateTimeOffset(new DateTime(2025, 8, 12, 14, 51, 39, 12, DateTimeKind.Unspecified).AddTicks(8009), new TimeSpan(0, 0, 0, 0, 0)), null, 1, new DateTime(1988, 2, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "vanthu.org1@company.vn", true, "Lý Văn", true, "Hùng", false, null, 1, new DateTimeOffset(new DateTime(2025, 8, 12, 14, 51, 39, 12, DateTimeKind.Unspecified).AddTicks(8009), new TimeSpan(0, 0, 0, 0, 0)), "VANTHU.ORG1@COMPANY.VN", "VANTHU.ORG1", 1, "AQAAAAIAAYagAAAAEAwo+zyJCKE5G+VZW+oRH3oDOy5UCl/n/AmnYQiqnLx+h11ZphBWmC5D/yjxzF4y4w==", "0901234580", true, 7, "9427cc31-1f3d-46ec-903f-1def3a14437f", 1, false, "vanthu.org1" });

            migrationBuilder.InsertData(
                table: "user",
                columns: new[] { "Id", "AccessFailedCount", "Avatar", "ConcurrencyStamp", "CreatedBy", "CreatedDate", "DeleteAt", "DeptId", "Dob", "Email", "EmailConfirmed", "FirstName", "LastName", "LockoutEnabled", "LockoutEnd", "ModifiedBy", "ModifiedDate", "NormalizedEmail", "NormalizedUserName", "OrganizationId", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RoleId", "SecurityStamp", "Status", "TwoFactorEnabled", "UserName" },
                values: new object[] { 15, 0, "https://via.placeholder.com/150/15.jpg", "44d38378-5bcd-4faa-9d3d-aa7f277ec418", 1, new DateTimeOffset(new DateTime(2025, 8, 12, 14, 51, 39, 12, DateTimeKind.Unspecified).AddTicks(8009), new TimeSpan(0, 0, 0, 0, 0)), null, 2, new DateTime(1991, 7, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "vanthu.org1.2@company.vn", true, "Nguyễn Thị", "Ngọc", false, null, 1, new DateTimeOffset(new DateTime(2025, 8, 12, 14, 51, 39, 12, DateTimeKind.Unspecified).AddTicks(8009), new TimeSpan(0, 0, 0, 0, 0)), "VANTHU.ORG1.2@COMPANY.VN", "VANTHU.ORG1.2", 1, "AQAAAAIAAYagAAAAEAwo+zyJCKE5G+VZW+oRH3oDOy5UCl/n/AmnYQiqnLx+h11ZphBWmC5D/yjxzF4y4w==", "0901234581", true, 7, "cb277c21-e4c3-44ee-8d01-6b11c0448325", 1, false, "vanthu.org1.2" });

            migrationBuilder.InsertData(
                table: "user",
                columns: new[] { "Id", "AccessFailedCount", "Avatar", "ConcurrencyStamp", "CreatedBy", "CreatedDate", "DeleteAt", "DeptId", "Dob", "Email", "EmailConfirmed", "FirstName", "Gender", "LastName", "LockoutEnabled", "LockoutEnd", "ModifiedBy", "ModifiedDate", "NormalizedEmail", "NormalizedUserName", "OrganizationId", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RoleId", "SecurityStamp", "Status", "TwoFactorEnabled", "UserName" },
                values: new object[] { 16, 0, "https://via.placeholder.com/150/16.jpg", "d73e1549-9caa-4d2d-af62-930a3c437cff", 1, new DateTimeOffset(new DateTime(2025, 8, 12, 14, 51, 39, 12, DateTimeKind.Unspecified).AddTicks(8009), new TimeSpan(0, 0, 0, 0, 0)), null, 3, new DateTime(1987, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "vanthu.org2@company.vn", true, "Phạm Văn", true, "Đạt", false, null, 1, new DateTimeOffset(new DateTime(2025, 8, 12, 14, 51, 39, 12, DateTimeKind.Unspecified).AddTicks(8009), new TimeSpan(0, 0, 0, 0, 0)), "VANTHU.ORG2@COMPANY.VN", "VANTHU.ORG2", 2, "AQAAAAIAAYagAAAAEAwo+zyJCKE5G+VZW+oRH3oDOy5UCl/n/AmnYQiqnLx+h11ZphBWmC5D/yjxzF4y4w==", "0901234582", true, 7, "0d573c78-e20c-489c-9959-ad9c63a28f51", 1, false, "vanthu.org2" });

            migrationBuilder.InsertData(
                table: "user",
                columns: new[] { "Id", "AccessFailedCount", "Avatar", "ConcurrencyStamp", "CreatedBy", "CreatedDate", "DeleteAt", "DeptId", "Dob", "Email", "EmailConfirmed", "FirstName", "LastName", "LockoutEnabled", "LockoutEnd", "ModifiedBy", "ModifiedDate", "NormalizedEmail", "NormalizedUserName", "OrganizationId", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RoleId", "SecurityStamp", "Status", "TwoFactorEnabled", "UserName" },
                values: new object[] { 17, 0, "https://via.placeholder.com/150/18.jpg", "34a73e60-3c8b-4021-af61-3023fb5096bc", 1, new DateTimeOffset(new DateTime(2025, 8, 12, 14, 51, 39, 12, DateTimeKind.Unspecified).AddTicks(8009), new TimeSpan(0, 0, 0, 0, 0)), null, 3, new DateTime(1993, 3, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "vanthu.org2.2@company.vn", true, "Vũ Thị", "Thanh", false, null, 1, new DateTimeOffset(new DateTime(2025, 8, 12, 14, 51, 39, 12, DateTimeKind.Unspecified).AddTicks(8009), new TimeSpan(0, 0, 0, 0, 0)), "VANTHU.ORG2.2@COMPANY.VN", "VANTHU.ORG2.2", 2, "AQAAAAIAAYagAAAAEAwo+zyJCKE5G+VZW+oRH3oDOy5UCl/n/AmnYQiqnLx+h11ZphBWmC5D/yjxzF4y4w==", "0901234583", true, 7, "21563682-3f5e-469e-9e9b-c1eda46fdb2a", 1, false, "vanthu.org2.2" });

            migrationBuilder.InsertData(
                table: "documents",
                columns: new[] { "Id", "CategoryId", "CreatedBy", "CreatedDate", "DeleteAt", "DeptId", "Location", "ModifiedBy", "ModifiedDate", "OrganizationId", "ProcessingContent", "ProcessingEndDate", "Security", "Status", "Summary", "SymbolNumber", "TrackingBookId", "Type", "Urgency", "WorkflowId" },
                values: new object[,]
                {
                    { 1, 1, 1, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1, 1, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1, "ProcessingContent Demo 1", new DateTime(2025, 8, 19, 21, 51, 39, 73, DateTimeKind.Local).AddTicks(7833), 1, 0, "Document A", "DOC-001", null, 1, 1, 0 },
                    { 2, 2, 1, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1, 2, 0, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1, "ProcessingContent Demo 2", new DateTime(2025, 8, 15, 21, 51, 39, 73, DateTimeKind.Local).AddTicks(7862), 2, 0, "Document B", "DOC-002", null, 2, 2, 0 }
                });

            migrationBuilder.InsertData(
                table: "documents_shared",
                columns: new[] { "Id", "CreatedBy", "CreatedDate", "DeleteAt", "DocumentId", "IsDeletable", "IsEditable", "IsViewable", "ModifiedBy", "ModifiedDate", "Purpose", "request", "Status", "UserId" },
                values: new object[] { 1, 1, new DateTimeOffset(new DateTime(2025, 8, 12, 21, 51, 39, 73, DateTimeKind.Unspecified).AddTicks(8014), new TimeSpan(0, 7, 0, 0, 0)), null, 1, true, true, true, 1, new DateTimeOffset(new DateTime(2025, 8, 12, 21, 51, 39, 73, DateTimeKind.Unspecified).AddTicks(8029), new TimeSpan(0, 7, 0, 0, 0)), 3, null, 1, 2 });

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
                name: "IX_document_transfers_CreatedDate",
                table: "document_transfers",
                column: "CreatedDate");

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
                name: "IX_documents_OrganizationId",
                table: "documents",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_documents_ProcessingEndDate",
                table: "documents",
                column: "ProcessingEndDate");

            migrationBuilder.CreateIndex(
                name: "IX_documents_TrackingBookId",
                table: "documents",
                column: "TrackingBookId");

            migrationBuilder.CreateIndex(
                name: "IX_documents_feedback_CreatedDate",
                table: "documents_feedback",
                column: "CreatedDate");

            migrationBuilder.CreateIndex(
                name: "IX_documents_feedback_DocumentId_Content",
                table: "documents_feedback",
                columns: new[] { "DocumentId", "Content" });

            migrationBuilder.CreateIndex(
                name: "IX_documents_feedback_UserId",
                table: "documents_feedback",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_documents_history_DocumentId",
                table: "documents_history",
                column: "DocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_documents_process_CreatedBy",
                table: "documents_process",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_documents_process_CreatedDate",
                table: "documents_process",
                column: "CreatedDate");

            migrationBuilder.CreateIndex(
                name: "IX_documents_process_DocumentId",
                table: "documents_process",
                column: "DocumentId");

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
                name: "IX_DocumentTrackingBooks_DocumentId",
                table: "DocumentTrackingBooks",
                column: "DocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentTrackingBooks_TrackingBookId",
                table: "DocumentTrackingBooks",
                column: "TrackingBookId");

            migrationBuilder.CreateIndex(
                name: "IX_EmailRequestQueue_RequestTime",
                table: "EmailRequestQueue",
                column: "RequestTime");

            migrationBuilder.CreateIndex(
                name: "IX_EmailRequestQueue_Status",
                table: "EmailRequestQueue",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_EmailTemplate_Keyword",
                table: "EmailTemplate",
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
                name: "IX_reference_templates_NumberingType",
                table: "reference_templates",
                column: "NumberingType");

            migrationBuilder.CreateIndex(
                name: "IX_reference_templates_TrackingBookId",
                table: "reference_templates",
                column: "TrackingBookId");

            migrationBuilder.CreateIndex(
                name: "IX_reference_templates_TrackingBookId_NumberingType",
                table: "reference_templates",
                columns: new[] { "TrackingBookId", "NumberingType" });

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
                name: "document_transfers");

            migrationBuilder.DropTable(
                name: "documents_feedback");

            migrationBuilder.DropTable(
                name: "documents_history");

            migrationBuilder.DropTable(
                name: "documents_process");

            migrationBuilder.DropTable(
                name: "DocumentTrackingBooks");

            migrationBuilder.DropTable(
                name: "EmailRequestQueue");

            migrationBuilder.DropTable(
                name: "EmailTemplate");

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
                name: "reference_templates");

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
                name: "permission");

            migrationBuilder.DropTable(
                name: "documents");

            migrationBuilder.DropTable(
                name: "categories");

            migrationBuilder.DropTable(
                name: "tracking_books");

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
