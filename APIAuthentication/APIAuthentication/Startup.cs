using APIAuthentication.Core.IRepository;
using APIAuthentication.Core.IServices;
using APIAuthentication.Middleware;
using APIAuthentication.Repository;
using APIAuthentication.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authentication.Negotiate;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.IdentityModel.Tokens;
using OfficeOpenXml;
using System.Text;

public class Startup
{
    public IConfiguration Configuration { get; }
    

    public Startup(IConfiguration configuration)
    {
        Configuration = configuration;
    }

    public void ConfigureServices(IServiceCollection services)
    {
        services.AddControllers();
        services.AddDataProtection();
        services.AddScoped<IEncryptionRepo, EncryptionRepo>();
        services.AddScoped<IEncryptionService, EncryptionService>();
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = false,
                ValidateAudience = false,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(Configuration["Jwt:SecretKey"])
            )
        };
    });
        services.AddAuthorization();
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();
       
        services.AddScoped<IStaffRepo, StaffRepo>();
        services.AddScoped<ITokenRepo, TokenRepo>();
        services.AddScoped<ITokenService, TokenService>();

        services.AddScoped<IStaffService, StaffService>();
        services.AddScoped<IStudentService, StudentService>();
        services.AddScoped<IStudentRepo, StudentRepo>();
        services.AddAuthentication(NegotiateDefaults.AuthenticationScheme)
                .AddNegotiate();
        services.AddAuthorization(options =>
        {
            options.FallbackPolicy = options.DefaultPolicy;
        });
    }


    // Configure middleware
    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        app.UseMiddleware<ExceptionHandlingMiddleware>();

        if (env.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }
        app.UseHttpsRedirection();
      

        app.UseRouting();

        app.UseAuthentication();
        app.UseAuthorization();

        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllers();
        });
    }
}


