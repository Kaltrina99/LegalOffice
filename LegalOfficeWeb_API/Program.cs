using LegalOfficeWeb_API.Helper;
using LegalOfficeWeb_Business.Repository;
using LegalOfficeWeb_Business.Repository.IRepository;
using LegalOfficeWeb_Business.Service;
using LegalOfficeWeb_Business.Service.IService;
using LegalOfficeWeb_Common.Helpers;
using LegalOfficeWeb_DataAccess.Data;
using LegalOfficeWeb_Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var ldapSection = builder.Configuration.GetSection("ldap");
var ldapSettings = ldapSection.Get<LdapConfig>()
    ?? throw new InvalidOperationException("The ldap configuration section is required.");
if (string.IsNullOrWhiteSpace(ldapSettings.Url)
    || string.IsNullOrWhiteSpace(ldapSettings.UrlKesco)
    || string.IsNullOrWhiteSpace(ldapSettings.SearchBase)
    || string.IsNullOrWhiteSpace(ldapSettings.SearchBaseKesco)
    || string.IsNullOrWhiteSpace(ldapSettings.SearchFilter))
{
    throw new InvalidOperationException(
        "Configure ldap:Url, ldap:UrlKesco, ldap:SearchBase, ldap:SearchBaseKesco and ldap:SearchFilter.");
}

builder.Services.Configure<LdapConfig>(ldapSection);
builder.Services.Configure<DatabaseSettings>(builder.Configuration.GetSection("ConnectionStrings"));
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException("Configure the ConnectionStrings:DefaultConnection setting.");
}

builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));

var apiSettingsSection = builder.Configuration.GetSection("APISettings");
builder.Services.Configure<APISettings>(apiSettingsSection);
var apiSettings = apiSettingsSection.Get<APISettings>()
    ?? throw new InvalidOperationException("The APISettings configuration section is required.");
if (string.IsNullOrWhiteSpace(apiSettings.SecretKey) || Encoding.UTF8.GetByteCount(apiSettings.SecretKey) < 32)
{
    throw new InvalidOperationException(
        "Configure APISettings:SecretKey with a secret containing at least 32 UTF-8 bytes.");
}

if (string.IsNullOrWhiteSpace(apiSettings.ValidAudience) || string.IsNullOrWhiteSpace(apiSettings.ValidIssuer))
{
    throw new InvalidOperationException("Configure APISettings:ValidAudience and APISettings:ValidIssuer.");
}

var key = Encoding.UTF8.GetBytes(apiSettings.SecretKey);
builder.Services.AddAuthentication(opt =>
{
    opt.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    opt.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    opt.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
})
    .AddJwtBearer(x =>
{
    x.RequireHttpsMetadata = false;
    x.SaveToken = true;
    x.TokenValidationParameters = new()
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateAudience = true,
        ValidateIssuer = true,
        ValidAudience = apiSettings.ValidAudience,
        ValidIssuer = apiSettings.ValidIssuer,
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddSingleton(_ => builder.Configuration);
builder.Configuration.SetBasePath(Directory.GetCurrentDirectory());

builder.Services.AddScoped<IAuthenticationService, LdapAuthenticationService>();
builder.Services.AddScoped<IAccountRepository, AccountRepository>();
builder.Services.AddScoped<IRoleRepository, RoleRepository>();
builder.Services.AddScoped<ICaseRepository, CaseRepository>();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<IAgreementRepository, AgreementRepository>();
builder.Services.AddScoped<IAgreementExtrasRepository, AgreementExtrasRepository>();
builder.Services.AddScoped<IManualPaymentRepository, ManualPaymentRepository>();
builder.Services.AddScoped<ICaseHistoryRepository, CaseHistoryRepository>();
builder.Services.AddScoped<INotificationRepository, NotificationRepository>();
builder.Services.AddScoped<IAPMainRepository, APMainRepository>();
builder.Services.AddScoped<IAPHistoryRepository, APHistoryRepository>();
builder.Services.AddScoped<IUsersRepository, UsersRepository>();

builder.Services.AddCors(o => o.AddPolicy("AllowAll", c =>
{
    c.AllowAnyOrigin()
           .AllowAnyMethod()
           .AllowAnyHeader();
}));
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
