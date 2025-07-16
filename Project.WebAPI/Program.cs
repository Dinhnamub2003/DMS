using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Project.Business.Infrastructure;
using Project.Common.AutoMapper;
using Project.Common.Helper;
using Project.Common.Validation;
using Project.Data.Data;
using Project.Data.Entity;
using Project.Service.Service.Auth;
using Project.Data.Enum;
using Project.Service.Service.Captcha;
using Project.Service.Service.CategoryManager;
using Project.Service.Service.DepartmentManager;
using Project.Service.Service.DocumentFeedbackManager;
using Project.Service.Service.DocumentHistoryManager;
using Project.Service.Service.DocumentManager;
using Project.Service.Service.DocumentProcessManager;
using Project.Service.Service.DocumentShareManager;
using Project.Service.Service.CronJob;
using Project.Service.Service.Email;
using Project.Service.Service.EncryptManager;
using Project.Service.Service.FileUploadManager;
using Project.Service.Service.OrcManager;
using Project.Service.Service.UserManager;
using Project.WebAPI.Middleware;
using System.Text.Json.Serialization;
using Serilog;
using Serilog.Events;
using Serilog.Formatting.Compact;
using Project.Service.Service.Notifications;
using Project.Service.Service.Permissons;
using Project.Service.Service.OrganizationManager;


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


builder.Services.AddHttpClient<IAuthApiService, AuthApiService>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(30);
    client.DefaultRequestHeaders.Add("User-Agent", "ExternalAPI/1.0");
});


builder.Services.AddAutoMapper(typeof(UserMappingProfile));
builder.Services.AddAutoMapper(typeof(PermissionMappingProfile));

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 🔥 Đăng ký Middleware
builder.Services.AddScoped<ExceptionHandlingMiddleware>();

builder.Services.AddSignalR();

// 🔥 Đăng ký Validators
builder.Services.AddScoped<UserProfileUpdateModelValidator>();
builder.Services.AddScoped<DocumentModelValidator>();
builder.Services.AddScoped<DocumentArriveModelValidator>();

// Other services
builder.Services.AddScoped<IAuthApiService, AuthApiService>();
builder.Services.AddSingleton<CloudinaryService>();
builder.Services.AddScoped<IEmailSender, EmailSender>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IPermissionService, PermissionService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<IDocumentGoService, DocumentGoService>();
builder.Services.AddScoped<IDocumentArriveService, DocumentArriveService>();
builder.Services.AddScoped<IDocumentFeedbackService, DocumentFeedbackService>();
builder.Services.AddScoped<IDocumentShareService, DocumentShareService>();
builder.Services.AddScoped<IDocumentProcessService, DocumentProcessService>();
builder.Services.AddScoped<IFileService, FileService>();
builder.Services.AddScoped<IEncryptService, EncryptionService>();
builder.Services.AddScoped<OcrService>();
builder.Services.AddScoped<GeminiMetadataService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IDepartmentService, DepartmentService>();
builder.Services.AddScoped<IDocumentHistoryService, DocumentHistoryService>();
builder.Services.AddScoped<IOrganizationService, OrganizationService>();
builder.Services.Configure<PermissionNotificationOptions>(
builder.Configuration.GetSection(PermissionNotificationOptions.PermissionNotification));

builder.Services.AddHostedService<CronJobService>();

builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration.GetValue<string>("Redis:ConnectionString");
    options.InstanceName = builder.Configuration.GetValue<string>("Redis:InstanceName");
});




builder.Host.UseSerilog((context, services, configuration) => configuration
    .ReadFrom.Configuration(context.Configuration) // Đọc cấu hình từ appsettings.json
    .ReadFrom.Services(services) // Cho phép Serilog sử dụng các dịch vụ đã đăng ký
    .Enrich.FromLogContext() // Thêm các thuộc tính từ LogContext
    .Enrich.WithMachineName() // Thêm tên máy
    .Enrich.WithProcessId() // Thêm Process ID
    .Enrich.WithThreadId() // Thêm Thread ID
    .WriteTo.Console() // Ghi ra console
    .WriteTo.File( // Ghi ra file
        path: Path.Combine("logs", "log-.txt"), // Đường dẫn và tên file (log-yyyyMMdd.txt)
        rollingInterval: RollingInterval.Day, // Tạo file mới mỗi ngày
        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}", // Định dạng log text
        restrictedToMinimumLevel: LogEventLevel.Information // Chỉ ghi log từ Information trở lên vào file
    )
    .WriteTo.File( // Ghi ra file JSON có cấu trúc (tốt cho phân tích)
        formatter: new CompactJsonFormatter(),
        path: Path.Combine("logs", "log-.json"),
        rollingInterval: RollingInterval.Day,
        restrictedToMinimumLevel: LogEventLevel.Warning // Chỉ ghi log từ Warning trở lên vào file JSON
    )
// .WriteTo.MSSqlServer( // Ví dụ ghi vào SQL Server
//     connectionString: context.Configuration.GetConnectionString("SerilogDbConnection"),
//     tableName: "Logs",
//     autoCreateSqlTable: true,
//     restrictedToMinimumLevel: LogEventLevel.Error // Chỉ ghi log từ Error trở lên vào DB
// )
);
// --- Kết thúc cấu hình Serilog ---






builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "External Auth API",
        Version = "v1",
        Description = "API để gọi đến Auth Service external"
    });
});



var app = builder.Build();

// 🔥 Sử dụng Middleware
app.UseMiddleware<ExceptionHandlingMiddleware>();

// Enable CORS
app.UseCors("AllowWebApp");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "External Auth API V1");
    });
}
app.UseCors("AllowWebApp");




app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.UseHttpsRedirection();

app.MapControllers();

app.Run();
