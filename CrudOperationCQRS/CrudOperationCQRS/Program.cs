
using CoreApplication;
using CoreApplication.context;
using CoreApplication.features.Auth.Commands.CmdRegister;
using CoreApplication.Interface.AddressBook;
using CoreApplication.Interface.Department;
using CoreApplication.Interface.Job;
using CoreApplication.Interface.Login;
using CoreApplication.Interface.Logout;
using CoreApplication.Interface.Refresh;
using CoreApplication.Interface.Register;
using CoreApplication.Interface.shared;
using CoreApplication.Models;
using CoreApplication.shared.Encrept;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using OfficeOpenXml;
using precistance.Repository.AddressBook;
using precistance.Repository.Department;
using precistance.Repository.Job;
using precistance.Repository.Login;
using precistance.Repository.Logout;
using precistance.Repository.Refresh;
using precistance.Repository.Rigister;
using precistance.Repository.Shared;
using System.Text;

namespace CrudOperationCQRS
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);


            builder.Services.AddControllers();
            builder.Services.AddScoped<ICmdRegisterRepoAsync, CmdRegisterRepoAsync>();
            builder.Services.AddScoped<ICmdLoginRepoAsync, CmdLoginRepoAsync>();
            builder.Services.AddScoped<ICmdAddEditAddressBookAsync, CmdAddEditAddressBookAsync>();
            builder.Services.AddScoped<ICmdDeleteAddressBookAsync, CmdDeleteAddressBookAsync>();
            builder.Services.AddScoped<IQueryAddressBookRepoAsync, QueryAddressBookRepoAsync>();
            builder.Services.AddScoped<IAddEditDepartmentRepoAsync, AddEditDepartmentRepoAsync>();
            builder.Services.AddScoped<IDeleteDepartmentRepoAsync, DeleteDepartmentRepoAsync>();
            builder.Services.AddScoped<IQueryDepartmentRepoAsync, QueryDepartmentRepoAsync>();
            builder.Services.AddScoped<IDeleteJobRepoAsync, DeleteJobRepoAsync>();
            builder.Services.AddScoped<IQueryJobRepoAsync, QueryJobRepoAsync>();
            builder.Services.AddScoped<IAddEditJobRepoAsync, AddEditJobRepoAsync>();
            builder.Services.AddScoped<IGetDDLByKeyQueryRepoAsync, GetDDLByKeyQueryRepoAsync>();
            builder.Services.AddScoped<ICmdRefreshToken_AccessRepoAsync, CmdRefreshToken_AccessRepoAsync>();
            builder.Services.AddScoped<ICmdLogoutRepoAsync, CmdLogoutRepoAsync>();


            builder.Services.AddApplicationLayer();
            builder.Services.Configure<RSAKeyOptions>(builder.Configuration.GetSection("RSAKeys"));
            builder.Services.AddScoped<ICryptoService, CryptoService>();
            var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__cs")
               ?? builder.Configuration.GetConnectionString("cs");

            builder.Services.AddDbContext<AddressBookContext>(options =>
              options.UseLazyLoadingProxies()
                     .UseSqlServer(connectionString, sqlOptions => sqlOptions.EnableRetryOnFailure())
          );

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("MyPolicy", policy =>
                {
                    policy
                        .AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader();
                });
            });

            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.Password.RequiredLength = 4;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireDigit = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireUppercase = false;
            })
                .AddEntityFrameworkStores<AddressBookContext>()
                .AddDefaultTokenProviders();
            var jwtIssuer = Environment.GetEnvironmentVariable("JWT__Issuer")
                ?? builder.Configuration["JWT:Issuer"];

            var jwtAudience = Environment.GetEnvironmentVariable("JWT__Audience")
                ?? builder.Configuration["JWT:Audience"];

            var jwtKey = Environment.GetEnvironmentVariable("JWT__Key")
                ?? builder.Configuration["JWT:Key"];
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(o =>
            {
                o.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtIssuer,
                    ValidAudience = jwtAudience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
                };
            });
            builder.Services.AddAuthorization();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddSwaggerGen(options =>
            {
                // add JWT Authentication
                var securityScheme = new OpenApiSecurityScheme
                {
                    Name = "JWT Authentication",
                    Description = "Enter JWT Bearer token **_only_**",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer", // must be lower case
                    BearerFormat = "JWT",
                    Reference = new OpenApiReference
                    {
                        Id = JwtBearerDefaults.AuthenticationScheme,
                        Type = ReferenceType.SecurityScheme
                    }
                };
                options.AddSecurityDefinition(securityScheme.Reference.Id, securityScheme);
                options.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {securityScheme, new string[] { }}
                });
            });
            // لازم قبل أي استخدام لـ ExcelPackage
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            var app = builder.Build();

            app.UseStaticFiles();

            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(
                    Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Uploads")
                ),
                RequestPath = "/Uploads"
            });

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }




            app.UseHttpsRedirection();
            app.UseCors("MyPolicy"); 


            app.UseAuthentication(); //check jwt token

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
