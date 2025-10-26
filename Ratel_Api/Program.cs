using Asp.Versioning;
using Asp.Versioning.ApiExplorer;
using Hangfire;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json.Linq;
using Ratel_Api.Data;
using Ratel_Api.Entities;
using Ratel_Api.Helpers;
using Ratel_Api.Helpers.Job_Scheduler;
using Ratel_Api.Helpers.MappingProfile;
using Ratel_Api.Interfaces;
using Ratel_Api.Middlewars;
using Ratel_Api.Services;
using Serilog;

using System;
using System.Buffers.Text;
using System.Globalization;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Json.Serialization;



var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),

    
options.UseSqlServer(
        builder.Configuration.GetConnectionString("RemoteConnection"),
        sqlOptions =>
        {
            sqlOptions.EnableRetryOnFailure(
                maxRetryCount: 5,
                maxRetryDelay: TimeSpan.FromSeconds(10),
                errorNumbersToAdd: null
            );
        }));

builder.Services.AddHangfire(config =>
  config.UseSqlServerStorage(builder.Configuration.GetConnectionString("RemoteConnection")));
builder.Services.AddHangfireServer();

 #region AddCors
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
    policy => policy.AllowAnyOrigin()
                    .AllowAnyMethod()
                    .AllowAnyHeader());
});
#endregion

#region AddApiVersioning
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
    options.ApiVersionReader = new MediaTypeApiVersionReader("v");
})
.AddApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV"; // e.g., v1, v1.1
    options.SubstituteApiVersionInUrl = false;
});

#endregion

#region JWT Authentication
//you need to change in the production and also the JWT settings in appsettings.json
builder.Services.Configure<JWT>(builder.Configuration.GetSection("Jwt"));
builder.Services.AddIdentity<AppUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();
builder.Services.Configure<IdentityOptions>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 8;
});
var jwt = builder.Configuration.GetSection("Jwt").Get<JWT>();

if (string.IsNullOrWhiteSpace(jwt?.signingKey))
    throw new InvalidOperationException("JWT SigningKey is missing or empty in configuration.");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(e =>
{
    e.RequireHttpsMetadata = false;
    e.SaveToken = false;
    e.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwt.Issuer,
        ValidAudience = jwt.Audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.signingKey)),
        NameClaimType = ClaimTypes.Name,        
        RoleClaimType = ClaimTypes.Role
    };
});

#endregion

#region AddSwagger
builder.Services.AddSwaggerGen(options =>
{
    // resolve versioned API explorer
    var provider = builder.Services.BuildServiceProvider()
                                   .GetRequiredService<IApiVersionDescriptionProvider>();

    foreach (var description in provider.ApiVersionDescriptions)
    {
        options.SwaggerDoc(description.GroupName, new OpenApiInfo
        {
            Title = "Ratel API",
            Version = description.ApiVersion.ToString()
        });
    }

    // JWT auth
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter 'Bearer {your token}'"
    });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
    options.OperationFilter<SwaggerVersionHeaderFilter>();

});

#endregion

#region Localization

builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    var supportedCultures = new[]
    {
        new CultureInfo("en-US"),
        new CultureInfo("ar-SA")
    };
    options.DefaultRequestCulture = new RequestCulture("ar-SA");
    options.SupportedCultures = supportedCultures;
});

#endregion

#region Serillog
builder.Host.UseSerilog((context, loggerConfig) =>
loggerConfig.ReadFrom.Configuration(context.Configuration));
#endregion

#region DI Services
builder.Services.Configure<JWT>(builder.Configuration.GetSection("Jwt"));
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IStudentAttendanceService, StudentAttendanceService>();
builder.Services.AddScoped<ITeacherAttendanceService, TeacherAttendanceService>();
builder.Services.AddAutoMapper(cfg => cfg.AddProfile<UserMappingProfile>());
builder.Services.AddScoped<DbInitializer>();
builder.Services.AddScoped<IHalaqaService, HalaqaService>();
builder.Services.AddScoped<IStudentService, StudentService>();
builder.Services.AddAutoMapper(cfg => cfg.AddProfile<StudentProfile>());
builder.Services.AddAutoMapper(cfg => cfg.AddProfile<HalaqaProfile>());
builder.Services.AddScoped<IManhajService, ManhajService>();
builder.Services.AddAutoMapper(cfg => cfg.AddProfile<MemorizationPathProfile>());
builder.Services.AddScoped<IMemorizationPathService, MemorizationPathService>();
builder.Services.AddScoped<IMistakeTypeService, MistakeTypeService>();
builder.Services.AddScoped<INotificationScheduleService, NotificationScheduleService>();
builder.Services.AddHttpClient<IWhatsAppService, WhatsAppService>();
builder.Services.AddScoped<IExamService, ExamService>();
builder.Services.AddScoped<IExamTypeService, ExamTypeService>();
builder.Services.AddScoped<IActivitiesImageService, ActivitiesImageService>();
builder.Services.AddAutoMapper(cfg => cfg.AddProfile<ExamProfile>());
builder.Services.AddHttpContextAccessor();
//builder.Services.AddScoped<IWhatsAppService, WhatsAppService>();
builder.Services.AddScoped<IHomeService, HomeService>();
builder.Services.AddScoped<IDailyMemorizationService, DailyMemorizationService>();
builder.Services.AddScoped<IDailyReviewService, DailyReviewService>();


#endregion
#region Email Settings
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
builder.Services.AddTransient<IEmailSender, EmailSender>(); 
#endregion


// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();
//app.UseMiddleware<ExceptionHandlingMiddleware>();

//app.UseRateLimiter();


app.UseHangfireDashboard("/hangfire");
HangfireJobScheduler.ScheduleNotificationJob(app.Services);
// Schedule jobs dynamically from DB
app.UseMiddleware<RequestTimingMiddleware>();
app.UseRequestLocalization();



app.UseSwagger();
var provider = app.Services.GetRequiredService<IApiVersionDescriptionProvider>();
app.UseSwaggerUI(options =>
{
     foreach (var description in provider.ApiVersionDescriptions)
     {
         options.SwaggerEndpoint($"/swagger/{description.GroupName}/swagger.json",
             description.GroupName.ToUpperInvariant());
     }
     options.RoutePrefix = string.Empty; 
});
app.UseRouting();


app.UseHttpsRedirection();
app.UseCors("AllowAll");


app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var dbInitializer = services.GetRequiredService<DbInitializer>();
        await dbInitializer.SeedAdminUser();
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while seeding the database.");
    }
}


app.Run();
