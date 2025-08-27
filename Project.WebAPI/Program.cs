using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Project.Business.Infrastructure;
using Project.Common.AutoMapper;
using Project.Common.Validation;
using Project.Data.Data;
using System.Text.Json.Serialization;
using Project.Data.Entity;
using Project.Realtime.NotificationRealtime;
using Project.Service.Service.AdministratorManager;
using Project.Service.Service.Auth;
using Project.Service.Service.CategoryManager;
using Project.Service.Service.ComponentReferenceTemplate;
using Project.Service.Service.CronJob;
using Project.Service.Service.CurrentNumberManager;
using Project.Service.Service.DepartmentManager;


using Project.Service.Service.DocumentManager;
using Project.Service.Service.DocumentProcessManager;
using Project.Service.Service.DocumentShareManager;
using Project.Service.Service.DocumentTrackingBookManager;
using Project.Service.Service.DocumentTransferManager;
using Project.Service.Service.Email;
using Project.Service.Service.Email.QueueService;
using Project.Service.Service.Email.TemplateService;
using Project.Service.Service.EncryptManager;
using Project.Service.Service.FileUploadManager;
using Project.Service.Service.FollowerManager;
using Project.Service.Service.Notifications;
using Project.Service.Service.OrcManager;
using Project.Service.Service.OrganizationManager.OrganizationAndLink;
using Project.Service.Service.OrganizationManager.Organizations;
using Project.Service.Service.OrganizationRoles;
using Project.Service.Service.Permissons;
using Project.Service.Service.ReferenceTemplateManager;
using Project.Service.Service.SignNowManager;
using Project.Service.Service.TrackingBookManager;
using Project.Service.Service.UserManager;
using Project.Service.Service.WorkflowManager;
using Project.WebAPI.Filters;
using Project.WebAPI.Middleware;
using Refit;
using Serilog;
using Serilog.Events;
using Serilog.Formatting.Compact;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ========= Configure CORS =========
builder.Services.AddCors(options =>
{
    var corsOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>();
    options.AddPolicy("AllowWebApp", policy =>
    {
        policy.WithOrigins(corsOrigins)
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

// ========= Controllers & JSON =========
builder.Services.AddControllers().AddJsonOptions(options =>
{
    //options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve;
    options.JsonSerializerOptions.WriteIndented = true;
    options.JsonSerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
});

// ========= Swagger =========
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "Demo API", Version = "v1" });
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Enter JWT token",
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        BearerFormat = "JWT",
        Scheme = "Bearer"
    });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            new string[] {}
        }
    });

    options.OperationFilter<SwaggerRoleEnumFilter>();
    // Nếu bạn có các XML comments cho Swagger, hãy thêm dòng này
    // var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    // options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));
});


// 🔥 Cấu hình ASP.NET Core Identity
builder.Services.AddIdentity<AppUser, IdentityRole<int>>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// ========= JWT Auth =========
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false;
        options.SaveToken = true;
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var token = context.Request.Cookies["JWTToken"];
                if (string.IsNullOrEmpty(token))
                {
                    var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();
                    if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer "))
                        token = authHeader.Substring("Bearer ".Length).Trim();
                }
                context.Token = token;
                return Task.CompletedTask;
            },
            OnAuthenticationFailed = context =>
            {
                var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();
                logger.LogError($"Authentication failed: {context.Exception.Message}");
                return Task.CompletedTask;
            }
        };

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["JWT:ValidIssuer"],
            ValidAudience = builder.Configuration["JWT:ValidAudience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWT:Secret"])),
            ClockSkew = TimeSpan.Zero
        };
    });

// ========= Cookie (optional if JWT via header) =========
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = "JWTToken";
    options.Cookie.SameSite = SameSiteMode.None;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.HttpOnly = true;
    options.ExpireTimeSpan = TimeSpan.FromDays(1); // JWT hết hạn sau 1 ngày
    options.SlidingExpiration = true;
});

// ========= Session (In-Memory) =========
builder.Services.AddDistributedMemoryCache(); // ✅ Thay cho Redis
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// ========= Database & AutoMapper =========
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddAutoMapper(typeof(UserMappingProfile));
builder.Services.AddAutoMapper(typeof(PermissionMappingProfile));
builder.Services.AddAutoMapper(typeof(DocumentMapping));
builder.Services.AddAutoMapper(typeof(OrganizationMappingProfile));
builder.Services.AddAutoMapper(typeof(DepartmentMappingProfile));
builder.Services.AddAutoMapper(typeof(UserManageMappingProfile));






builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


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
);

// ========= Services =========
// Middleware
builder.Services.AddScoped<ExceptionHandlingMiddleware>();

// CronJob
builder.Services.AddHostedService<CronJobService>();

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IPermissionService, PermissionService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<IEmailSender, EmailSender>();
builder.Services.AddScoped<IDocumentGoService, DocumentGoService>();
builder.Services.AddScoped<IDocumentArriveService, DocumentArriveService>();

builder.Services.AddScoped<IDocumentShareService, DocumentShareService>();
builder.Services.AddScoped<IDocumentProcessService, DocumentProcessService>();

builder.Services.AddScoped<IEncryptService, EncryptionService>();
builder.Services.AddScoped<EncryptionService>();
builder.Services.AddScoped<IFileService, FileService>();
builder.Services.AddScoped<OcrService>();
builder.Services.AddScoped<GeminiMetadataService>();

builder.Services.AddScoped<ITrackingBookService, TrackingBookService>();
builder.Services.AddScoped<IReferenceTemplateService, ReferenceTemplateService>();
builder.Services.AddScoped<IAdministratorService, AdministratorService>();
builder.Services.AddScoped<IFollowerService, FollowerService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IDepartmentService, DepartmentService>();
builder.Services.AddScoped<IDocumentTrackingBookService, DocumentTrackingBookService>();
builder.Services.AddScoped<Project.Service.Service.TrackingBookNumberManager.ITrackingBookNumberService, Project.Service.Service.TrackingBookNumberManager.TrackingBookNumberService>();
builder.Services.AddSingleton<CloudinaryService>();
builder.Services.AddScoped<IOrganizationLinkService, OrganizationLinkService>();
builder.Services.AddScoped<IDocumentTransferService, DocumentTransferService>();
builder.Services.AddScoped<IDocumentStatusManager, DocumentStatusManager>();
builder.Services.AddScoped<IOrganizationService, OrganizationService>();
builder.Services.AddScoped<ISignNowService, SignNowService>();
builder.Services.AddScoped<IWorkflowService, WorkflowService>();
builder.Services.AddScoped<IAuthApiService, AuthApiService>();
builder.Services.AddScoped<IDocumentConversionService, DocumentConversionService>();

builder.Services.AddScoped<IOrganizationRoleService, OrganizationRoleService>();
builder.Services.AddScoped<IStampFileService, StampFileService>();
builder.Services.AddScoped<IComponentReferenceTemplateService, ComponentReferenceTemplateService>();
builder.Services.AddScoped<IGeminiEmailTemplateService, GeminiEmailTemplateService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IEmailQueueService, EmailQueueService>();
builder.Services.AddScoped<IEmailTemplateService, EmailTemplateService>();
builder.Services.Configure<PermissionNotificationOptions>(
builder.Configuration.GetSection(PermissionNotificationOptions.PermissionNotification));
builder.Services.AddHostedService<CronJobService>();
builder.Services.AddHostedService<TokenCleanupService>();
builder.Services.AddHostedService<EmailQueueBackgroundService>();
builder.Services.AddHostedService<Project.Service.Service.CronJob.TrackingBookNumberExpireService>();
builder.Services.AddHostedService<Project.Service.Service.CronJob.DocumentDueReminderService>();
// 🔥 Đăng ký Middleware
builder.Services.AddScoped<ExceptionHandlingMiddleware>();

builder.Services.AddSignalR();

// 🔥 Đăng ký Validators
builder.Services.AddScoped<UserProfileUpdateModelValidator>();
builder.Services.AddScoped<DocumentModelValidator>();
builder.Services.AddScoped<DocumentArriveModelValidator>();
builder.Services.AddScoped<DocumentUpdateModelValidator>();







builder.Services.Configure<SmtpSettings>(builder.Configuration.GetSection("SmtpSettings"));
// Add HttpClient for SignNow API
builder.Services.AddHttpClient<SignNowService>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(30);
    client.DefaultRequestHeaders.Add("User-Agent", "DMS-SignNow/1.0");
});

builder.Services.AddHttpClient<IAuthApiService, AuthApiService>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(30);
    client.DefaultRequestHeaders.Add("User-Agent", "ExternalAPI/1.0");
});

// Add Refit for Java Workflow API
builder.Services.AddRefitClient<IJavaWorkflowApi>()
    .ConfigureHttpClient(client =>
    {
        client.BaseAddress = new Uri(builder.Configuration["JavaApi:BaseUrl"] ?? "http://localhost:8080");
        client.Timeout = TimeSpan.FromSeconds(30);
        client.DefaultRequestHeaders.Add("User-Agent", "WorkflowAPI/1.0");
    });

// Validators
builder.Services.AddScoped<UserProfileUpdateModelValidator>();
builder.Services.AddScoped<DocumentModelValidator>();
builder.Services.AddScoped<DocumentArriveModelValidator>();

// SignalR
builder.Services.AddSignalR();

// Configs
builder.Services.Configure<PermissionNotificationOptions>(
    builder.Configuration.GetSection(PermissionNotificationOptions.PermissionNotification));

// ========== BUILD APP ==========
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Demo API V1"));
}

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseHttpsRedirection();
app.UseCors("AllowWebApp");
app.MapHub<NotificationHub>("/notificationHub");

app.UseSession();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<JwtMiddleware>();
app.MapControllers();
app.Run();
