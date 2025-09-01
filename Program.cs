using System.Net.Http.Headers;
using Microsoft.EntityFrameworkCore;
using AkFacturacionAPI.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using AkFacturacionAPI.Contracts;
using AkFacturacionAPI.Filters;
using AkFacturacionAPI.Repositories;
using Microsoft.OpenApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.FileProviders;
using System.IO;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();
builder.Services.AddDbContext<sAkBillingPDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
    };
});

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Please enter into field the word 'Bearer' followed by a space and the JWT",
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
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
            new string[] { }
        }
    });
});


builder.Services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();
builder.Services.AddScoped<IJwtAccount, JwtAccountRepository>();
builder.Services.AddScoped<IUserManagement, UserManagementRepository>();
builder.Services.AddScoped<IRoleManagement, RoleManagementRepository>();
builder.Services.AddScoped<IParameterManagement, ParameterManagementRepository>();
builder.Services.AddScoped<IClienteManagement, ClienteManagementRepository>();
builder.Services.AddScoped<IProspectoManagement, ProspectoManagementRepository>();
builder.Services.Configure<MailSettings>(builder.Configuration.GetSection("MailSettings"));
builder.Services.AddTransient<EmailService>();
builder.Services.AddScoped<ICatalogoSATManagement, CatalogoSATManagementRepository>();
builder.Services.AddScoped<IRegimenFiscalManagement, RegimenFiscalManagementRepository>();
builder.Services.AddScoped<IFacturaClienteManagement, FacturaClienteManagementRepository>();
builder.Services.AddScoped<IUsosCFDiManagement, UsosCFDiManagementRepository>();
builder.Services.AddScoped<LogManagement>();
builder.Services.AddHttpContextAccessor();

builder.Services.AddHttpClient<IFacturaService, FacturaManagementRepository>(client =>
{
    client.BaseAddress = new Uri("https://apisandbox.facturama.mx/");
    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes("AktienTest01:Aktien+01:true")));
});





var app = builder.Build();

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(Directory.GetCurrentDirectory(), "archivos")),
    RequestPath = "/archivos"
});

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(Directory.GetCurrentDirectory(), "Documentos")),
    RequestPath = "/Documentos"
});

// Middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");
    });
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
