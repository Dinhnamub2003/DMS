using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Project.Business.Infrastructure;
using Project.Common.AutoMapper;
using Project.Common.Helper;
using Project.Common.Validation;
using Project.Data.Data;
using Project.Data.Entity;
using Project.Data.Enum;
using Project.Service.Service.Captcha;
using Project.Service.Service.CategoryManager;
using Project.Service.Service.DepartmentManager;
using Project.Service.Service.DocumentFeedbackManager;
using Project.Service.Service.DocumentHistoryManager;
using Project.Service.Service.DocumentManager;
using Project.Service.Service.DocumentProcessManager;
using Project.Service.Service.DocumentShareManager;
using Project.Service.Service.Email;
using Project.Service.Service.EncryptManager;
using Project.Service.Service.FileUploadManager;
using Project.Service.Service.OrcManager;
using Project.Service.Service.UserManager;
using Project.WebAPI.Middleware;
using System.Text.Json.Serialization;


var builder = WebApplication.CreateBuilder(args);
// Add CORS configuration
var corsOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowWebApp",
        builder => builder
            .WithOrigins(corsOrigins)
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials());
});

// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve;
        
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 🔥 Cấu hình ASP.NET Core Identity
builder.Services.AddIdentity<AppUser, IdentityRole<int>>(options =>
{
    // Password settings
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = true;
    options.Password.RequiredLength = 6;
    options.Password.RequiredUniqueChars = 1;

    // Lockout settings
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;

    // User settings
    options.User.AllowedUserNameCharacters =
        "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

builder.Services.AddAutoMapper(typeof(UserMappingProfile));

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 🔥 Đăng ký Middleware
builder.Services.AddScoped<ExceptionHandlingMiddleware>();

// 🔥 Đăng ký Validators
builder.Services.AddScoped<UserProfileUpdateModelValidator>();
builder.Services.AddScoped<DocumentModelValidator>();
builder.Services.AddScoped<DocumentArriveModelValidator>();

// Other services
builder.Services.AddSingleton<CloudinaryService>();
builder.Services.AddScoped<IEmailSender, EmailSender>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IDocumentGoService, DocumentGoService>();
builder.Services.AddScoped<IDocumentArriveService, DocumentArriveService>();
builder.Services.AddScoped<IDocumentFeedbackService, DocumentFeedbackService>();
builder.Services.AddScoped<IDocumentShareService, DocumentShareService>();
builder.Services.AddScoped<IDocumentProcessService, DocumentProcessService>();
builder.Services.AddScoped<IFileService, FileService>();
builder.Services.AddScoped<IEncryptService, EncryptionService>();
builder.Services.AddScoped< OcrService>();
builder.Services.AddScoped<GeminiMetadataService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IDepartmentService, DepartmentService>();
builder.Services.AddScoped<IDocumentHistoryService, DocumentHistoryService>();
var app = builder.Build();

// 🔥 Sử dụng Middleware
app.UseMiddleware<ExceptionHandlingMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseCors("AllowWebApp");
app.UseAuthentication();
app.UseAuthorization();
app.UseHttpsRedirection();

app.MapControllers();

app.Run();
