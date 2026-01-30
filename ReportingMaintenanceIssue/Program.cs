using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using ReportingMaintenanceIssue.Data;
using ReportingMaintenanceIssue.Models;
using ReportingMaintenanceIssue.Service;
using ReportingMaintenanceIssue.Service.IService;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddDbContext<ApplicationDbContext>();

builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IDepartmentService, DepartmentService>();
builder.Services.AddScoped<IIssueCategoryService, IssueCategoryService>();
builder.Services.AddScoped<ILocationService, LocationService>();
builder.Services.AddScoped<ITechnicianProfileService, TechnicianProfileService>();
builder.Services.AddScoped<IIssueService, IssueService>();
builder.Services.AddScoped<IRatingService, RatingService>();
builder.Services.AddScoped<IIssueUpdateService, IssueUpdateService>();
builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddScoped<IFileUpload, FileUpload>();

builder.Services.Configure<IdentityOptions>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 1;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
});

#region JWT
var key = builder.Configuration.GetValue<string>("ApiSettings:Secret");
builder.Services.AddAuthentication(u =>
{
    u.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    u.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(u =>
{
    u.RequireHttpsMetadata = false;
    u.SaveToken = true;
    u.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(key)),
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});
#endregion

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme.\r\n\r\n" +
                      "Enter 'Bearer' [space] and then your token.\r\n\r\n" +
                      "Example: \"Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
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
            new string[] {}
        }
    });
});

var app = builder.Build();

// 1. ตั้งค่า PathBase (สำคัญมากสำหรับการรันบน Sub-path)
// แก้บรรทัดนี้ใน Program.cs
app.UsePathBase("/cs67/reactnative/sorn/ReportingMaintenanceIssue");

// Configure the HTTP request pipeline. 
app.UseSwagger();

// 2. แก้ไขส่วน SwaggerUI ให้หาไฟล์ JSON เจอ
app.UseSwaggerUI(c =>
{
    // ใช้ "v1/swagger.json" (Relative Path) เพื่อให้ browser หาไฟล์เจอ
    // ไม่ว่าจะอยู่ภายใต้ PathBase ไหนก็ตาม
    c.SwaggerEndpoint("v1/swagger.json", "ReportingMaintenanceIssue API V1");
});

app.UseHttpsRedirection();
app.UseStaticFiles();

// 3. ย้าย Authentication/Authorization มาไว้หลัง HttpsRedirection (Best Practice)
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();